import { ensureDir } from "@std/fs/ensure-dir";
import { walk } from "@std/fs/walk";
import { dirname, globToRegExp, join, relative, resolve } from "@std/path";
import type { Logger } from "@std/log";
import type { BootstrapPhase, LocalAssemblySpec, UnityBootstrapConfig } from "./config.ts";

export interface RebindReport {
  label: string;
  exitCode: number;
  summary: Record<string, unknown>;
}

export interface BootstrapSummary {
  targetDir: string;
  phase: BootstrapPhase;
  dryRun: boolean;
  unityExe: string;
  prepare?: {
    primaryScriptsCopied: number;
    primaryScriptsSkipped: number;
    localAssembliesInstalled: string[];
    externalPluginsReplaced: string[];
    packagesMerged: number;
    pluginsRemoved: string[];
    localRebinds: RebindReport[];
  };
  resolvePackages?: {
    unityExitCode: number;
    packageCacheEntries: number;
  };
  rebind?: {
    report: RebindReport;
    pluginsRemoved: string[];
  };
  verifyCompile?: {
    unityExitCode: number;
    errors: number;
    warnings: number;
    sampleErrors: unknown[];
  };
  durationMs: number;
}

async function exists(path: string): Promise<boolean> {
  try {
    await Deno.stat(path);
    return true;
  } catch (error) {
    if (error instanceof Deno.errors.NotFound) return false;
    throw error;
  }
}

async function deterministicGuid(seed: string): Promise<string> {
  const bytes = new TextEncoder().encode(seed);
  const digest = await crypto.subtle.digest("SHA-256", bytes);
  return Array.from(new Uint8Array(digest).slice(0, 16), (b) => b.toString(16).padStart(2, "0")).join("");
}

function buildFolderMeta(guid: string): string {
  return `fileFormatVersion: 2
guid: ${guid}
folderAsset: yes
DefaultImporter:
  externalObjects: {}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
`;
}

function buildCsMeta(guid: string): string {
  return `fileFormatVersion: 2
guid: ${guid}
MonoImporter:
  externalObjects: {}
  serializedVersion: 2
  defaultReferences: []
  executionOrder: 0
  icon: {instanceID: 0}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
`;
}

function buildAsmdefMeta(guid: string): string {
  return `fileFormatVersion: 2
guid: ${guid}
AssemblyDefinitionImporter:
  externalObjects: {}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
`;
}

async function ensureFolderMetaTree(rootDir: string, leafDir: string, dryRun: boolean): Promise<void> {
  const rel = relative(rootDir, leafDir).replaceAll("\\", "/");
  if (!rel || rel.startsWith("..")) return;
  const parts = rel.split("/");
  let cur = rootDir;
  for (const part of parts) {
    cur = join(cur, part);
    const relCur = relative(rootDir, cur).replaceAll("\\", "/");
    if (!relCur.startsWith("Assets/")) continue;
    const metaPath = `${cur}.meta`;
    if (!(await exists(metaPath)) && !dryRun) {
      const guid = await deterministicGuid(`sfm-folder:${relCur}`);
      await Deno.writeTextFile(metaPath, buildFolderMeta(guid));
    }
  }
}

async function detectUnityExe(config: UnityBootstrapConfig): Promise<string> {
  if (config.unityExe) {
    if (!(await exists(config.unityExe))) {
      throw new Error(`Configured unityExe not found: ${config.unityExe}`);
    }
    return config.unityExe;
  }

  const version = config.game.unityVersion;
  const candidates = [
    `/mnt/c/Program Files/Unity/Hub/Editor/${version}/Editor/Unity.exe`,
    `/mnt/d/Program Files/Unity/Hub/Editor/${version}/Editor/Unity.exe`,
  ];
  for (const candidate of candidates) {
    if (await exists(candidate)) return candidate;
  }
  throw new Error(
    `Unity ${version} executable not found in standard Unity Hub directories. Set unityProjectBootstrap.unityExe.`,
  );
}

async function runChecked(
  cmd: string,
  args: string[],
  options: { cwd?: string; allowNonZero?: boolean; signal?: AbortSignal } = {},
): Promise<{ code: number; stdout: string; stderr: string }> {
  const command = new Deno.Command(cmd, {
    args,
    cwd: options.cwd,
    stdout: "piped",
    stderr: "piped",
    signal: options.signal,
  });
  const output = await command.output();
  const stdout = new TextDecoder().decode(output.stdout);
  const stderr = new TextDecoder().decode(output.stderr);
  if (!output.success && !options.allowNonZero) {
    throw new Error(
      `Command failed (exit ${output.code}): ${cmd} ${args.join(" ")}\n${stderr || stdout}`.trim(),
    );
  }
  return { code: output.code, stdout, stderr };
}

function compileExcludeMatchers(patterns: readonly string[]): RegExp[] {
  return patterns.map((pattern) => globToRegExp(pattern, { extended: true, globstar: true }));
}

function isExcluded(relPosix: string, matchers: readonly RegExp[]): boolean {
  const baseName = relPosix.split("/").pop() ?? relPosix;
  return matchers.some((rx) => rx.test(relPosix) || rx.test(baseName));
}

async function syncDirectory(src: string, dest: string, dryRun: boolean, logger: Logger, signal?: AbortSignal) {
  logger.info(`Syncing ${src} -> ${dest}`);
  if (dryRun) return;
  await ensureDir(dest);
  // Use -rlt (no chmod/chown across ext4 -> NTFS drvfs) for fast incremental sync.
  await runChecked("rsync", ["-rlt", "--exclude=.git", `${src}/`, `${dest}/`], { signal });
}

async function removePluginAndMeta(targetDir: string, relDll: string, dryRun: boolean): Promise<boolean> {
  const fullDll = resolve(targetDir, relDll);
  const fullMeta = `${fullDll}.meta`;
  let removed = false;
  for (const path of [fullDll, fullMeta]) {
    if (await exists(path)) {
      if (!dryRun) await Deno.remove(path);
      removed = true;
    }
  }
  return removed;
}

async function runSfmRebind(
  config: UnityBootstrapConfig,
  label: string,
  extraArgs: string[],
  signal?: AbortSignal,
): Promise<RebindReport> {
  const args = [config.sfmToolsDll, "unity", "rebind", "--project", config.targetDir, ...extraArgs];
  if (config.dryRun) args.push("--dry-run");
  const result = await runChecked("dotnet", args, { allowNonZero: true, signal });
  let summary: Record<string, unknown> = {};
  try {
    summary = JSON.parse(result.stdout);
  } catch {
    summary = { rawStdout: result.stdout.slice(0, 2000), rawStderr: result.stderr.slice(0, 2000) };
  }
  return { label, exitCode: result.code, summary };
}

async function installLocalAssembly(
  config: UnityBootstrapConfig,
  spec: LocalAssemblySpec,
  excludeMatchers: readonly RegExp[],
  logger: Logger,
  signal?: AbortSignal,
): Promise<RebindReport | null> {
  const srcDir = join(config.loweredRoot, spec.name);
  if (!(await exists(srcDir))) {
    throw new Error(`Lowered assembly source directory not found for '${spec.name}': ${srcDir}`);
  }
  const destRoot = resolve(config.targetDir, spec.destDir);
  logger.info(`Installing local assembly '${spec.name}' -> ${spec.destDir}`);

  if (!config.dryRun) {
    await ensureDir(destRoot);
    await ensureFolderMetaTree(config.targetDir, destRoot, false);
  }

  let copied = 0;
  for await (const entry of walk(srcDir, { includeDirs: false })) {
    const rel = relative(srcDir, entry.path).replaceAll("\\", "/");
    if (isExcluded(rel, excludeMatchers)) continue;
    const destFile = join(destRoot, rel);
    if (!config.dryRun) {
      await ensureDir(dirname(destFile));
      await ensureFolderMetaTree(config.targetDir, dirname(destFile), false);
      await Deno.copyFile(entry.path, destFile);
      const metaPath = `${destFile}.meta`;
      if (!(await exists(metaPath))) {
        const relFromProject = relative(config.targetDir, destFile).replaceAll("\\", "/");
        const guid = await deterministicGuid(`sfm-cs:${relFromProject}`);
        await Deno.writeTextFile(metaPath, buildCsMeta(guid));
      }
    }
    copied++;
  }

  const asmdefPath = join(destRoot, `${spec.name}.asmdef`);
  const asmdefContent = JSON.stringify(
    {
      name: spec.name,
      rootNamespace: "",
      references: spec.references,
      includePlatforms: [],
      excludePlatforms: [],
      allowUnsafeCode: spec.allowUnsafeCode,
      overrideReferences: false,
      precompiledReferences: [],
      autoReferenced: spec.autoReferenced,
      defineConstraints: [],
      versionDefines: [],
      noEngineReferences: false,
    },
    null,
    4,
  ) + "\n";

  if (!config.dryRun) {
    await Deno.writeTextFile(asmdefPath, asmdefContent);
    const asmdefMetaPath = `${asmdefPath}.meta`;
    if (!(await exists(asmdefMetaPath))) {
      const relFromProject = relative(config.targetDir, asmdefPath).replaceAll("\\", "/");
      const guid = await deterministicGuid(`sfm-asmdef:${relFromProject}`);
      await Deno.writeTextFile(asmdefMetaPath, buildAsmdefMeta(guid));
    }
  }
  logger.info(`  Copied ${copied} file(s) and wrote ${spec.name}.asmdef`);

  if (!spec.stubDll) return null;
  const stubMeta = resolve(config.targetDir, `${spec.stubDll}.meta`);
  if (!(await exists(stubMeta))) {
    logger.info(`  Stub ${spec.stubDll}.meta already absent; skipping local rebind.`);
    return null;
  }

  const report = await runSfmRebind(
    config,
    `local:${spec.name}`,
    ["--dll-meta", stubMeta, "--source-dir", destRoot, "--fail-on-unresolved"],
    signal,
  );
  if (report.exitCode !== 0) {
    throw new Error(
      `Local assembly rebind failed for '${spec.name}' (exit ${report.exitCode}): ${JSON.stringify(report.summary)}`,
    );
  }
  await removePluginAndMeta(config.targetDir, spec.stubDll, config.dryRun);
  logger.info(`  Rebound and removed stub ${spec.stubDll}: ${JSON.stringify(report.summary)}`);
  return report;
}

async function patchManifestJson(
  targetDir: string,
  fallbackManifestDir: string,
  packages: Record<string, string>,
  dryRun: boolean,
  logger: Logger,
): Promise<number> {
  const manifestPath = join(targetDir, "Packages", "manifest.json");
  const readPath = (await exists(manifestPath)) ? manifestPath : join(fallbackManifestDir, "Packages", "manifest.json");
  const raw = JSON.parse(await Deno.readTextFile(readPath)) as {
    dependencies?: Record<string, string>;
    [key: string]: unknown;
  };
  const deps: Record<string, string> = { ...(raw.dependencies ?? {}) };
  let addedOrUpdated = 0;
  for (const [pkg, version] of Object.entries(packages)) {
    if (deps[pkg] !== version) {
      deps[pkg] = version;
      addedOrUpdated++;
    }
  }
  const sortedDeps = Object.fromEntries(Object.entries(deps).sort(([a], [b]) => a.localeCompare(b)));
  raw.dependencies = sortedDeps;
  if (!dryRun) {
    await Deno.writeTextFile(manifestPath, JSON.stringify(raw, null, 2) + "\n");
  }
  logger.info(`Patched Packages/manifest.json (${Object.keys(packages).length} configured, ${addedOrUpdated} updated)`);
  return Object.keys(packages).length;
}

function shouldRun(selected: BootstrapPhase, target: Exclude<BootstrapPhase, "all">): boolean {
  return selected === "all" || selected === target;
}

export async function runUnityBootstrap(
  config: UnityBootstrapConfig,
  logger: Logger,
  signal?: AbortSignal,
): Promise<BootstrapSummary> {
  const startedAt = Date.now();
  const unityExe = await detectUnityExe(config);
  const unityDataDir = resolve(dirname(unityExe), "Data");
  const summary: BootstrapSummary = {
    targetDir: config.targetDir,
    phase: config.phase,
    dryRun: config.dryRun,
    unityExe,
    durationMs: 0,
  };

  // Preflight checks
  if (!(await exists(config.sfmToolsDll))) {
    throw new Error(`Sfm.Tools Release DLL not found at ${config.sfmToolsDll}`);
  }
  if (!(await exists(config.targetDir))) {
    throw new Error(`Target Unity project directory does not exist: ${config.targetDir}`);
  }

  const excludeMatchers = compileExcludeMatchers(config.excludeFiles);

  // Phase 1: Prepare workspace offline
  if (shouldRun(config.phase, "prepare")) {
    logger.info("=== Phase 1: prepare ===");
    if (!(await exists(config.exportedProjectDir))) {
      throw new Error(`ExportedProject directory not found: ${config.exportedProjectDir}`);
    }
    const primarySrc = join(config.loweredRoot, config.primaryAssembly);
    if (!(await exists(primarySrc))) {
      throw new Error(`Lowered primary assembly directory not found: ${primarySrc}`);
    }
    for (const ext of config.externalPlugins) {
      if (!(await exists(ext.source))) {
        throw new Error(
          `External plugin source missing: ${ext.source}. Run ./vendor/unity-plugins/fetch.sh first.`,
        );
      }
    }

    // 1a. Sync ExportedProject/{Assets,Packages,ProjectSettings}
    for (const sub of ["Assets", "Packages", "ProjectSettings"]) {
      await syncDirectory(
        join(config.exportedProjectDir, sub),
        join(config.targetDir, sub),
        config.dryRun,
        logger,
        signal,
      );
    }

    // 1b. Sync unity-project/template/
    await syncDirectory(config.templateDir, config.targetDir, config.dryRun, logger, signal);
    const unitySh = join(config.targetDir, "Tools", "unity.sh");
    if (!config.dryRun && (await exists(unitySh))) {
      await Deno.chmod(unitySh, 0o755).catch(() => {});
    }

    // 1c. Overlay primary assembly lowered scripts preserving existing .cs.meta GUIDs
    const primaryDest = resolve(config.targetDir, config.primaryAssemblyDest);
    let primaryScriptsCopied = 0;
    let primaryScriptsSkipped = 0;
    for await (const entry of walk(primarySrc, { includeDirs: false })) {
      const rel = relative(primarySrc, entry.path).replaceAll("\\", "/");
      if (isExcluded(rel, excludeMatchers)) {
        primaryScriptsSkipped++;
        continue;
      }
      const destFile = join(primaryDest, rel);
      if (!config.dryRun) {
        await ensureDir(dirname(destFile));
        await Deno.copyFile(entry.path, destFile);
      }
      primaryScriptsCopied++;
    }
    logger.info(
      `Overlayed ${config.primaryAssembly}: copied=${primaryScriptsCopied}, skipped=${primaryScriptsSkipped}`,
    );

    // 1d. Install local assemblies (e.g. UOP1.StateMachine) + rebind their stub DLLs
    const localAssembliesInstalled: string[] = [];
    const localRebinds: RebindReport[] = [];
    for (const asm of config.localAssemblies) {
      const report = await installLocalAssembly(config, asm, excludeMatchers, logger, signal);
      localAssembliesInstalled.push(asm.name);
      if (report) localRebinds.push(report);
    }

    // 1e. Replace external plugins (preserving .meta GUIDs)
    const externalPluginsReplaced: string[] = [];
    for (const ext of config.externalPlugins) {
      const destPath = resolve(config.targetDir, ext.dest);
      const metaPath = `${destPath}.meta`;
      const fallbackMeta = resolve(config.exportedProjectDir, `${ext.dest}.meta`);
      if (ext.preserveMeta && !(await exists(metaPath)) && !(config.dryRun && (await exists(fallbackMeta)))) {
        throw new Error(`Expected existing meta file to preserve GUID: ${metaPath}`);
      }
      if (!config.dryRun) {
        await ensureDir(dirname(destPath));
        await Deno.copyFile(ext.source, destPath);
      }
      externalPluginsReplaced.push(ext.dest);
      logger.info(`Replaced external plugin ${ext.dest} from ${ext.source}`);
    }

    // 1f. Patch Packages/manifest.json
    const packagesMerged = await patchManifestJson(
      config.targetDir,
      config.exportedProjectDir,
      config.packages,
      config.dryRun,
      logger,
    );

    // 1g. Remove zero-ref stub DLLs
    const pluginsRemoved: string[] = [];
    for (const relDll of config.removePlugins) {
      if (await removePluginAndMeta(config.targetDir, relDll, config.dryRun)) {
        pluginsRemoved.push(relDll);
      }
    }
    logger.info(`Removed ${pluginsRemoved.length} zero-ref stub plugin(s)`);

    summary.prepare = {
      primaryScriptsCopied,
      primaryScriptsSkipped,
      localAssembliesInstalled,
      externalPluginsReplaced,
      packagesMerged,
      pluginsRemoved,
      localRebinds,
    };
  }

  // Phase 2: Resolve UPM PackageCache via Unity batchmode compile #1
  if (shouldRun(config.phase, "resolve-packages")) {
    logger.info("=== Phase 2: resolve-packages (Unity batchmode compile #1) ===");
    const unitySh = join(config.targetDir, "Tools", "unity.sh");
    let unityExitCode = 0;
    if (!config.dryRun) {
      const res = await runChecked("bash", [unitySh, "compile"], {
        cwd: config.targetDir,
        allowNonZero: true,
        signal,
      });
      unityExitCode = res.code;
      logger.info(`Unity compile #1 exited with code ${unityExitCode} (stub DLLs still present before Phase 3).`);
    }
    const logPath = join(config.targetDir, "Logs", "batch-compile.log");
    if (!config.dryRun && (await exists(logPath))) {
      const logText = await Deno.readTextFile(logPath);
      const errIdx = logText.indexOf("An error occurred while resolving packages:");
      if (errIdx !== -1) {
        const snippet = logText.slice(errIdx, errIdx + 600).split(/\r?\n/).slice(0, 8).join("\n");
        throw new Error(`Unity Package Manager failed to resolve packages:\n${snippet}`);
      }
    }
    const cacheDir = join(config.targetDir, "Library", "PackageCache");
    let packageCacheEntries = 0;
    if (await exists(cacheDir)) {
      for await (const _ of Deno.readDir(cacheDir)) packageCacheEntries++;
    }
    if (!config.dryRun && packageCacheEntries === 0) {
      throw new Error(
        `Unity compile #1 did not populate ${cacheDir}. Inspect ${join(config.targetDir, "Logs", "batch-compile.log")}.`,
      );
    }
    logger.info(`Library/PackageCache populated with ${packageCacheEntries} package(s).`);
    summary.resolvePackages = { unityExitCode, packageCacheEntries };
  }

  // Phase 3: Rebind UPM stub DLLs (and optional dummy shaders/computes) + remove stub DLLs
  if (shouldRun(config.phase, "rebind")) {
    logger.info("=== Phase 3: rebind (UPM plugins + optional shaders) ===");
    const rebindArgs: string[] = [];
    if (await exists(unityDataDir)) {
      rebindArgs.push("--unity-data", unityDataDir);
    }

    const activeDlls: string[] = [];
    let requireZeroUnresolved = true;
    for (const plugin of config.rebindPlugins) {
      const metaPath = resolve(config.targetDir, `${plugin.dll}.meta`);
      if (await exists(metaPath)) {
        rebindArgs.push("--dll-meta", metaPath);
        activeDlls.push(plugin.dll);
        if (plugin.allowUnresolved) requireZeroUnresolved = false;
      } else {
        logger.info(`  Skipping absent plugin meta: ${plugin.dll}.meta`);
      }
    }

    if (config.remapShaders) {
      for (const dir of config.dummyShaderDirs) {
        const fullDir = resolve(config.targetDir, dir);
        if (await exists(fullDir)) rebindArgs.push("--dummy-shader-dir", fullDir);
      }
    }
    if (config.remapComputes) {
      for (const dir of config.dummyComputeDirs) {
        const fullDir = resolve(config.targetDir, dir);
        if (await exists(fullDir)) rebindArgs.push("--dummy-compute-dir", fullDir);
      }
    }
    if (requireZeroUnresolved) {
      rebindArgs.push("--fail-on-unresolved");
    }

    const report = await runSfmRebind(config, "upm-plugins", rebindArgs, signal);
    logger.info(`UPM rebind finished (exit ${report.exitCode}): ${JSON.stringify(report.summary)}`);
    if (report.exitCode !== 0) {
      throw new Error(`UPM plugin rebind failed (exit ${report.exitCode}): ${JSON.stringify(report.summary)}`);
    }

    const pluginsRemoved: string[] = [];
    for (const relDll of activeDlls) {
      if (await removePluginAndMeta(config.targetDir, relDll, config.dryRun)) {
        pluginsRemoved.push(relDll);
      }
    }
    logger.info(`Removed ${pluginsRemoved.length} rebound UPM stub plugin(s)`);
    summary.rebind = { report, pluginsRemoved };
  }

  // Phase 4: Verify clean C# compilation via Unity batchmode + Sfm.Tools parse-log
  if (shouldRun(config.phase, "verify-compile")) {
    logger.info("=== Phase 4: verify-compile (Unity batchmode compile #2) ===");
    const unitySh = join(config.targetDir, "Tools", "unity.sh");
    if (config.dryRun) {
      summary.verifyCompile = { unityExitCode: 0, errors: 0, warnings: 0, sampleErrors: [] };
    } else {
      const compileRes = await runChecked("bash", [unitySh, "compile"], {
        cwd: config.targetDir,
        allowNonZero: true,
        signal,
      });
      const logPath = join(config.targetDir, "Logs", "batch-compile.log");
      const parseRes = await runChecked(
        "dotnet",
        [config.sfmToolsDll, "unity", "parse-log", "--log", logPath],
        { allowNonZero: true, signal },
      );
      let parsed: Record<string, unknown> = {};
      try {
        parsed = JSON.parse(parseRes.stdout);
      } catch {
        parsed = { rawStdout: parseRes.stdout };
      }
      const errors = typeof parsed.totalErrors === "number"
        ? parsed.totalErrors
        : (compileRes.code === 0 ? 0 : 1);
      const warnings = typeof parsed.totalWarnings === "number" ? parsed.totalWarnings : 0;
      const sampleErrors = Array.isArray(parsed.errorsByCode) ? parsed.errorsByCode : [];

      logger.info(`Final compile: unityExitCode=${compileRes.code}, errors=${errors}, warnings=${warnings}`);
      summary.verifyCompile = {
        unityExitCode: compileRes.code,
        errors,
        warnings,
        sampleErrors,
      };
    }
  }

  summary.durationMs = Date.now() - startedAt;
  return summary;
}

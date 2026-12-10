import { ensureDir } from "@std/fs/ensure-dir";
import { walk } from "@std/fs/walk";
import type { Logger } from "@std/log";
import { dirname, join, relative, resolve } from "@std/path";
import type { LocalAssemblySpec, UnityBootstrapConfig } from "./config.ts";
import {
  buildAsmdefMeta,
  buildCsMeta,
  compileExcludeMatchers,
  deterministicGuid,
  ensureFolderMetaTree,
  exists,
  isExcluded,
  patchManifestJson,
  removePluginAndMeta,
} from "./fs_ops.ts";
import {
  assertNoUpmResolutionErrors,
  type CompileLogReport,
  type RebindReport,
  runSfmParseLog,
  runSfmRebind,
  runUnityCompile,
  syncDirectory,
} from "./unity_runner.ts";

export interface PrepareResult {
  primaryScriptsCopied: number;
  primaryScriptsSkipped: number;
  localAssembliesInstalled: string[];
  externalPluginsReplaced: string[];
  packagesMerged: number;
  pluginsRemoved: string[];
  localRebinds: RebindReport[];
}

export interface ResolvePackagesResult {
  unityExitCode: number;
  packageCacheEntries: number;
}

export interface RebindPhaseResult {
  report: RebindReport;
  pluginsRemoved: string[];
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

export async function runPreparePhase(
  config: UnityBootstrapConfig,
  logger: Logger,
  signal?: AbortSignal,
): Promise<PrepareResult> {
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

  const excludeMatchers = compileExcludeMatchers(config.excludeFiles);

  for (const sub of ["Assets", "Packages", "ProjectSettings"]) {
    await syncDirectory(
      join(config.exportedProjectDir, sub),
      join(config.targetDir, sub),
      config.dryRun,
      logger,
      signal,
      sub === "Assets" ? config.excludeAssets : [],
    );
  }

  await syncDirectory(config.templateDir, config.targetDir, config.dryRun, logger, signal);
  const unitySh = join(config.targetDir, "Tools", "unity.sh");
  if (!config.dryRun && (await exists(unitySh))) {
    await Deno.chmod(unitySh, 0o755).catch(() => {});
  }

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

  const localAssembliesInstalled: string[] = [];
  const localRebinds: RebindReport[] = [];
  for (const asm of config.localAssemblies) {
    const report = await installLocalAssembly(config, asm, excludeMatchers, logger, signal);
    localAssembliesInstalled.push(asm.name);
    if (report) localRebinds.push(report);
  }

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

  const { configured, updated } = await patchManifestJson(
    config.targetDir,
    config.exportedProjectDir,
    config.packages,
    config.dryRun,
  );
  logger.info(`Patched Packages/manifest.json (${configured} configured, ${updated} updated)`);

  const pluginsRemoved: string[] = [];
  for (const relDll of config.removePlugins) {
    if (await removePluginAndMeta(config.targetDir, relDll, config.dryRun)) {
      pluginsRemoved.push(relDll);
    }
  }
  logger.info(`Removed ${pluginsRemoved.length} zero-ref stub plugin(s)`);

  return {
    primaryScriptsCopied,
    primaryScriptsSkipped,
    localAssembliesInstalled,
    externalPluginsReplaced,
    packagesMerged: configured,
    pluginsRemoved,
    localRebinds,
  };
}

export async function runResolvePackagesPhase(
  config: UnityBootstrapConfig,
  logger: Logger,
  signal?: AbortSignal,
): Promise<ResolvePackagesResult> {
  logger.info("=== Phase 2: resolve-packages (Unity batchmode compile #1) ===");
  const unityExitCode = await runUnityCompile(config.targetDir, config.dryRun, signal);
  logger.info(`Unity compile #1 exited with code ${unityExitCode} (stub DLLs may remain until Phase 3).`);

  await assertNoUpmResolutionErrors(config.targetDir, config.dryRun);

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
  return { unityExitCode, packageCacheEntries };
}

export async function runRebindPhase(
  config: UnityBootstrapConfig,
  unityDataDir: string,
  logger: Logger,
  signal?: AbortSignal,
): Promise<RebindPhaseResult> {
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
  return { report, pluginsRemoved };
}

export async function runVerifyCompilePhase(
  config: UnityBootstrapConfig,
  logger: Logger,
  signal?: AbortSignal,
): Promise<CompileLogReport> {
  logger.info("=== Phase 4: verify-compile (Unity batchmode compile #2) ===");
  const unityExitCode = await runUnityCompile(config.targetDir, config.dryRun, signal);
  const report = await runSfmParseLog(config, unityExitCode, signal);
  logger.info(
    `Final compile: unityExitCode=${report.unityExitCode}, errors=${report.errors}, warnings=${report.warnings}`,
  );
  return report;
}

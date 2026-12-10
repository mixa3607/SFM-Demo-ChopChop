import { deepMerge } from "@std/collections/deep-merge";
import { dirname, join, resolve } from "@std/path";
import { z } from "zod";
import {
  applyOverrides,
  defaultSfmToolsDll,
  dumpRepoToolConfig,
  type Override,
  readSettingsFile,
  validateSettings,
} from "../../../tools/deno/lib/config.ts";
import { findRepoRoot } from "../../../tools/deno/lib/paths.ts";

const directory = import.meta.dirname!;

const relativePath = z
  .string()
  .trim()
  .min(1)
  .refine(
    (value) =>
      !value.startsWith("/") &&
      !value.includes("\\") &&
      !value.split("/").some((part) => part === "" || part === "." || part === ".."),
    "Expected a normalized relative path without '..'",
  );

const localAssemblySchema = z.strictObject({
  name: z.string().trim().min(1),
  destDir: relativePath,
  stubDll: relativePath.nullable().optional(),
  references: z.array(z.string().trim().min(1)).default([]),
  allowUnsafeCode: z.boolean().default(false),
  autoReferenced: z.boolean().default(true),
});

const rebindPluginSchema = z.strictObject({
  dll: relativePath,
  allowUnresolved: z.boolean().default(false),
});

const externalPluginSchema = z.strictObject({
  source: z.string().trim().min(1),
  dest: relativePath,
  preserveMeta: z.boolean().default(true),
});

export const phaseSchema = z.enum(["all", "prepare", "resolve-packages", "rebind", "verify-compile"]);
export type BootstrapPhase = z.infer<typeof phaseSchema>;

const sectionSchema = z.strictObject({
  targetDir: z.string().trim().min(1).nullable().optional(),
  exportedProjectDir: z.string().trim().min(1),
  loweredRoot: z.string().trim().min(1),
  templateDir: z.string().trim().min(1),
  primaryAssembly: z.string().trim().min(1).default("Assembly-CSharp"),
  primaryAssemblyDest: relativePath.default("Assets/Scripts/Assembly-CSharp"),
  excludeFiles: z.array(z.string().trim().min(1)).default([]),
  packages: z.record(z.string().trim().min(1), z.string().trim().min(1)).default({}),
  localAssemblies: z.array(localAssemblySchema).default([]),
  rebindPlugins: z.array(rebindPluginSchema).default([]),
  removePlugins: z.array(relativePath).default([]),
  externalPlugins: z.array(externalPluginSchema).default([]),
  remapShaders: z.boolean().default(true),
  dummyShaderDirs: z.array(relativePath).default(["Assets/Shader"]),
  remapComputes: z.boolean().default(false),
  dummyComputeDirs: z.array(relativePath).default([]),
  unityExe: z.string().trim().min(1).nullable().optional(),
  sfmToolsDll: z.string().trim().min(1).nullable().optional(),
  phase: phaseSchema.default("all"),
  dryRun: z.boolean().default(false),
});

const rootSchema = z.object({
  game: z.object({
    name: z.string().trim().min(1),
    version: z.string().trim().min(1),
    unityVersion: z.string().trim().min(1),
    langVersion: z.string().trim().min(1).optional(),
  }),
  unityProject: z.object({
    repo: z.string().trim().min(1).nullable().optional(),
    branch: z.string().trim().min(1).nullable().optional(),
    localDir: z.string().trim().min(1).nullable().optional(),
  }).optional(),
  unityProjectBootstrap: sectionSchema,
});

export type LocalAssemblySpec = z.infer<typeof localAssemblySchema>;
export type RebindPluginSpec = z.infer<typeof rebindPluginSchema>;
export type ExternalPluginSpec = z.infer<typeof externalPluginSchema>;

export interface UnityBootstrapConfig {
  repoRoot: string;
  game: {
    name: string;
    version: string;
    unityVersion: string;
    langVersion?: string;
  };
  targetDir: string;
  exportedProjectDir: string;
  loweredRoot: string;
  templateDir: string;
  primaryAssembly: string;
  primaryAssemblyDest: string;
  excludeFiles: string[];
  packages: Record<string, string>;
  localAssemblies: LocalAssemblySpec[];
  rebindPlugins: RebindPluginSpec[];
  removePlugins: string[];
  externalPlugins: ExternalPluginSpec[];
  remapShaders: boolean;
  dummyShaderDirs: string[];
  remapComputes: boolean;
  dummyComputeDirs: string[];
  unityExe: string | null;
  sfmToolsDll: string;
  phase: BootstrapPhase;
  dryRun: boolean;
}

export async function loadConfig(
  profiles: string[] = [],
  overrides: Override[] = [],
): Promise<UnityBootstrapConfig> {
  const repoRoot = await findRepoRoot(directory);

  // Merge: tool appsettings.yaml -> repo layered config (game.yaml + config/unity-project-bootstrap.yaml + *.local.yaml)
  // -> CLI --config profiles -> CLI --set overrides.
  const defaults = await readSettingsFile(join(directory, "appsettings.yaml"));
  const repoLayer = await dumpRepoToolConfig("unity-project-bootstrap", repoRoot);
  let settings = deepMerge(defaults, repoLayer, { arrays: "replace" });

  for (const profilePath of profiles) {
    const full = resolve(profilePath);
    const layer = await readSettingsFile(full);
    settings = deepMerge(settings, layer, { arrays: "replace" });
  }

  if (overrides.length > 0) {
    applyOverrides(settings, overrides);
  }

  const parsed = validateSettings(rootSchema, settings);
  const section = parsed.unityProjectBootstrap;

  const rawTarget = section.targetDir ?? parsed.unityProject?.localDir;
  if (!rawTarget) {
    throw new Error(
      "Missing target Unity project directory. Set unityProject.localDir in game.local.yaml or unityProjectBootstrap.targetDir.",
    );
  }

  const resolveFromRepo = (p: string) => resolve(repoRoot, p);

  return {
    repoRoot,
    game: parsed.game,
    targetDir: resolveFromRepo(rawTarget),
    exportedProjectDir: resolveFromRepo(section.exportedProjectDir),
    loweredRoot: resolveFromRepo(section.loweredRoot),
    templateDir: resolveFromRepo(section.templateDir),
    primaryAssembly: section.primaryAssembly,
    primaryAssemblyDest: section.primaryAssemblyDest,
    excludeFiles: section.excludeFiles,
    packages: section.packages,
    localAssemblies: section.localAssemblies,
    rebindPlugins: section.rebindPlugins,
    removePlugins: section.removePlugins,
    externalPlugins: section.externalPlugins.map((ext) => ({
      ...ext,
      source: resolveFromRepo(ext.source),
    })),
    remapShaders: section.remapShaders,
    dummyShaderDirs: section.dummyShaderDirs,
    remapComputes: section.remapComputes,
    dummyComputeDirs: section.dummyComputeDirs,
    unityExe: section.unityExe ? resolveFromRepo(section.unityExe) : null,
    sfmToolsDll: section.sfmToolsDll ? resolveFromRepo(section.sfmToolsDll) : defaultSfmToolsDll(repoRoot),
    phase: section.phase,
    dryRun: section.dryRun,
  };
}

export function resolveProfileBase(profilePath: string): string {
  return dirname(resolve(profilePath));
}

import { assertEquals, assertMatch, assertRejects } from "@std/assert";
import { ensureDir } from "@std/fs/ensure-dir";
import { join, resolve } from "@std/path";
import { parse as parseYaml } from "@std/yaml";
import { bootstrapSectionSchema } from "../config.ts";
import {
  compileExcludeMatchers,
  deterministicGuid,
  ensureFolderMetaTree,
  ensureUrpProjectSettings,
  exists,
  isExcluded,
  patchManifestJson,
  removePluginAndMeta,
} from "../fs_ops.ts";
import { unpackUnityPackage } from "../package_resources.ts";

Deno.test("deterministicGuid produces stable 32-char lowercase hex GUIDs", async () => {
  const first = await deterministicGuid("sfm-cs:Assets/Scripts/UOP1.StateMachine/State.cs");
  const second = await deterministicGuid("sfm-cs:Assets/Scripts/UOP1.StateMachine/State.cs");
  const other = await deterministicGuid("sfm-cs:Assets/Scripts/UOP1.StateMachine/Condition.cs");
  assertEquals(first, second);
  assertMatch(first, /^[0-9a-f]{32}$/);
  assertEquals(first === other, false);
});

Deno.test("compileExcludeMatchers filters generated Cpp2IL and build artifacts", () => {
  const matchers = compileExcludeMatchers(["Cpp2ILInjected/**", "*.csproj", "bin/**", "obj/**"]);
  assertEquals(isExcluded("Cpp2ILInjected/Cpp2ILHelpers.cs", matchers), true);
  assertEquals(isExcluded("Assembly-CSharp.csproj", matchers), true);
  assertEquals(isExcluded("bin/Debug/net10.0/Assembly-CSharp.dll", matchers), true);
  assertEquals(isExcluded("obj/project.assets.json", matchers), true);
  assertEquals(isExcluded("SfmReconstructionAttribute.cs", matchers), false);
  assertEquals(isExcluded("UOP1/Pool/PoolSO.cs", matchers), false);
});

Deno.test("patchManifestJson merges pinned UPM packages while preserving built-in modules", async () => {
  const temp = await Deno.makeTempDir({ prefix: "sfm-bootstrap-manifest-" });
  try {
    const exportedDir = join(temp, "exported");
    const targetDir = join(temp, "target");
    await ensureDir(join(exportedDir, "Packages"));
    await ensureDir(join(targetDir, "Packages"));
    await Deno.writeTextFile(
      join(exportedDir, "Packages", "manifest.json"),
      JSON.stringify({ dependencies: { "com.unity.modules.ui": "1.0.0" } }, null, 2),
    );

    const dryResult = await patchManifestJson(
      targetDir,
      exportedDir,
      { "com.unity.addressables": "1.19.4", "com.unity.cinemachine": "2.7.8" },
      true,
    );
    assertEquals(dryResult, { configured: 2, updated: 2 });

    const applyResult = await patchManifestJson(
      targetDir,
      exportedDir,
      { "com.unity.addressables": "1.19.4", "com.unity.cinemachine": "2.7.8" },
      false,
    );
    assertEquals(applyResult, { configured: 2, updated: 2 });

    const written = JSON.parse(await Deno.readTextFile(join(targetDir, "Packages", "manifest.json")));
    assertEquals(written.dependencies, {
      "com.unity.addressables": "1.19.4",
      "com.unity.cinemachine": "2.7.8",
      "com.unity.modules.ui": "1.0.0",
    });

    const second = await patchManifestJson(
      targetDir,
      exportedDir,
      { "com.unity.addressables": "1.19.4", "com.unity.cinemachine": "2.7.8" },
      false,
    );
    assertEquals(second, { configured: 2, updated: 0 });
  } finally {
    await Deno.remove(temp, { recursive: true });
  }
});

Deno.test("ensureFolderMetaTree and removePluginAndMeta handle Assets folder metas and stub deletion", async () => {
  const temp = await Deno.makeTempDir({ prefix: "sfm-bootstrap-meta-" });
  try {
    const leaf = join(temp, "Assets", "Scripts", "UOP1.StateMachine");
    await ensureDir(leaf);
    await ensureFolderMetaTree(temp, leaf, false);

    const meta = await Deno.readTextFile(`${leaf}.meta`);
    assertMatch(meta, /folderAsset: yes/);
    assertMatch(meta, /guid: [0-9a-f]{32}/);

    const pluginsDir = join(temp, "Assets", "Plugins");
    await ensureDir(pluginsDir);
    await Deno.writeTextFile(join(pluginsDir, "Stub.dll"), "");
    await Deno.writeTextFile(join(pluginsDir, "Stub.dll.meta"), "guid: 11111111111111111111111111111111\n");

    assertEquals(await removePluginAndMeta(temp, "Assets/Plugins/Stub.dll", true), true);
    assertEquals(await removePluginAndMeta(temp, "Assets/Plugins/Stub.dll", false), true);
    assertEquals(await removePluginAndMeta(temp, "Assets/Plugins/Stub.dll", false), false);
  } finally {
    await Deno.remove(temp, { recursive: true });
  }
});

async function buildSyntheticTarGz(
  entries: Array<{ name: string; content: string | Uint8Array }>,
): Promise<Uint8Array> {
  const encoder = new TextEncoder();
  const blocks: Uint8Array[] = [];

  for (const entry of entries) {
    const data = typeof entry.content === "string" ? encoder.encode(entry.content) : entry.content;
    const header = new Uint8Array(512);
    header.set(encoder.encode(entry.name).subarray(0, 100), 0);
    header.set(encoder.encode("0000644\0"), 100);
    header.set(encoder.encode("0000000\0"), 108);
    header.set(encoder.encode("0000000\0"), 116);
    header.set(encoder.encode(`${data.length.toString(8).padStart(11, "0")}\0`), 124);
    header.set(encoder.encode("00000000000\0"), 136);
    header.fill(0x20, 148, 156);
    header[156] = 0x30; // '0' regular file
    header.set(encoder.encode("ustar\0"), 257);
    header.set(encoder.encode("00"), 263);

    let checksum = 0;
    for (let i = 0; i < 512; i++) checksum += header[i];
    header.set(encoder.encode(`${checksum.toString(8).padStart(6, "0")}\0 `), 148);

    blocks.push(header);
    const paddedLen = Math.ceil(data.length / 512) * 512;
    const body = new Uint8Array(paddedLen);
    body.set(data, 0);
    blocks.push(body);
  }

  blocks.push(new Uint8Array(1024));
  const totalLen = blocks.reduce((acc, b) => acc + b.length, 0);
  const tar = new Uint8Array(totalLen);
  let offset = 0;
  for (const block of blocks) {
    tar.set(block, offset);
    offset += block.length;
  }

  const stream = new Blob([tar]).stream().pipeThrough(new CompressionStream("gzip"));
  return new Uint8Array(await new Response(stream).arrayBuffer());
}

Deno.test("bootstrapSectionSchema parses new config options and Chop Chop config", async () => {
  const defaults = bootstrapSectionSchema.parse({ templateDir: "unity-project/template" });
  assertEquals(defaults.unpackPackageResources, []);
  assertEquals(defaults.dedupDummyShaders, false);
  assertEquals(defaults.fixSerializeRefV1, false);
  assertEquals(defaults.urpMaterialVersion, undefined);

  const repoRoot = resolve(import.meta.dirname!, "..", "..", "..", "..");
  const baseYaml = parseYaml(await Deno.readTextFile(join(import.meta.dirname!, "..", "appsettings.yaml"))) as {
    unityProjectBootstrap: Record<string, unknown>;
  };
  const gameYaml = parseYaml(
    await Deno.readTextFile(join(repoRoot, "config", "unity-project-bootstrap.yaml")),
  ) as { unityProjectBootstrap: Record<string, unknown> };

  const parsed = bootstrapSectionSchema.parse({
    ...baseYaml.unityProjectBootstrap,
    ...gameYaml.unityProjectBootstrap,
  });
  assertEquals(parsed.dedupDummyShaders, true);
  assertEquals(parsed.fixSerializeRefV1, true);
  assertEquals(parsed.urpMaterialVersion, 4);
  assertEquals(parsed.unpackPackageResources, [
    {
      packagePrefix: "com.unity.textmeshpro@",
      unitypackageGlob: "*Essential*.unitypackage",
      includePrefix: "Assets/TextMesh Pro/Shaders",
    },
  ]);
});

Deno.test("unpackUnityPackage filters by includePrefix, preserves asset+meta, and rejects path traversal", async () => {
  const temp = await Deno.makeTempDir({ prefix: "sfm-bootstrap-unitypkg-" });
  try {
    const pkgPath = join(temp, "TMP Essential Resources.unitypackage");
    const targetDir = join(temp, "project");
    await ensureDir(targetDir);

    const archive = await buildSyntheticTarGz([
      { name: "aaaa1111/pathname", content: "Assets/TextMesh Pro/Shaders\n" },
      { name: "aaaa1111/asset.meta", content: "fileFormatVersion: 2\nguid: aaaa1111aaaa1111aaaa1111aaaa1111\n" },
      { name: "bbbb2222/pathname", content: "Assets/TextMesh Pro/Shaders/TMP_SDF.shader" },
      { name: "bbbb2222/asset", content: 'Shader "TextMeshPro/Distance Field" {}\n' },
      { name: "bbbb2222/asset.meta", content: "fileFormatVersion: 2\nguid: bbbb2222bbbb2222bbbb2222bbbb2222\n" },
      { name: "cccc3333/pathname", content: "Assets/TextMesh Pro/Fonts/LiberationSans.ttf" },
      { name: "cccc3333/asset", content: "font-bytes" },
      { name: "cccc3333/asset.meta", content: "fileFormatVersion: 2\nguid: cccc3333cccc3333cccc3333cccc3333\n" },
    ]);
    await Deno.writeFile(pkgPath, archive);

    const dry = await unpackUnityPackage(pkgPath, targetDir, "Assets/TextMesh Pro/Shaders", true);
    assertEquals(dry.filesWritten, 1);
    assertEquals(dry.metasWritten, 2);
    assertEquals(dry.dirsCreated, 1);
    assertEquals(await exists(join(targetDir, "Assets/TextMesh Pro/Shaders/TMP_SDF.shader")), false);

    const applied = await unpackUnityPackage(pkgPath, targetDir, "Assets/TextMesh Pro/Shaders", false);
    assertEquals(applied.filesWritten, 1);
    assertEquals(applied.metasWritten, 2);
    assertEquals(applied.dirsCreated, 1);

    assertEquals(
      await Deno.readTextFile(join(targetDir, "Assets/TextMesh Pro/Shaders/TMP_SDF.shader")),
      'Shader "TextMeshPro/Distance Field" {}\n',
    );
    assertMatch(
      await Deno.readTextFile(join(targetDir, "Assets/TextMesh Pro/Shaders/TMP_SDF.shader.meta")),
      /guid: bbbb2222bbbb2222bbbb2222bbbb2222/,
    );
    assertMatch(
      await Deno.readTextFile(join(targetDir, "Assets/TextMesh Pro/Shaders.meta")),
      /guid: aaaa1111aaaa1111aaaa1111aaaa1111/,
    );
    assertEquals(await exists(join(targetDir, "Assets/TextMesh Pro/Fonts/LiberationSans.ttf")), false);

    for (const evilPath of ["../escape.txt", "Assets/TextMesh Pro/Shaders/../../escape.txt", "/etc/passwd"]) {
      const evilPkg = join(temp, "evil.unitypackage");
      await Deno.writeFile(
        evilPkg,
        await buildSyntheticTarGz([
          { name: "deadbeef/pathname", content: evilPath },
          { name: "deadbeef/asset", content: "owned" },
        ]),
      );
      await assertRejects(
        () => unpackUnityPackage(evilPkg, targetDir, "Assets/TextMesh Pro/Shaders", false),
        Error,
        "path traversal rejected",
      );
      assertEquals(await exists(join(temp, "escape.txt")), false);
    }
  } finally {
    await Deno.remove(temp, { recursive: true });
  }
});

Deno.test("ensureUrpProjectSettings writes URPProjectSettings.asset idempotently", async () => {
  const temp = await Deno.makeTempDir({ prefix: "sfm-bootstrap-urp-" });
  try {
    const settingsPath = join(temp, "ProjectSettings", "URPProjectSettings.asset");

    assertEquals(await ensureUrpProjectSettings(temp, 4, true), true);
    assertEquals(await exists(settingsPath), false);

    assertEquals(await ensureUrpProjectSettings(temp, 4, false), true);
    const content = await Deno.readTextFile(settingsPath);
    assertMatch(content, /guid: 247994e1f5a72c2419c26a37e9334c01/);
    assertMatch(content, /m_LastMaterialVersion: 4/);

    await Deno.writeTextFile(settingsPath, `${content}# preserved\n`);
    assertEquals(await ensureUrpProjectSettings(temp, 99, false), false);
    assertMatch(await Deno.readTextFile(settingsPath), /# preserved/);
  } finally {
    await Deno.remove(temp, { recursive: true });
  }
});

import { assertEquals, assertMatch } from "@std/assert";
import { ensureDir } from "@std/fs/ensure-dir";
import { join } from "@std/path";
import {
  compileExcludeMatchers,
  deterministicGuid,
  ensureFolderMetaTree,
  isExcluded,
  patchManifestJson,
  removePluginAndMeta,
} from "../fs_ops.ts";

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

# Unity Project Bootstrap — Pre-Handoff Facts & Design

Evidence collected from `extracted/unity-assets/`, `extracted/lowered-cs/`, `extracted/il2cpp-metadata/`, `original/files/ChopChop_Data/StreamingAssets/aa/`, and Unity `2020.3.17f1` before Hard-Lock #2 to design a reproducible bootstrap bridge between Stage 2 and Stage 3.

## 1. Orphan Unity Repository Setup

- Local NTFS path (`game.local.yaml` `unityProject.localDir`): `D:\PROJECTS\GITHUB\mixa3607--SFM-Demo-ChopChop`
- Remote (`game.yaml` `unityProject.repo` / `branch`): `git@github.com:mixa3607/SFM-Demo-ChopChop.git`, orphan branch `unity-project`
- Initialized via native Windows Git + Git LFS (`git init -b unity-project`, `git lfs install --local`) with `.gitignore` and `.gitattributes` from `unity-project/template/` (root commit `52660d0`). Not pushed yet.
- Installed Unity Editor confirmed: `D:\Program Files\Unity\Hub\Editor\2020.3.17f1\Editor\Unity.exe`.

## 2. Script Tree Parity (`lowered-cs` vs `ExportedProject`)

- **`Assembly-CSharp`**:
  - `ExportedProject/Assets/Scripts/Assembly-CSharp/`: 346 `.cs` files (each with an AssetRipper `.cs.meta` GUID referenced by scenes/prefabs/SOs).
  - `extracted/lowered-cs/output/Assembly-CSharp/`: 348 `.cs` files.
  - **346/346 paths match 1-to-1.** Only 2 extra files exist in `lowered-cs`:
    - `Cpp2ILInjected/Cpp2ILHelpers.cs` — exclude during bootstrap.
    - `SfmReconstructionAttribute.cs` — copy into Unity (`[Sfm.Reconstruction]` stamps reference it).
  - `Properties/AssemblyInfo.cs` is identical in both (`AssemblyVersion("0.0.0.0")`).
- **`UOP1.StateMachine`**:
  - Exported by AssetRipper as a stub plugin `Assets/Plugins/UOP1.StateMachine.dll` (`guid: b39721bd3eea8bdb618067b6faa4cd23`, **167 refs across 91 YAML files**).
  - Bootstrap copies `extracted/lowered-cs/output/UOP1.StateMachine/` into `Assets/Scripts/UOP1.StateMachine/`, writes `UOP1.StateMachine.asmdef` + deterministic `.cs.meta` files, runs `sfm-tools unity rebind --dll-meta Assets/Plugins/UOP1.StateMachine.dll.meta --fail-on-unresolved`, and removes the stub DLL.

## 3. Plugin Stub DLL Audit (19 DLLs in `ExportedProject/Assets/Plugins/`)

All 19 DLLs exported by AssetRipper under `Assets/Plugins/` are IL2CPP stub assemblies (verified via `ilspycmd` on `DOTween.dll`). `ExportedProject/Packages/manifest.json` contains only built-in `com.unity.modules.*` entries and zero UPM packages.

| Stub DLL | YAML Refs | Files | Action | Target Package / Source | Evidence for Version |
| --- | ---: | ---: | --- | --- | --- |
| `UnityEngine.UI.dll` | 1,807 | 65 | rebind + remove | `com.unity.ugui` `1.0.0` | Unity 2020.3.17f1 built-in |
| `Cinemachine.dll` | 1,067 | 115 | rebind + remove | `com.unity.cinemachine` `2.7.8` | Exact string `"2.7.8"` in `il2cpp.sqlite` |
| `Unity.Timeline.dll` | 761 | 126 | rebind + remove | `com.unity.timeline` `1.4.8` | Unity 2020.3.17f1 verified |
| `Unity.TextMeshPro.dll` | 469 | 46 | rebind + remove | `com.unity.textmeshpro` `3.0.6` | Unity 2020.3.17f1 verified |
| `Unity.Localization.dll` | 420 | 66 | rebind + remove | `com.unity.localization` `1.0.5` / `1.1.1` | `LocalizationSettings` schema + Addressables `1.19.4` |
| `Unity.Animation.Rigging.dll` | 295 | 60 | rebind + remove | `com.unity.animation.rigging` `1.0.3` | Unity 2020.3.17f1 verified |
| `UOP1.StateMachine.dll` | 167 | 91 | rebind + remove | `extracted/lowered-cs/output/UOP1.StateMachine` | Reconstructed assembly + `.asmdef` |
| `Unity.RenderPipelines.Core.Runtime.dll` | 110 | 37 | rebind + remove | `com.unity.render-pipelines.core` `10.6.0` | Transitive via URP `10.6.0` |
| `Unity.InputSystem.dll` | 59 | 59 | rebind + remove | `com.unity.inputsystem` `1.1.0` | Exact string `"1.1.0"` in `il2cpp.sqlite` |
| `Unity.RenderPipelines.Universal.Runtime.dll` | 43 | 43 | rebind + remove | `com.unity.render-pipelines.universal` `10.6.0` | Unity 2020.3.17f1 verified |
| `Unity.Polybrush.dll` | 1 | 1 | rebind + remove | `com.unity.polybrush` `1.0.2` | 1 ref in `Assets/Scenes/WIP/TestingGround.unity` |
| `DOTween.dll` | 1 | 1 | replace in-place | External `DOTween` `1.2.420` (keep `.dll.meta` GUID) | Exact string `"1.2.420"` in `il2cpp.sqlite`; 1 ref in `Resources/DOTweenSettings.asset` |
| `Unity.Addressables.dll` | 0 | 0 | remove | `com.unity.addressables` `1.19.4` | Exact `"m_AddressablesVersion": "1.19.4"` in `aa/settings.json` |
| `Unity.ResourceManager.dll` | 0 | 0 | remove | Transitive via Addressables `1.19.4` | — |
| `Unity.Burst.dll` | 0 | 0 | remove | `com.unity.burst` `1.4.9` | Unity 2020.3.17f1 verified |
| `Unity.Mathematics.dll` | 0 | 0 | remove | `com.unity.mathematics` `1.2.1` | Unity 2020.3.17f1 verified |
| `Unity.RenderPipeline.Universal.ShaderLibrary.dll` | 0 | 0 | remove | Transitive via URP `10.6.0` | — |
| `System.Runtime.CompilerServices.Unsafe.dll` | 0 | 0 | remove | Provided by Unity / Burst / .NET | — |
| `clipper_library.dll` | 0 | 0 | remove | Transitive via Polybrush/ProBuilder | — |

## 4. Addressables & Shaders (Stage 3 Expectations)

- **Addressables**: `EditorBuildSettings.asset` enables only `Assets/Scenes/Initialization.unity`. All other 14 scenes, ScriptableObjects, prefabs, audio, and localization tables are loaded via Addressables. `original/files/ChopChop_Data/StreamingAssets/aa/catalog.json` contains 32 bundles and 1,699 internal asset IDs across groups (`datascriptableobjects`, `logicscriptableobjects`, `locationscenes`, `managerscenes`, `menuscenes`, `wipscenes`, `musictracks`, `sfx`, `settings`, `sharedprefabs`, `localization-*`).
- **Shaders**: 151 `.shader` files under `ExportedProject/Assets/Shader/` (`86` `UOP1/*`, `52` `Hidden/*`, `5` `Universal Render Pipeline/*`, `5` `TextMeshPro/*`, `2` `ProBuilder/*`, `1` `Shader Graphs/*`). All 151 are flagged as dummy/decompiled stubs and will be audited/fixed in Stage 3 via `./Tools/unity.sh verify-shaders`.

## 5. Proposed Bootstrap Contract (`unity-project/bootstrap.yaml` + `bootstrap.sh`)

```mermaid
flowchart LR
    A["extracted/unity-assets + lowered-cs + template"] --> B["Phase 1 (offline): copy skeleton, overlay scripts keeping .meta, add asmdef, patch manifest.json, rebind local assemblies"]
    B --> C["Phase 2 (Unity batchmode): compile #1 (resolve UPM PackageCache)"]
    C --> D["Phase 3: sfm-tools unity rebind for UPM stub DLLs + remove stubs + replace external plugins (DOTween)"]
    D --> E["Phase 4: compile #2 + sfm-tools unity parse-log (gate: 0 CS errors)"]
```

- **Declarative manifest (`unity-project/bootstrap.yaml`)**:
  - `packages`: pinned UPM dependencies merged into `Packages/manifest.json`.
  - `localAssemblies`: additional reconstructed assemblies (`UOP1.StateMachine`) with destination folder, `.asmdef` template, and stub DLL to rebind & remove.
  - `excludeFiles`: generated Cpp2IL artifacts excluded when overlaying `lowered-cs` (`Cpp2ILInjected/**`, `*.csproj`, `bin/**`, `obj/**`).
  - `rebindPlugins`: UPM stub DLLs rebound against `Library/PackageCache` + `BuiltInPackages` via `sfm-tools unity rebind` and removed afterward.
  - `removePlugins`: zero-ref stub DLLs deleted outright.
  - `externalPlugins`: non-UPM binary plugins replaced in-place preserving `.dll.meta` (`DOTween.dll`).
- **Reproducible runner (`unity-project/bootstrap.sh`)**: executes Phases 1–4 against `unityProject.localDir`, leaving the NTFS orphan repo ready for its first compiling commit.

## 6. Promotion & Verification (`unity-project-bootstrap`)

Promoted from research to [`tools/deno/unity-project-bootstrap/`](../../tools/deno/unity-project-bootstrap/README.md) with game-specific settings in [`config/unity-project-bootstrap.yaml`](../../config/unity-project-bootstrap.yaml), shared dataset roots (`datasets.exportedProjectDir`, `datasets.loweredRoot`) in [`game.yaml`](../../game.yaml), and external plugin acquisition in [`vendor/unity-plugins/`](../../vendor/unity-plugins/README.md) (`DOTween.dll` `v1.2.420`, SHA-256 verified).

End-to-end execution into `D:\PROJECTS\GITHUB\mixa3607--SFM-Demo-ChopChop`:
- **Phase 1 (`prepare`, 41s)**: synced 3.5 GB `ExportedProject` + `unity-project/template`, overlaid 347 `Assembly-CSharp` files keeping `.cs.meta` GUIDs (skipped 2: `Assembly-CSharp.csproj`, `Cpp2ILInjected/Cpp2ILHelpers.cs`), installed `UOP1.StateMachine` + `.asmdef`, rebound **167/167** `UOP1.StateMachine.dll` refs (`0 unresolved`, 91 files modified), replaced `DOTween.dll` preserving `.dll.meta`, patched `Packages/manifest.json` (12 UPM packages), removed 7 zero-ref stub DLLs.
- **Phase 2 (`resolve-packages`, 23s)**: Unity `2020.3.17f1` batchmode populated `Library/PackageCache/` with 53 packages (0 UPM resolution errors after pinning `com.unity.inputsystem: "1.1.1"` — added explicit UPM resolution-error check on `batch-compile.log`).
- **Phase 3 (`rebind`, 37s)**: after fixing `UnityRebindService.cs` to fallback-index `#if`-guarded package scripts (such as `InputSystemUIInputModule.cs` under `#if UNITY_INPUT_SYSTEM_ENABLE_UI`), rebound **4,241/4,241** script refs across all 10 UPM stub DLLs (`0 unresolved`, 468 files modified) plus **79** dummy shaders to real URP/TMP package shaders, and removed all 10 stub DLLs.
- **Phase 4 (`verify-compile`, 5m 19s)**: Unity `2020.3.17f1` full batchmode import and C# compilation exited **`0`** with **`0` C# errors** (`444` CS0649/etc. warnings). Built `Assembly-CSharp.dll` (377 KB), `UOP1.StateMachine.dll` (11.7 KB), and `Assembly-CSharp-Editor.dll` (20.4 KB).

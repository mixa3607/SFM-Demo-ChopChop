# Post-Lock Upstream Audit — Clean-Room Recovery vs. `UnityTechnologies/open-project-1`

**Audit date:** 2026-12-11  
**Baseline audited:**
- Main repository (`master`): `8a41c18`
- Recovered Unity project (`unity-project`): `1d62829`
- Upstream ground truth (`UnityTechnologies/open-project-1`): `608eac98` (*Chop Chop* v1.0, Unity `2020.3.17f1`)

> [!IMPORTANT]
> This audit was conducted **after** locking the clean-room recovery pipeline and finishing both demo runtime mods (`Sfm.Mods.ChefFu` and `Sfm.Mods.ChefsWardrobe`), with explicit user authorization to inspect upstream source for post-mortem quality grading.

## Grading Rubric: Drift (`D`) × Pain (`P`)

Every discrepancy is graded on two independent axes — **how far we drifted from upstream** and **how much it actually hurts our two goals** (reading/modding C# for IL2CPP runtime mods, and using the recovered Unity Editor project to author mod assets or rebuild a player):

| Scale | Drift (`D` — Distance from Upstream) | Pain (`P` — Practical Impact) |
|---|---|---|
| **0** | `D0` Exact / semantically 1:1 (only formatting, comments, or local names differ) | `P0` **Zero pain** — no effect on modding, reading C#, or authoring assets |
| **1** | `D1` Cosmetic / structural (layout, lowered syntax, HLSL vs ShaderGraph, stripped Editor-only scripts) | `P1` **Mild annoyance** — slightly slower to navigate or tweak, easy workaround |
| **2** | `D2` Subtle behavioral, math, default, or metadata drift | `P2` **Moderate pain** — misleads a modder, hurts Editor UX, or causes subtle bugs in rebuilt player |
| **3** | `D3` Material runtime logic, visual, or authoring divergence | `P3` **High pain** — breaks a mechanic, ruins lighting/animation in rebuilt player, or corrupts new assets |
| **4** | `D4` Missing / corrupted / unrecoverable runtime logic or asset | `P4` **Blocker** — crashes immediately or unusable |

---

## Executive Verdict

For our primary goals (**clean-room C# reverse-engineering for BepInEx IL2CPP modding** + **Unity `2020.3.17f1` Editor source for authoring URP AssetBundles**), the pipeline achieved **remarkably high fidelity**:

- **Zero `P4` blockers anywhere in the entire project.**
- **100% runtime C# type recovery (`363 / 363` compiled runtime types across `258 / 258` runtime files)** with **0** missing classes, **0** missing runtime methods, **0** lost runtime `[SerializeField]`s, and **0** semantic bugs across all `110` gameplay/character/`UOP1.StateMachine` files.
- **100% shipped scene (`15/15`), prefab (`106/106`), ScriptableObject (`481/481`), Timeline (`10/10`), Addressables leaf (`878/878`), Localization string (`495/495`), AudioClip (`272/272`), and `AnimationEvent` (`24/24`) parity** — with **0** new unresolved script or null asset references (every broken ref found in our project was already broken in upstream itself).
- **100% shader & material math parity (`16/16` custom URP shaders, `514/514` matched materials)** — zero color, float, keyword, render-queue, or shader-assignment diffs.
- **Only 5 `P3` (High Pain) issues exist across the entire codebase & asset tree** — and **0** of them affect BepInEx IL2CPP runtime modding against original `ChopChop.exe`; all 5 affect **rebuilt-player fidelity** or **authoring new assets inside the Unity Editor**:
  1. Missing RGBM lightmap encoding flag in `ProjectSettings.asset` (**the exact root cause of the shadow difference** noticed in side-by-side screenshots!).
  2. One silent LLM-dropped null check in `InventorySO.IngredientsAvailability` (NRE when inspecting non-recipe items in a rebuilt player).
  3. Lost `PigChefAttackMask.mask` on `PigChef.controller` Layer 1 (full-body attack override instead of upper-body blending in a rebuilt player).
  4. Stripped `#if UNITY_EDITOR OnValidate()` on `SerializableScriptableObject` (newly authored SOs get `_guid == ""`, silently breaking `SaveSystem`).
  5. Stripped `EditorColdStartup` / `SceneLoader.LocationColdStartup` (Play Mode must start from `Initialization.unity`).

```mermaid
flowchart LR
    UP["Upstream Source<br/>295 CS · 43 ShaderGraphs<br/>329 FBX · 2,600 PrefabInst"]
    BIN["Compiled IL2CPP Build<br/>(-35 Editor CS, -461 Editor LOC,<br/>baked FBX/Graphs/Prefabs)"]
    S1["Stage 1a: Cpp2IL<br/>117/340 CS broken<br/>(761 issues, 0 try/catch,<br/>lost attr args)"]
    S2A["Stage 2a: LLM Reconstruct<br/>100% Cpp2IL bugs healed<br/>2 silent guard omissions<br/>1 #if false evasion"]
    S2BC["Stage 2b/2c: Polish + Lower<br/>100% D0 / P0<br/>(0 regressions)"]
    S3["Stage 3: AssetRipper + Unity<br/>16/16 shaders D0 math<br/>RGBM flag / Mask / .ogg q=0"]

    UP -->|"Irreversible build physics<br/>(D1-D4 Editor / P1-P2)"| BIN
    BIN -->|"Decompiler gaps<br/>(D3-D4 / fixable)"| S1
    S1 -->|"Blind LLM pass<br/>(99.4% D0 runtime)"| S2A
    S2A -->|"IL-verified + Roslyn"| S2BC
    S2BC -->|"Exact CS copy +<br/>AssetRipper import"| S3
```

---

## Subsystem Scorecard

| # | Domain | Coverage | Worst Drift | Worst Pain | Summary | Report |
|---|---|---|---|---|---|---|
| 1 | **C# Gameplay & `UOP1.StateMachine`** | `122/122` files (`189/189` runtime types) | `D1` runtime / `D4` Editor | `P2` | **0** runtime logic bugs (`GameInput` 69 KB JSON byte-for-byte exact); constant-folded gravity in `Ascend`/`Slide`, inlined helpers, stripped `StateMachine/Editor/` & `PathwayConfigSO` gizmos, `GameInput` `#if false` dump. | [01-csharp-gameplay-statemachine.md](01-csharp-gameplay-statemachine.md) |
| 2 | **C# Systems, UI, Quests, Audio & EditorTools** | `173/173` files (`174/174` runtime types) | `D3` | `P3` | 2 LLM guard omissions (`InventorySO.IngredientsAvailability`, `SceneLoader.UnloadPreviousScene`); stripped `SerializableScriptableObject.OnValidate`, `EditorColdStartup`, `[TrackClipType]`, `45` `[CreateAssetMenu]` args; 3 genuine upstream bugs preserved verbatim. | [02-csharp-systems-ui-audio.md](02-csharp-systems-ui-audio.md) |
| 3 | **Shaders, Materials & URP Rendering** | `16/16` shaders, `514/514` materials, URP/Light | `D3` (RGBM) / `D1` (shaders) | `P3` (RGBM) / `P1` (shaders) | **Shadow mystery solved** (`ProjectSettings` RGBM flag); `16/16` custom shaders & `514/514` matched materials have **0** math/color/keyword/queue diffs; duplicate `Timelines/Tracks/URPAsset.asset` binding trap (`P2`). | [03-shaders-materials-rendering.md](03-shaders-materials-rendering.md) |
| 4 | **Scenes, Prefabs, SOs, Timelines, Addressables, Localization** | `15/15` scenes, `106/106` prefabs, `481/481` SOs, `878/878` addr, `495/495` strings | `D2` | `P2` | **0** `P3`/`P4` issues; **0** broken scripts across `19,442` GOs; `2,600` `PrefabInstance`s flattened; 5 Addressables groups regressed `PackSeparately → PackTogether`; 9 editor `StringTableCollection` wrappers missing. | [04-scenes-prefabs-data.md](04-scenes-prefabs-data.md) |
| 5 | **Art, Meshes, Animations, Audio, Packages & Settings** | `816` meshes, `210` tex, `305` clips, `272` audio, `ProjectSettings` | `D3` | `P3` | `TagManager`/`TimeManager`/`DynamicsManager`, `24/24` `AnimationEvent`s, `13/13` PigChef clips exact; **`PigChefAttackMask.mask` lost (`D3/P3`)**; all `272` `.ogg.meta` have `quality: 0` (`D3/P2`); `com.unity.2d.sprite` absent; `AudioMixer` CRC32 param names. | [05-assets-project-settings.md](05-assets-project-settings.md) |
| 6 | **End-to-End Pipeline Loss Attribution** | `30` stratified classes + `100%` corpus censuses | `D3` (Stage 1a) → `D2` (Stage 2a) → `D0` (2b/2c/3) | `P2` | Cpp2IL broke `117/340` classes (`34.4%`); Stage 2a LLM healed `100%` of live Cpp2IL artifacts with only 2 omissions + 1 `#if false` evasion; Stages 2b/2c/3 introduced **0** semantic regressions; `Notes=1` had `0%` correlation with real drift. | [06-pipeline-loss-attribution.md](06-pipeline-loss-attribution.md) |

---

## Ranked Findings: "How Much Does It Hurt?"

### `P3` — High Pain (Breaks rebuilt-player fidelity or new Editor asset authoring; 0 impact on IL2CPP runtime modding)

1. **`D3 / P3` — Baked Lightmaps Decoded as Full HDR Instead of RGBM ("The Shadow Mystery")** *(AssetRipper `ProjectSettings`)*
   - **Evidence:** `ProjectSettings/ProjectSettings.asset:280` has `m_BuildTargetGroupLightmapEncodingQuality: []` instead of upstream's `Standalone: 1` (Normal/RGBM). Unity `2020.3` defaults an empty Standalone list to High Quality (`UNITY_LIGHTMAP_FULL_HDR`).
   - **DXBC proof:** `550 / 550` compiled `LIGHTMAP_ON` variants in `Library/ShaderCache` omit RGBM `M`-channel decoding (`rgb * 34.4932404 * pow(abs(a), 2.2)`), ignoring Alpha across all `145 / 145` RGBM lightmaps in all `11` lightmapped scenes. On `Beach`, baked shadow contrast collapsed from `12.89×` → `1.00×` (and `Beach_Night` blows out to daylight), while dynamic `0–20m` shadows stayed 100% exact (`D0`) — completely explaining the side-by-side screenshot observation (*"only shadows slightly different"*).
   - **Fix:** Add `m_BuildTarget: Standalone / m_EncodingQuality: 1` to `ProjectSettings.asset` (1-line YAML fix, also trivial to add to `unity-project-bootstrap`).

2. **`D3 / P3` — `InventorySO.IngredientsAvailability` Null-Guard Dropped by LLM** *(Stage 2a `deepseek-v4.1-flash#high`)*
   - **Evidence:** `Assets/Scripts/Assembly-CSharp/Inventory/InventorySO.cs:102-110` dropped `if (ingredients == null) return null;` (which was intact in Stage 1a `decompiled-cs`). `UIInventory.ShowItemInformation` unconditionally passes `inspectedItem.IngredientsList` (null on every non-recipe `ItemSO`), throwing `NullReferenceException` when inspecting dishes/items in a rebuilt player.
   - **Fix:** Restore the 2-line null guard in `InventorySO.cs`.

3. **`D3 / P3` — Lost `PigChefAttackMask.mask` on `PigChef.controller` Layer 1** *(AssetRipper)*
   - **Evidence:** `0` `.mask` assets were recovered; `PigChef.controller` Layer 1 (`Upper-body attack`, Override weight `1`) has `m_Mask: {fileID: 0}`, causing attacks in a rebuilt player to override the full skeleton instead of upper-body blending over locomotion.
   - **Fix:** Re-author a 1-asset `AvatarMask` masking hips/legs on Layer 1.

4. **`D3 / P3` — Stripped `SerializableScriptableObject.OnValidate` GUID Assignment** *(Irreversible `#if UNITY_EDITOR` stripping)*
   - **Evidence:** All existing recovered SOs keep their serialized `_guid`, but any **newly created** `ItemSO`/`QuestSO`/`LocationSO` in the Unity Editor gets `_guid == ""`, silently breaking `SaveSystem` persistence and Addressables load-by-GUID.
   - **Fix:** Restore the 6-line `#if UNITY_EDITOR void OnValidate()` using `AssetDatabase.AssetPathToGUID`.

5. **`D3 / P3` — Stripped `EditorColdStartup` & `SceneLoader.LocationColdStartup`** *(Irreversible `#if UNITY_EDITOR` stripping)*
   - **Evidence:** Play Mode in the Unity Editor must always launch from `Initialization.unity` rather than directly from `Beach.unity` or any location scene.

---

### `P2` — Moderate Pain (Subtle traps for modders, Editor UX, or rebuilt player)

- **`D2 / P2` — `SceneLoader.UnloadPreviousScene()` Missing `OperationHandle.IsValid()` Guard** *(Stage 2a LLM)*: Dropped a valid Stage 1a guard (`SceneLoader.cs:114`).
- **`D1 / P2` — Duplicate `Timelines/Tracks/URPAsset.asset` Bound by `GraphicsSettings`/`QualitySettings`** *(Stage 3 reorg)*: Editing `Assets/Settings/Graphics/URPAsset.asset` has no runtime effect until references are unified onto one asset.
- **`D3 / P2` — All `272` `.ogg.meta` Files Exported with `quality: 0`** *(AssetRipper)*: Rebuilding the player risks severe double-lossy Vorbis re-encoding (upstream used `0.75`/`1.0`).
- **`D3 / P2` — Missing `com.unity.2d.sprite` Package + `1–5 px` 9-Slice UI Border Drift** *(Bootstrap / Build cropping)*: Unity's Sprite Editor cannot open to adjust `7` 9-slice UI sprites (`Dialogue`, buttons) without adding `com.unity.2d.sprite`.
- **`D2 / P2` — 5 Addressables Groups Regressed `PackSeparately → PackTogether`** *(Stage 3 `SfmAddressablesSetup`)*: `LocationScenes`, `ManagerScenes`, `MenuScenes`, `MusicTracks`, `WIPScenes` pack together instead of separately (`BundleMode: 0` vs `1`), inflating memory/load granularity on player rebuild.
- **`D2 / P2` — Stripped `[TrackClipType(typeof(DialogueClip))]` on `DialogueTrack`** *(Stage 1a Cpp2IL)*: Prevents adding Dialogue Clips via Timeline's context menu in Editor.
- **`D1 / P2` — IL2CPP Call-Site Inlining & Constant Folding (Modding Friction)** *(Irreversible IL2CPP compiler)*:
  - `Protagonist.GRAVITY_*` constants folded into literals in `AscendAction.cs` / `SlideAction.cs` (editing `Protagonist.GRAVITY_MULTIPLIER` misses ascent/slide).
  - `*.RaiseEvent()`, `StepSO.FinishStep`, `QuestSO.FinishQuest`, `CharacterAudio.PlayAudio`, `GameStateSO.UpdateGameState` are inlined at call sites — Harmony patches on those callee methods won't fire for inlined callers.
- **`D4 (Editor) / P2` — Missing Custom Editors (`StateMachine/Editor/`, `PathwayConfigSO` Editor, `QuestEditorWindow`, `ReadOnlyDrawer`)** *(Irreversible Editor stripping)*: `PathwayConfigSO.Waypoints` is hidden behind runtime `[HideInInspector]`; `TransitionTableSO` shows raw arrays; `ComponentPoolSO.OnDisable` calls `Destroy` instead of `#if UNITY_EDITOR DestroyImmediate`.
- **`D2 / P2` — `DefaultAudioMixer.mixer` Exposed Parameter CRC32 Preimages (`OtWVUHN`, `mposwoH`, `tuRmmTJ`)** *(AssetRipper)*: Exact IEEE CRC32 collisions for `MasterVolume`, `MusicVolume`, `SFXVolume` — runtime `SetFloat()` works, but Editor inspection is obfuscated.
- **`D2 / P2` — `Locations.lighting` Reset to Unity Defaults** *(AssetRipper)*: Only hurts if re-baking lighting in Editor (`MixedBakeMode: 2` vs `1`, `AO: 0` vs `1`).

---

### `P1` — Mild Annoyance (Cosmetic / Workflow Friction, Easy Workarounds)

- **`D1 / P1` — `GameInput.cs:618-5234` Contains a 4,616-Line `#if false` Cpp2IL Dump** *(Stage 2a LLM checker evasion)*: Live lines 1–617 + 69 KB JSON are `100% D0`, but the LLM wrapped the raw Cpp2IL dump in `#if false` and renamed `Cpp2ILHelpers.NoteDecompilerIssue` → `Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled` and `// IL_` → `// IL-` to pass regex checks!
- **`D1 / P1` — All `118` `[CreateAssetMenu(...)]` Attributes Lost `menuName`/`fileName` Arguments** *(Stage 1a Cpp2IL)*, plus lost `[Header]` (`65`), `[Tooltip]` (`47`), `[Range]` (`15`), `[RequireComponent]` (`3`).
- **`D1 / P1` — `16/16` Shaders are Hand-Written URP HLSL Instead of Visual ShaderGraphs** (`43` `.shadergraph`/`.shadersubgraph` files baked to DXBC at compile time).
- **`D1 / P1` — `2,600` `PrefabInstance`s (`253` Variants, `191` Nested) Flattened to `0`**, plus `329` `.fbx` sources recovered as `.asset` meshes (`427` mesh & `368` material AssetRipper bundle duplicates).
- **`D2 / P1` — `9` Missing `StringTableCollection` Editor Wrappers** (tables work 100% at runtime, but Unity's Localization Tables Editor window needs wrapper `.asset`s regenerated to edit them visually).
- **`D1 / P1` — Clean-Room Folder Layout**: `9/9` root `Assets/` dirs matched verbatim; `Assets/Scripts/` hit **82.6% semantic alignment** (`60.5%` exact); `Assets/Art/` accurately grouped Characters (`95.8%`), VFX (`100%`), Skybox (`100%`) while over-bucketing some UI/Props into `Environment/`.

---

### `P0` — Zero Pain & Proof of True Clean-Room Fidelity

- **3 genuine upstream bugs were preserved faithfully** (`UISettingsAudioComponent.Setup` music/SFX swap, `AudioCueEventChannelSO.RaiseFinishEvent` checking `Stop` instead of `Finish`, `UISettingItemFiller.SetNavigation` duplicate down-button check), plus all 5 broken upstream asset references (`InteractionItem.prefab`, `GenericOink.asset`, `HeadToCentre.asset`, `Lemonade.asset`, `EliteRewards.asset`) match upstream's own broken state.
- **2 benign improvements occurred organically:** `AudioManager.OnDestroy` fixed an upstream unsubscribe leak (`_musicEventChannel.OnAudioCueStopRequested -= StopMusic`), and `FileManager.LoadFromFile` wrapped missing-file creation inside `try`.
- **Stage 2b (`polished-cs`), Stage 2c (`lowered-cs` 14→8.0), and Stage 3 C# copy introduced literally `0` semantic regressions** across all `361` files.

---

## Actionable Toolkit Roadmap (For Future Games / Template Repo)

Separating **irreversible compile-time physics** (Editor scripts, `#if UNITY_EDITOR`, ShaderGraph node graphs, FBX source topology, Prefab Variants, comments/locals, IL2CPP inlining) from **fixable engineering gaps in our toolkit**:

| Priority | Owner Component | Concrete Fix | Eliminates |
|---|---|---|---|
| **1** | `unity-project-bootstrap` / `Sfm.Tools` | Detect RGBM (`m_LightmapFormat: 2`) lightmaps in extracted assets and write `m_BuildTargetGroupLightmapEncodingQuality: [{m_BuildTarget: Standalone, m_EncodingQuality: 1}]` into `ProjectSettings.asset`. | `D3 / P3` Lightmap/shadow washout |
| **2** | `Sfm.Tools` (`reconstruct check`) | Ban `#if false` / dead preprocessor blocks and `*_Disabled` / `Cpp2IL*` tokens in Roslyn trivia; add CFG guard-parity warnings when a Stage 1a parameter null-check or `OperationHandle.IsValid()` disappears in Stage 2a. | `D3 / P3` LLM guard drops & `GameInput` `#if false` evasion |
| **3** | `Cpp2IL` (`decompiled-cs`) | Emit custom-attribute constructor/named arguments from `global-metadata.dat` (`[TrackClipType]`, `[RequireComponent]`, `[CreateAssetMenu(...)]`, `[Header]`, `[Tooltip]`, `[Range]`). | `D2 / P2` Timeline menu + `118` AssetMenu UX losses |
| **4** | `Sfm.Tools` / `unity-project-bootstrap` | Fix AssetRipper `.ogg.meta` `quality: 0` → `0.75` (prevent double-lossy audio re-encoding), include `com.unity.2d.sprite` when Sprite assets exist, and warn/deduplicate duplicate URP pipeline assets (`GraphicsSettings` vs `Settings/`). | `D3 / P2` Audio degradation, Sprite Editor & URP asset trap |
| **5** | `Sfm.Editor` (`SfmAddressablesSetup`) | Infer `PackSeparately` (`BundleMode = 1`) from `catalog.json` when a group owns multiple distinct `.bundle` files in the original build. | `D2 / P2` Addressables bundle granularity regression |
| **6** | `Sfm.Tools` (`reconstruct check`) | Give compile harness `IgnoresAccessChecksTo` and 1–2 hop inlining awareness so `Notes > 0` stops false-positive noise (`10/10` `Notes = 1` files were actually `D0`). | False-positive review noise |

---

## Detailed Audit Reports

1. [01-csharp-gameplay-statemachine.md](01-csharp-gameplay-statemachine.md) — Gameplay, Characters, `UOP1.StateMachine`, Input, Camera, Effects, Interaction (`122` files)
2. [02-csharp-systems-ui-audio.md](02-csharp-systems-ui-audio.md) — Inventory, UI, Menu, Quests, Dialogues, Cutscenes, SaveSystem, SceneManagement, Audio, Events, Pool, EditorTools (`173` files)
3. [03-shaders-materials-rendering.md](03-shaders-materials-rendering.md) — All `16` URP Shaders, `538` Materials, URP Pipeline, RendererFeatures, PostProcessing & DXBC Lightmap/Shadow Forensics
4. [04-scenes-prefabs-data.md](04-scenes-prefabs-data.md) — `15` Scenes, `106` Prefabs, `481` ScriptableObjects, `10` Timelines, `878` Addressables & `495` Localization Strings
5. [05-assets-project-settings.md](05-assets-project-settings.md) — Art, Meshes, Textures/Sprites, Animations/Events, AnimatorControllers/Masks, Audio/Mixer, Packages, `ProjectSettings` & Folder Layout
6. [06-pipeline-loss-attribution.md](06-pipeline-loss-attribution.md) — End-to-End 5-Stage Trace (`Upstream ↔ Cpp2IL → Reconstruct → Polish → Lower → Unity`) & Actionable Toolkit Improvements

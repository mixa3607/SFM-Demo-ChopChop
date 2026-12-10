# Upstream Audit 05: Art, Meshes, Animations, Audio, Packages & ProjectSettings

Comparison of the clean-room recovered Unity project (`mixa3607--SFM-Demo-ChopChop`) against the upstream *Chop Chop* source (`UnityTechnologies--open-project-1/UOP1_Project/`).

> **Scope note:** Our recovered project includes 52 files under `Assets/Mods/ChefsWardrobe/` (`18` `.asset` meshes, `15` `.png`, `11` `.mat`, `6` `.prefab`, `2` `.wav`) created as a post-recovery mod; these are separated from base-game recovery counts throughout this report.

---

## Executive Scorecard (Drift × Pain)

| Area | Drift | Pain | Summary Verdict |
| --- | :---: | :---: | --- |
| **Unity Editor Version** | `D0` | `P0` | Exact match: `2020.3.17f1 (a4537701e4ab)`. |
| **Packages (`manifest.json` & lockfile)** | `D2` | `P2` | Runtime core mostly matched; `localization` (`1.0.0-pre.9` → `1.0.5`) forced transitive `addressables` bump (`1.19.4` → `1.19.9`); `inputsystem` (`1.0.2` → `1.1.1`) and `burst` (`1.4.11` → `1.4.9`) drifted; `com.unity.2d.sprite` missing (breaks Sprite Editor UI). |
| **ProjectSettings (Tags, Physics, Time, Audio, NavMesh, Input)** | `D0`–`D2` | `P0`–`P1` | `TagManager`, `TimeManager`, `DynamicsManager` (including collision matrix), `InputManager`, `AudioManager`, and `NavMeshAreas` are exact/semantically identical. `ProjectSettings.asset` preserves Linear color space, New Input System, and `.NET 4.x`, but zeroes build-time toggles (`gcIncremental`, `stripEngineCode`, `VertexChannelCompressionMask`). `EditorBuildSettings` omits `com.unity.input.settings` (though the asset is still preloaded). |
| **Models, Meshes & Rigging** | `D1` | `P2` | All `329` upstream `.fbx` sources recovered only as `816` baked `.asset` meshes (`~389` unique + `427` Addressables duplicates); cannot round-trip cleanly to Blender/Maya without export conversion. |
| **Textures & Sprites** | `D2` | `P1` | `0` mipmap diffs and `0` sRGB diffs across `210` matched textures; `8` textures resized/reformatted (skyboxes converted to cubemap strips, 3 downscaled, 2 NPOT→POT); `7` 9-slice Sprite borders and `48` pivots drifted by 1–5 px from tight-mesh cropping; `207/210` switched from `Normal` to `High` compression. |
| **Fonts & TextMesh Pro** | `D1` | `P1` | Core `BalooTammudu2` weights and `LiberationSans` SDF recovered (`BalooTammudu2-Regular.ttf` unused/absent); TMP resources split across `Assets/Resources/` and `Assets/TextMesh Pro/` with bundle duplicates (`_0`, `_1`). |
| **Animations & AnimationEvents** | `D1` | `P1` | **100% of active `AnimationEvent`s preserved** (`24/24` unique callback names; all `13/13` PigChef clips exact in duration, sample rate, loop flag, runtime R/P/S/F curve counts, and event timestamps). Heavy per-bundle duplication (`305` `.anim` = `56` unique + `249` dupes). |
| **AnimatorControllers & AvatarMasks** | `D3` | `P3` | All `8/8` controllers match 100% of reachable states, parameters, BlendTrees, and StateMachineBehaviours (`25` files due to `17` bundle dupes), **but `PigChefAttackMask.mask` is completely lost** (`Upper-body attack` layer `m_Mask` = `{fileID: 0}`), causing attacks to override lower-body locomotion instead of upper-body blending. |
| **AudioClips** | `D2` | `P2` | **100% of used clips recovered (`272/272`)** (only 2 unreferenced upstream `.wav`s absent). Converted from lossless `.wav` (`599.13 MB`) to Vorbis `.ogg` (`60.53 MB`), and AssetRipper wrote `quality: 0` into all `272` `.meta` files (double-lossy degradation risk on rebuild). |
| **AudioMixer (`DefaultAudioMixer.mixer`)** | `D2` | `P2` | All `5` groups, `1` snapshot, and `11` active effects match 100%. Exposed parameter names were scrambled to `OtWVUHN`, `mposwoH`, `tuRmmTJ` — **exact CRC32 preimage collisions** for `MasterVolume`, `MusicVolume`, `SFXVolume` so runtime `SetFloat()` still works, but Editor inspection/editing is obfuscated. |
| **Directory Organization** | `D1` | `P1` | Clean-room guesses achieved **60.5% exact** (`156/258`) and **82.6% semantic** (`213/258`) top-level domain alignment on scripts, while pivoting `Assets/Art/` from upstream's asset-centric `<Category>/<AssetName>/` to a kind-centric `<Domain>/<Kind>/` layout. |

---

## 1. Unity Version & Packages (`Packages/manifest.json`)

- **Unity Version (`ProjectSettings/ProjectVersion.txt`)**: Exact match (`D0` / `P0`) — `2020.3.17f1 (a4537701e4ab)` in both projects.
- **Dependency Totals**: Upstream declares `52` manifest dependencies (`61` locked); Ours declares `43` manifest dependencies (`53` locked). All `31` built-in `com.unity.modules.*` packages match identically at `1.0.0`.

| Package | Upstream (Manifest / Lock) | Ours (Manifest / Lock) | Role | Drift × Pain | Notes |
| --- | --- | --- | --- | :---: | --- |
| `com.unity.addressables` | `1.19.4` / `1.19.4` | `1.19.4` / **`1.19.9`** | Runtime | `D2` / `P1` | Transitive bump forced by `localization 1.0.5` (also pulls `scriptablebuildpipeline 1.19.3` & `newtonsoft-json 2.0.0`). |
| `com.unity.localization` | `1.0.0-pre.9` / `1.0.0-pre.9` | **`1.0.5`** / **`1.0.5`** | Runtime | `D2` / `P2` | Release vs pre-release API/asset schema jump; drives transitive Addressables upgrade. |
| `com.unity.inputsystem` | `1.0.2` / `1.0.2` | **`1.1.1`** / **`1.1.1`** | Runtime | `D2` / `P1` | Minor version newer; compatible with `GameInput` bindings. |
| `com.unity.burst` | `1.4.11` / `1.4.11` | **`1.4.9`** / **`1.4.9`** | Runtime | `D2` / `P0` | Two patch versions older; no runtime impact. |
| `com.unity.2d.sprite` | `1.0.0` / `1.0.0` | **Missing** | Editor / UI | `D3` / `P2` | Required to open the **Sprite Editor** in Unity to inspect/fix 9-slice borders and pivots. |
| `com.unity.mathematics` | *(transitive)* / `1.2.1` | `1.2.1` / `1.2.1` | Runtime | `D0` / `P0` | Explicit in ours vs transitive in upstream; identical resolved version. |
| `com.unity.settings-manager` | `1.0.3` / `1.0.3` | *(transitive)* / `1.0.3` | Editor | `D0` / `P0` | Identical resolved version. |
| `com.unity.scriptablebuildpipeline` | `1.19.2` / `1.19.2` | *(transitive)* / `1.19.3` | Build | `D2` / `P0` | Transitive patch bump from `addressables 1.19.9`. |
| `com.unity.probuilder` | `4.5.2` | **Missing** | Authoring | `D1` / `P1` | Whiteboxing/level authoring only (`Assets/ProBuilder Data/` absent; meshes baked into scenes). |
| `com.unity.recorder` | `2.5.5` | **Missing** | Authoring | `D1` / `P0` | Video/screenshot capture tool only. |
| `com.unity.ui.builder` | `1.0.0-preview.17` | **Missing** | Authoring | `D1` / `P0` | Editor UXML/USS authoring tool (`4` `.uxml`, `3` `.uss` editor tools stripped from build). |
| `com.unity.learn.iet-framework` | `2.0.0` | **Missing** | Authoring | `D1` / `P0` | In-Editor Tutorials framework (`Assets/Tutorials/`). |
| `com.unity.ide.{rider,visualstudio,vscode}` | `2.0.7` / `2.0.11` / `1.2.4` | **Missing** | Editor IDE | `D1` / `P1` | IDE project-file integrations omitted; trivial to reinstall. |
| `com.unity.animation.rigging`, `cinemachine`, `polybrush`, `render-pipelines.universal`, `textmeshpro`, `timeline`, `ugui` | `1.0.3`, `2.7.8`, `1.0.2`, `10.6.0`, `3.0.6`, `1.4.8`, `1.0.0` | **Exact match** | Runtime / Art | `D0` / `P0` | All 7 core runtime/art packages matched verbatim. |

---

## 2. ProjectSettings (`ProjectSettings/*.asset`)

Upstream has `25` files in `ProjectSettings/`; Ours has `22` (`19` common; upstream-only: `BurstAotSettings_*.json`, `PackageManagerSettings.asset`, `SceneTemplateSettings.json`, `TimelineSettings.asset`, `XRSettings.asset`; ours-only AssetRipper artifacts: `DelayedCallManager.asset`, `RuntimeInitializeOnLoadManager.asset`, `StreamingManager.asset`).

| Settings File | Upstream vs Ours Comparison | Drift × Pain |
| --- | --- | :---: |
| `TagManager.asset` | **100% byte-for-byte identical.** All `7` custom tags (`Pickable`, `CookingPot`, `NPC`, `SpawnLocation`, `Critter`, `ChickInLantern`, `AudioManager`), `7` custom layers (`7: Ground`, `8: PostProcessing`, `9: Characters`, `10: HideWaterMask`, `11: OccludingObjects`, `12: OccludedTransparents`, `13: TreeLeaves`), and `1` sorting layer (`Default`). | `D0` / `P0` |
| `TimeManager.asset` | **100% byte-for-byte identical.** `Fixed Timestep: 0.02`, `Maximum Allowed Timestep: 0.1`, `m_TimeScale: 1`, `Maximum Particle Timestep: 0.03`. | `D0` / `P0` |
| `DynamicsManager.asset` | **Semantically identical.** Exact gravity `(0, -9.81, 0)`, solver iterations (`6` / `1`), contact offset (`0.01`), bounce/sleep thresholds, and **bit-for-bit identical 32×32 `m_LayerCollisionMatrix`**. Only diff is explicit default `m_DefaultMaxDepenetrationVelocity: 10`. | `D0` / `P0` |
| `InputManager.asset` | **All `12` legacy axes semantically identical** (YAML field-order diff only). | `D0` / `P0` |
| `AudioManager.asset` | **Semantically identical.** Volume `1`, Rolloff `1`, Doppler `1`, SpeakerMode `2`, DSPBuffer `1024`, Virtual/Real voices `512`/`32` (adds default `m_EnableOutputSuspension: 0`). | `D0` / `P0` |
| `NavMeshAreas.asset` | **Semantically identical.** Same 3 default areas (`Walkable=1`, `Not Walkable=1`, `Jump=2`) and agent geometry (adds 2 zero-valued default fields). | `D0` / `P0` |
| `EditorBuildSettings.asset` | Build scene list matches (`Assets/Scenes/Initialization.unity` only). `m_configObjects` registers `com.unity.addressableassets` and `com.unity.localization.settings`, **but omits `com.unity.input.settings`**. (Low runtime impact because an identical copy of `InputSystem.inputsettings.asset` exists in `ProjectSettings.asset`'s `preloadedAssets` — though duplicated at `Assets/Timelines/Tracks/InputSystem.inputsettings.asset` alongside `Assets/Settings/Input/InputSystem.inputsettings.asset`.) | `D2` / `P1` |
| `ProjectSettings.asset` | Core player settings match: `companyName: Unity Technologies`, `productName: Chop Chop`, `bundleVersion: 1.0`, `1024×768`, `m_ActiveColorSpace: 1` (Linear), `activeInputHandler: 1` (New Input System only), `scriptingDefineSymbols` empty, Standalone API compatibility `.NET 4.x` (`3` via `apiCompatibilityLevelPerPlatform` in UP vs `apiCompatibilityLevel: 3` in OURS), `preloadedAssets` holds both Localization and InputSystem settings. **Drifts:** `allowUnsafeCode` (`0` → `1`), `scriptingBackend` (`Standalone: 1` IL2CPP → `{}` default Mono), and build/editor flags zeroed by AssetRipper (`gcIncremental: 1→0`, `stripEngineCode: 1→0`, `StripUnusedMeshComponents: 1→0`, `VertexChannelCompressionMask: 4054→0`, `useDeterministicCompilation: 1→0`, `enableRoslynAnalyzers: 1→0`). | `D2` / `P1` |
| `QualitySettings.asset` | The single `High` tier (`m_QualitySettings[0]`) is **100% identical** (including URP asset reference, 2 cascades, 40m shadow distance, 2× MSAA, 4 skin weights). However, `m_PerPlatformDefaultQuality` retains unpruned default indices (`Standalone: 5`, `Android: 2`, `WebGL: 3` vs `0` everywhere in upstream); Unity clamps out-of-range indices to `0`. | `D2` / `P0` |
| `GraphicsSettings.asset` | Same URP `m_CustomRenderPipeline` and `m_SpritesDefaultMaterial`, but AssetRipper appended `26` built-in shaders to `m_AlwaysIncludedShaders` and populated `3` explicit `m_TierSettings` entries (`[]` in upstream). | `D2` / `P1` |
| `PresetManager.asset` | Upstream sets `Assets/Settings/Presets/FBXImporter.preset` as default `ModelImporter` preset (`m_NativeTypeID: 1041`); ours is `{}`. | `D1` / `P1` |

---

## 3. Art Assets (Meshes, Textures/Sprites, Fonts, Animations, Controllers)

### 3.1 Inventory Overview by Asset Class

| Asset Class | Upstream (`UOP1_Project/Assets`) | Ours (Base Game, excl. `Mods/`) | Estimated Unique in Ours | Drift × Pain |
| --- | ---: | ---: | ---: | :---: |
| **3D Source Models (`.fbx`)** | `329` (`307` Generic rig, `22` None, `0` Humanoid) | `0` | `0` | `D1` / `P2` |
| **Baked Mesh `.asset`** | `1` | `816` (+ `18` mod = `834`) | `~389` (`427` dupes) | `D1` / `P2` |
| **Non-EXR Textures** (`.png`/`.jpg`/`.psd`/`.tif`) | `351` (`339` `.png`, `6` `.jpg`, `4` `.psd`, `2` `.tif`) | `768` `.png` (+ `15` mod = `783`) | `~239` (`529` dupes) | `D2` / `P1` |
| **Lightmaps / Probes / RT** (`.exr`/`.rendertexture`/`.texture2d`) | `222` (`220` `.exr`, `2` `.rendertexture`) | `145` `.texture2d` (`Scenes/`) | `145` | `D1` / `P1` |
| **Standalone Sprite `.asset`** | `0` (sub-assets of `.png`) | `175` (`Art/UI/Sprites/`) | `~94` (`81` dupes) | `D1` / `P1` |
| **Fonts (`.ttf`)** | `6` (`5` BalooTammudu2 + `LiberationSans`) | `8` (`4` Baloo + `3` LiberationSans + `1` DOS VGA) | `6` | `D1` / `P1` |
| **TMP Font Assets** | `3` (`BalooTammudu2-Bold new test`, `LiberationSans SDF`, `Fallback`) | `9` (split in `Resources/` & `TextMesh Pro/`) | `3` | `D1` / `P1` |
| **AnimationClips** | `22` standalone `.anim` + `59` FBX `clipAnimations` (`44` FBXs) | `305` standalone `.anim` | `56` (`249` dupes) | `D1` / `P1` |
| **AnimatorControllers** | `8` | `25` | **`8`** (`17` dupes) | `D3` / `P3` |
| **AnimatorOverrideControllers** | `2` (`RockCritter`, `Townsfolk_F`) | `10` | **`2`** (`8` dupes) | `D1` / `P1` |
| **AvatarMasks (`.mask`)** | `1` (`PigChefAttackMask.mask`) | **`0`** | **`0` (LOST)** | `D3` / `P3` |
| **Avatars (`.asset`)** | `0` standalone (embedded in FBXs) | `3` (`SlimeCritter_RigAvatar` + `_0`, `_1`) | `1` | `D1` / `P1` |

> **Why are upstream's `WIP/`, `Addons/`, `ProBuilder Data/`, and `Tutorials/` absent?** Upstream contains `28` `WIP/` files (debug materials, `PSD_*` source masks, flag placeholders), `46` `Addons/` files (DOTween editor/DLLs + TextMeshPro essentials), `2` `ProBuilder Data/` palettes, and `9` `Tutorials/` files. Unreferenced authoring assets were stripped by Unity during the IL2CPP build; used DOTween runtime (`5` `.cs` + `1` `.dll`) and TMP resources (`Resources/` + `TextMesh Pro/`) were recovered into standard folders.

### 3.2 Models & Meshes

- Upstream stores all 3D geometry in `329` `.fbx` files (`Art/Props`: 129, `Art/Characters`: 65, `Art/Nature`: 53, `Scenes/Whiteboxing`: 50, `Art/Accessories`: 25, `Art/Items`: 6, `Art/Effects`: 1) plus `1` `.asset` Mesh. None use Humanoid retargeting (`307` Generic, `22` None).
- Ours contains `0` `.fbx` files and `816` base-game `.asset` meshes (`Environment`: 642, `Characters`: 83, `Props`: 63, `UI`: 19, `VFX`: 7, `Shared`: 2), with `427` AssetRipper duplicates (`_0`, `_1`, ...) created because Addressables packs shared meshes into multiple scene bundles.
- **Modding impact (`D1` / `P2`):** Geometry, UVs, vertex colors, and skin weights render identically, but artists cannot edit meshes or rigs natively in Blender without exporting `.asset` → `.fbx`/`.glb` first.

### 3.3 Textures & Sprites

Comparing the `210` non-EXR textures matched by stem with valid `TextureImporter` metadata in both projects:

- **MipMaps (`enableMipMap`)**: **0 / 210 diffs** (`D0` / `P0`).
- **Color Space (`sRGBTexture`)**: **0 / 210 diffs** (`D0` / `P0`).
- **Sprite Type (`textureType: 8`)**: **89 / 89** upstream Sprites remained Sprites in ours.
- **Compression (`textureCompression`)**: **207 / 210 diffs** — upstream uses `1` (`Normal`) on `207` textures (`2` `High` on `3`), whereas AssetRipper exported all `210` with `2` (`High`).
- **`spriteMode` metadata**: Upstream has `0` (None) on `120` non-Sprite textures, `1` (Single) on `88`, `2` (Multiple) on `1`, `3` (Polygon) on `1`; ours sets `spriteMode: 1` on all `210` (benign on non-Sprite textures, subtle on the 1 multi-sprite sheet).
- **Resolution / Format Diffs (`8 / 210` PNGs)**:
  - **Skyboxes (`3`)**: `ClearSky_Painted`, `NightSky_Painted`, `SunsetSky_Painted` converted from `3840×2160` equirectangular panoramas to `2048×12288` 6-face vertical cubemap strips.
  - **Build-time downscaling (`3`)**: `Fence2_DefaultMaterial_BaseColor` (`4096²` → `1024²`), `Fence2_DefaultMaterial_Roughness` (`4096²` → `512²`), `SimpleBridge` (`4096²` → `2048²`).
  - **NPOT→POT resampling (`2`)**: `BambooWood` (`262×1024` → `256×1024`), `Black` (`1920×1080` → `2048×1024`).
- **Sprite Pivots & 9-Slice Borders (`D2` / `P1`)**:
  - `48 / 89` matched Sprites have sub-pixel to 5% pivot drift (e.g., `(0.5, 0.5)` → `(0.5009, 0.4790)`), and **all `7` 9-sliced UI Sprites** show 1–5 px border drift due to Unity's build-time tight-mesh transparent-border cropping:

| Sprite | Upstream `spriteBorder` `{L, B, R, T}` | Ours `spriteBorder` `{L, B, R, T}` | Max Delta |
| --- | --- | --- | ---: |
| `Dialogue` | `{49, 30, 50, 23}` | `{46.97, 27.92, 48.97, 17.97}` | `5.03 px` |
| `Disabled` | `{164, 34, 164, 36}` | `{162.99, 33.92, 164, 33.92}` | `2.08 px` |
| `Highlighted` | `{165, 36, 163, 34}` | `{163.99, 35.92, 163, 31.92}` | `2.08 px` |
| `Normal` | `{163, 34, 164, 35}` | `{161.99, 33.92, 164, 32.92}` | `2.08 px` |
| `Pressed` | `{164, 35, 164, 35}` | `{162.99, 34.92, 164, 32.92}` | `2.08 px` |
| `Selected` | `{165, 36, 163, 34}` | `{163.99, 35.92, 163, 31.92}` | `2.08 px` |
| `Rectangle 1` | `{24, 23, 25, 26}` | `{24, 23, 24.97, 25.97}` | `0.03 px` |

- **Missing Upstream Non-EXR Textures (`134` stems)**: Predominantly unused placeholders/authoring files stripped at build time — `Art/UI` (`49`, mostly `PlaceHolders/` & unused UI mockups), `Art/Props` (`22`), `Scenes/Whiteboxing` (`17`), `Art/Nature` (`9`), `WIP/` (`10`), `Scripts/Quests` (`6` editor icons), `Tutorials/` (`6`), `Addons/DOTween` (`4`).

### 3.4 Fonts & TextMesh Pro

- Upstream uses `BalooTammudu2` (`Bold`, `ExtraBold`, `Medium`, `Regular`, `SemiBold`) + `LiberationSans.ttf` under `Art/Font/Baloo_Tammudu_2/` and `Addons/TextMeshPro/`.
- Ours recovered `4` `BalooTammudu2` weights (`Regular` unused/absent), `LiberationSans.ttf` (with `_0`, `_1` dupes), plus Unity's built-in `Perfect DOS VGA 437.ttf` under `Art/UI/Fonts/`. All `3` TMP font assets (`BalooTammudu2-Bold new test`, `LiberationSans SDF`, `LiberationSans SDF - Fallback`) and TMP shaders were recovered, though duplicated across `Assets/Resources/fonts & materials/` and `Assets/TextMesh Pro/Fonts/` (`D1` / `P1`).

### 3.5 Animations & `AnimationEvent` Preservation (Including PigChef Deep Dive)

- **Global `AnimationEvent` Audit**: Across upstream's `22` standalone `.anim` files (`18` with events, `48` events) and `44` FBX `.meta` files defining `59` `clipAnimations` (`34` with events, `43` events), there are **`24` distinct event callback functions** (`PlayFootstep`, `EnableWeapon`, `DisableWeapon`, `ConsumeAttackInput`, `PlayCaneSwing`, `PlaySlashEffect`, `PlayReverseSlashEffect`, `PlayJumpLiftoff`, `PlayJumpLand`, `PlayObjectPickup`, `Collect`, `PlayDie`, `PlayGetHit`, `SetAttackTarget`, `AttackPropelTrigger`, `PlayAttackSound`, `PlayDeathSound`, `PlayIdleSound`, `PlayGettingHitSound`, `PlayMoveSound`, `PlayTalk`, `PlaySingShort`, `PlaySingLong`, `OnAnimationEnded`).
- **Result**: **24 / 24 (`100%`) of unique `AnimationEvent` function names exist in our recovered `.anim` clips** (`0` missing, `0` spurious), spread across `147` `.anim` files (`40` unique `(clip, events)` signatures; `247` total events including per-bundle duplicates). AssetRipper preserved combat hitbox frames (`EnableWeapon`/`DisableWeapon`), input consumption, VFX triggers, pickup hooks, and footstep audio timing with exact floating-point fidelity.

#### PigChef Animation-by-Animation Verification (`13 / 13` Active Clips)

Every single PigChef animation clip used by `PigChef.controller` matches upstream **exactly** in sample rate, duration, looping, runtime curve counts `(Rotation, Position, Scale, Float)`, and `AnimationEvent` timestamps (upstream YAML shows higher raw `- curve:` totals only because of stripped `m_EditorCurves` duplicates):

| Clip Name | Sample Rate | Duration (`m_StopTime`) | Loop | Runtime Curves `(R/P/S/F)` UP = OURS | Preserved `AnimationEvent`s (Exact Timestamps) | Drift × Pain |
| --- | ---: | ---: | :---: | :---: | --- | :---: |
| `Idle_withStaff` | `30` | `20.800000 s` | `1` | `72 / 88 / 71 / 4` | `19.7667s: PlayFootstep` | `D0` / `P0` |
| `Idle2_withStaff` | `30` | `26.533333 s` | `1` | `61 / 79 / 61 / 4` | *(none)* | `D0` / `P0` |
| `Walk_withStaff` | `30` | `1.000000 s` | `1` | `61 / 79 / 61 / 4` | `0.0488s, 0.5640s: PlayFootstep` | `D0` / `P0` |
| `Run_withStaff` | `30` | `0.633333 s` | `1` | `60 / 76 / 59 / 3` | `0.0974s, 0.3790s: PlayFootstep` | `D0` / `P0` |
| `Jump` | `30` | `0.233333 s` | `0` | `87 / 87 / 87 / 10` | `0.0000s: PlayJumpLiftoff` | `D0` / `P0` |
| `InAir` | `30` | `0.166667 s` | `1` | `87 / 87 / 87 / 10` | *(none)* | `D0` / `P0` |
| `Land` | `30` | `0.633333 s` | `0` | `87 / 87 / 87 / 10` | `0.0000s: PlayJumpLand`, `0.0667s: PlayFootstep` | `D0` / `P0` |
| `CaneHit` | `60` | `2.366667 s` | `0` | `87 / 87 / 87 / 6` | `0.6833s: ConsumeAttackInput`, `0.7167s: PlayCaneSwing`, `0.7333s: PlaySlashEffect`, `0.7667s: EnableWeapon`, `0.9667s: DisableWeapon` | `D0` / `P0` |
| `CaneHit2` | `60` | `2.133333 s` | `0` | `77 / 77 / 77 / 6` | `0.7500s: PlayCaneSwing`, `0.7833s: ConsumeAttackInput`, `0.8667s: PlayReverseSlashEffect`, `0.9167s: EnableWeapon`, `1.0333s: DisableWeapon` | `D0` / `P0` |
| `Collect_withStaff` | `30` | `2.133333 s` | `0` | `88 / 90 / 87 / 12` | `0.1667s: PlayObjectPickup`, `0.6667s: Collect` | `D0` / `P0` |
| `Faint_withStaff` | `30` | `1.966667 s` | `0` | `82 / 86 / 82 / 7` | `0.1000s: PlayDie` | `D0` / `P0` |
| `Surprised_withStaff` | `30` | `2.633333 s` | `0` | `79 / 81 / 79 / 7` | `0.3333s: PlayGetHit` | `D0` / `P0` |
| `GrabLantern` | `60` | `1.766667 s` | `1` | `1 / 6 / 0 / 3` | *(none)* | `D0` / `P0` |

### 3.6 `AnimatorController`s & `PigChefAttackMask` Loss (`D3` / `P3`)

| Controller | Copies in Ours | Layers | Params | Reachable States (UP / OURS) | BlendTrees / SMBs | Critical Diff |
| --- | :---: | :---: | :---: | :---: | :---: | --- |
| `PigChef` | `1` | `2` | `10` | `14` / `14` (`36` active + `2` entry transitions exact) | `1` / `1` | **LOST `PigChefAttackMask.mask` on Layer 1 (`Upper-body attack`)** |
| `BardHare` | `5` (`+4` dupes) | `1` | `6` | `7` / `7` (`3` unreferenced orphan states in UP stripped) | `0` / `1` | Bundle duplication only |
| `LegendaryChef` | `3` (`+2` dupes) | `1` | `3` | `5` / `5` | `0` / `2` | Bundle duplication only |
| `PhoenixChick` | `1` | `1` | `1` | `3` / `3` | `0` / `0` | Exact |
| `PlantCritter` | `3` (`+2` dupes) | `1` | `5` | `7` / `7` | `0` / `0` | Bundle duplication only |
| `SlimeCritter` | `4` (`+3` dupes) | `1` | `7` | `7` / `7` | `0` / `0` | Bundle duplication only |
| `Townsfolk_M` | `6` (`+5` dupes) | `1` | `4` | `6` / `6` | `0` / `2` | Bundle duplication only |
| `InventoryItem` | `2` (`+1` dupe) | `1` | `0` | `1` / `1` | `0` / `0` | Duplicate placed in `Environment/Animators/` |

- **Critical Regression — Missing `PigChefAttackMask.mask` (`D3` / `P3`):** In upstream `PigChef.controller`, Layer 1 (`Upper-body attack`, `m_DefaultWeight: 1`, `m_BlendingMode: 0` [Override]) binds `PigChefAttackMask.mask`, which sets `m_Weight: 0` on `Root`, `Hips`, `Spine`, `Left/RightApron`, and all `Left/RightUpLeg..Toe` bones, and `m_Weight: 1` from `Root/Hips/Spine/Spine1` upward. In our recovered project, `PigChefAttackMask.mask` was not exported and `m_Mask` is `{fileID: 0}` — meaning `Upper-body attack` overrides the entire skeleton instead of isolating the upper body during locomotion attacks.

---

## 4. Audio (`Assets/Audio/` & `DefaultAudioMixer.mixer`)

### 4.1 AudioClips

| Metric | Upstream | Ours (Base Game) | Ours (`Mods/ChefsWardrobe/`) | Drift × Pain |
| --- | ---: | ---: | ---: | :---: |
| Clip Count | `274` | `273` (`272` unique + `1` dupe) | `2` | `D0` / `P0` |
| Format | `.wav` (100% lossless PCM) | `.ogg` (100% Vorbis) | `.wav` | `D2` / `P2` |
| Total Size on Disk | `599.13 MB` | `60.53 MB` (`10×` smaller) | `< 1 MB` | `D2` / `P2` |
| `compressionFormat` (`.meta`) | `1` (Vorbis) on `272/272` | `1` (Vorbis) on `272/272` | — | `D0` / `P0` |
| `loadType` (`.meta`) | `262` DecompressOnLoad, `10` Streaming | `262` DecompressOnLoad, `10` Streaming | — | `D0` / `P0` |
| Vorbis `quality` (`.meta`) | `261` @ `0.75`, `9` @ `1.0`, `2` @ `0.5` | **`272` @ `0.0` (minimum!)** | — | `D3` / `P2` |

- **100% Used Clip Coverage:** The only `2` upstream clips absent in ours (`Music_FinalTheme_02.wav` and `Music_FinalTheme_03.wav`) have **0 references** across all upstream scenes, prefabs, ScriptableObjects, and timelines (unreferenced studio variations stripped at build time). Our `273`rd `.ogg` is an identical `7,529,287`-byte duplicate of `Music_MainTheme.ogg` (`Audio/Embedded/` vs `Audio/Music/`).
- **Double-Lossy Quality Hazard (`D3` / `P2`):** AssetRipper extracted the Vorbis streams from FMOD FSB5 banks as `.ogg`, then wrote `quality: 0` (Unity's lowest Vorbis bitrate) into all `272` `.ogg.meta` files. Rebuilding the Unity project without raising `.meta` quality re-encodes already-lossy `.ogg` files at minimum Vorbis quality.

### 4.2 AudioMixer (`Assets/Settings/Audio/DefaultAudioMixer.mixer`)

| Feature | Upstream | Ours | Drift × Pain |
| --- | --- | --- | :---: |
| **Groups (`5`)** | `Master` → `{Music, SFX → {3D_SFX, UI_SFX}}` | **Identical hierarchy** | `D0` / `P0` |
| **Snapshots (`1`)** | `Snapshot` | `Snapshot` | `D0` / `P0` |
| **Active Effects (`11`)** | `Attenuation` (5), `Send` (4), `Receive` (2) (`Highpass Simple` in upstream YAML has `0` refs — unattached orphan) | **Identical `11` active effects** per group | `D0` / `P0` |
| **Exposed Parameters (`3`)** | `MasterVolume`, `MusicVolume`, `SFXVolume` | `OtWVUHN`, `mposwoH`, `tuRmmTJ` | `D2` / `P2` |

- **Forensic CRC32 Preimage Finding:** AssetRipper did **not** break runtime volume sliders — it generated exact IEEE CRC32 preimage collisions so Unity's hashed `AudioMixer.SetFloat(string)` lookup succeeds at runtime:
  - `crc32("MasterVolume") == crc32("OtWVUHN") == 0x187a935d`
  - `crc32("MusicVolume")  == crc32("mposwoH") == 0xd51bd06b`
  - `crc32("SFXVolume")    == crc32("tuRmmTJ") == 0x5dea6cec`
- `AudioManager.cs` still calls `SetGroupVolume("MasterVolume" | "MusicVolume" | "SFXVolume", ...)`, which resolves at runtime, **but** in the Unity Editor Audio Mixer window the parameters appear as obfuscated tokens (`D2` / `P2`) and should be renamed back to their true names to prevent accidental breakage.

---

## 5. Directory Organization Comparison (Clean-Room Guesswork vs Real Upstream)

### 5.1 Top-Level `Assets/` Layout

| Upstream `Assets/` | Ours `Assets/` | Alignment Verdict |
| --- | --- | --- |
| `AddressableAssetsData/`, `Art/`, `Audio/`, `LocalizationFiles/`, `Prefabs/`, `Scenes/`, `ScriptableObjects/`, `Scripts/`, `Settings/` | **All 9 exact directory names matched!** | **Strong match** — 9/9 core runtime root folders match upstream verbatim. |
| `Cutscenes/` (`15`), `Shaders/` (`47`) | `Timelines/` (`202`), `Shader/` (`17`) | Singular/synonym drift (`Shader` vs `Shaders`; `Timelines` vs `Cutscenes`). |
| `Addons/` (DOTween + TMP), `WIP/`, `ProBuilder Data/`, `Tutorials/`, `TextData/` | `Plugins/`, `Resources/`, `TextMesh Pro/`, `Editor/`, `Mods/` | Authoring-only folders stripped; TMP/Plugins normalized to Unity conventions. |

### 5.2 `Assets/Scripts/` Domain Accuracy

Across `258` matched runtime `.cs` files (excluding upstream's `35` `/Editor/` scripts stripped from the IL2CPP build):

- **Exact top-level domain match**: **`156 / 258` (`60.5%`)** landed in the exact same domain folder name (`Audio`, `Camera`, `Characters`, `Cutscenes`, `Dialogues`, `Events`, `Gameplay`, `Input`, `Interaction`, `Inventory`, `Quests`, `SaveSystem`, `SceneManagement`, `StateMachine`, `UI`, plus `Factory`/`Pool` under `UOP1/`).
- **Semantic domain match**: **`213 / 258` (`82.6%`)** once accounting for the single structural split where upstream placed `57` character state actions/conditions under `Scripts/Characters/StateMachine/` while we grouped them under `Scripts/Assembly-CSharp/StateMachine/`.
- Remaining `45` mismatches (`17.4%`) are small consolidations: `Menu` (`4`) and `Systems/Settings` (`5`) folded into `UI`/`SaveSystem`; `Effects` (`4`), `EditorTools/MonoBehaviours` (`4`), and `Pool/Example` (`4`) folded into `Gameplay`; `RuntimeAnchors` (`2`) and `BaseClasses` (`1`) folded into `Events`.

### 5.3 `Assets/Art/` Structural Divergence (`D1` / `P1`)

Upstream organizes `Assets/Art/` **by entity/asset** (`Art/<Category>/<EntityName>/` keeping each asset's `.fbx`, `.mat`, `.png`, and `Animation/` together — e.g., `Art/Characters/PigChef/`, `Art/Props/Food/`, `Art/Nature/Tree/`, `Art/Accessories/CavalierHat/`). Our post-bootstrap reorganization organizes `Assets/Art/` **by domain then asset kind** (`Art/<Domain>/<Kind>/` — e.g., `Art/Characters/{Animations,Animators,Avatars,Materials,Meshes,Textures}`, `Art/Environment/{Meshes,Materials,Textures,...}`).

On `197` matched `Art/` textures, our clean-room domain classifier mapped:
- `UI → UI`: `50/88` (`56.8%`; `31` misclassified into `Environment`, `7` into `Characters`)
- `Nature + Skybox + Textures → Environment`: `36/36` (`100%`)
- `Characters → Characters`: `23/24` (`95.8%`)
- `Effects → VFX`: `2/2` (`100%`)
- `Props → Props`: `10/33` (`30.3%`; `18` placed in `Environment`, `3` `Shared`, `1` `VFX`, `1` `UI`)
- `Accessories` (`16`) & `Items` (`9`) had no dedicated folders and were distributed across `Environment` (`13`), `Characters` (`5`), `Props` (`4`), `Shared` (`2`), `UI` (`1`).

**Honest Grade:** Clean-room script organization was remarkably close to upstream (**82.6% semantic domain match**), and root-level `Assets/` naming hit **9/9** core folders verbatim. By contrast, `Assets/Art/` diverged cleanly in organizing axis (type-first vs entity-first) and over-bucketed UI/Props/Accessories into `Environment/` due to shared scene-bundle provenance.

---

## 6. Top Actionable Fixes Identified by This Audit

1. **Reconstruct `PigChefAttackMask.mask` (`P3`)**: Recreate the AvatarMask (`Spine1` and upper body = `1`, `Hips`/`Legs`/`Apron`/`Spine` = `0`) and assign it to Layer 1 (`Upper-body attack`) of `Assets/Art/Characters/Animators/PigChef.controller`.
2. **Fix AudioClip `.meta` Vorbis Quality (`P2`)**: Batch-update the `272` base-game `.ogg.meta` files from `quality: 0` back to `0.75` (`1.0` for music/key cues) before any production Unity build.
3. **Restore `DefaultAudioMixer.mixer` Exposed Parameter Names (`P2`)**: Rename `OtWVUHN` → `MasterVolume`, `mposwoH` → `MusicVolume`, `tuRmmTJ` → `SFXVolume` (preserves identical CRC32 hashes while restoring Editor usability).
4. **Add `com.unity.2d.sprite: "1.0.0"` to `Packages/manifest.json` (`P2`)**: Restores the Unity Sprite Editor for adjusting the `7` drifted 9-slice UI borders and `48` pivots.
5. **Register `com.unity.input.settings` in `EditorBuildSettings.asset` & Deduplicate `InputSystem.inputsettings.asset` (`P1`)**: Point both `EditorBuildSettings.asset` and `ProjectSettings.asset` `preloadedAssets` to the single canonical `Assets/Settings/Input/InputSystem.inputsettings.asset`.

# Upstream Diff Audit 03: Shaders, Materials & URP Rendering Pipeline

- **Audit Scope**: Custom shaders (`Assets/Shader/` vs `Assets/Shaders/`), URP pipeline & renderer configuration (`Assets/Settings/Graphics/`, `Assets/Timelines/Tracks/`, `ProjectSettings/GraphicsSettings.asset`, `ProjectSettings/QualitySettings.asset`, `ProjectSettings/ProjectSettings.asset`), scene lighting & lightmaps (`Beach.unity`, `Beach_Night.unity`, `Locations.lighting`), all materials (`538` `.mat` files vs `247` upstream), and Post-Processing Volumes (`PostProcessing.asset`, `PostUnderwater.asset`).
- **Baselines**:
  - **Upstream (ground truth)**: `/mnt/d/PROJECTS/GITHUB/UnityTechnologies--open-project-1/UOP1_Project/` (`URP 10.6.0`)
  - **Recovered (ours)**: `/mnt/d/PROJECTS/GITHUB/mixa3607--SFM-Demo-ChopChop/` (`URP 10.6.0`)
- **Rubric**: Drift `D0` (exact/equivalent) → `D4` (missing/broken); Pain `P0` (zero) → `P4` (blocker).

---

## Executive Summary & Scorecard

| Subsystem | Drift | Pain | Verdict |
|---|---:|---:|---|
| **Baked Lightmap Decoding (`UNITY_LIGHTMAP_FULL_HDR` vs RGBM)** | **D3** | **P3** | **ROOT CAUSE OF THE BEACH SHADOW DIFFERENCE.** `ProjectSettings.asset` has `m_BuildTargetGroupLightmapEncodingQuality: []` instead of `Standalone: 1` (Normal/RGBM). All `550/550` compiled `LIGHTMAP_ON` variants omit RGBM decoding (`34.4932404 * a^2.2`), discarding the alpha (`M`) channel of all `145` RGBM-encoded `.texture2D` lightmaps across all `11` lightmapped scenes. Baked shadow contrast on `Beach` collapses from **12.89× → 1.00×**. |
| **URP Asset & `ToonRendererData` + 6 `RenderObjects` Features** | **D1** | **P2** | All URP shadow/MSAA/cascade/stencil/layer parameters are **100% identical** (`D0` visually), **but** `GraphicsSettings` & `QualitySettings` bind a duplicate copy under `Assets/Timelines/Tracks/URPAsset.asset` instead of `Assets/Settings/Graphics/URPAsset.asset` — editing the `Settings/Graphics/` asset has zero runtime effect. |
| **Scene Lighting (`Beach.unity` Sun, RenderSettings, Lightmap IDs)** | **D0** | **P0** | Sun rotation, intensity, shadow bias/normalBias, fog, ambient colors, and all `1,058/1,058` `LightingData` renderer bindings match upstream identically. |
| **Light Baking Settings (`Locations.lighting`)** | **D2** | **P2** | Reverted to Unity defaults (`MixedBakeMode: 2` Shadowmask vs `1` Subtractive, `LightmapsBakeMode: 1` Directional vs `0`, `AO: 0` vs `1`, `LightmapMaxSize: 4096` vs `1024`). Zero runtime impact on pre-baked lightmaps, but re-baking a scene in Editor would diverge. |
| **16 Custom Shaders (`Assets/Shader/*.shader` + `UOP1_ToonCore.hlsl`)** | **D1** | **P1** | **Extraordinary math & contract fidelity (`D0` runtime)**: 100% of active properties, defaults, tags, blend/cull/zwrite states, keywords, toon gradients (to 9 decimal places), fog order, and `ShadowCaster` vertex displacement match upstream `.shadergraph` + `CustomLighting.hlsl`. Only `D1/P1` is hand-written HLSL vs visual ShaderGraph node graphs. |
| **Materials (`538` ours vs `247` upstream)** | **D1** | **P1** | `514/514` matched game materials have **0** shader binding diffs, **0** keyword diffs, **0** render queue diffs, **0** color diffs, and **0** float diffs (`12` texture-ref diffs are all benign/equivalent). `D1/P1` comes from `368` per-bundle AssetRipper material duplicates (`170` unique base names) and `2` unreferenced ProBuilder debug materials (`Collider.mat`, `Trigger.mat`) bound to `Hidden/InternalErrorShader`. |
| **Post-Processing Volumes (`PostProcessing`, `PostUnderwater`)** | **D1** | **P0** | All `3/3` (`PostProcessing`) and `4/4` (`PostUnderwater`) active `VolumeComponent` overrides are **byte-equivalent** in values. `D1` only because sub-assets were split into standalone `.asset` files across `Assets/Settings/PostProcessing/` and `Assets/Timelines/Tracks/`. |

---

## 1. Solving the Shadow Mystery (*"Будто всё одинаково, только тени чуть другие"*)

### 1.1 Definitive Root Cause: Missing `Standalone: Normal (RGBM)` Lightmap Encoding (`D3 / P3`)

#### Exact YAML Diff (`ProjectSettings/ProjectSettings.asset`)

```diff
--- UPSTREAM/ProjectSettings/ProjectSettings.asset
+++ OURS/ProjectSettings/ProjectSettings.asset
-  m_BuildTargetGroupLightmapEncodingQuality:
-  - m_BuildTarget: Standalone
-    m_EncodingQuality: 1
+  m_BuildTargetGroupLightmapEncodingQuality: []
```

- In Unity `2020.3`, `m_EncodingQuality: 1` selects **Normal Quality (RGBM, 8-bit RGBA32)** for `Standalone`, keeping `UNITY_LIGHTMAP_FULL_HDR` **undefined** so URP's `SampleLightmap()` (`Packages/com.unity.render-pipelines.universal@10.6.0/ShaderLibrary/Lighting.hlsl`) sets `encodedLightmap = true` and emits RGBM decoding:
  $$\text{decodedRGB} = \text{tex.rgb} \times 34.4932404 \times |\text{tex.a}|^{2.2}$$
- When `m_BuildTargetGroupLightmapEncodingQuality` is empty (`[]`), Unity `2020.3` defaults `StandaloneWindows64` to **High Quality (Full HDR, `m_EncodingQuality = 2`)**, defining `UNITY_LIGHTMAP_FULL_HDR` (`encodedLightmap = false`) and **skipping RGBM decoding completely**.

#### DXBC-Level Proof (Original `ChopChop.exe` vs Our Compiled `Library/ShaderCache`)

Scanning our entire `Library/ShaderCache` for compiled shaders containing the unique `UOP1_MainLightAndGI` `LIGHTMAP_ON` ramp constant (`0.179245293` / `0x3e378c14`) and checking for the RGBM multiplier (`34.4932404` / `0x4209f914`):

```text
Library/ShaderCache hits with lmRamp (0.179245293): total=550, WITH RGBM(34.49)=0, WITHOUT RGBM=550
```

Side-by-side 3Dmigoto v1.4.10 decompilation of `UOP1/Toon` (`LIGHTMAP_ON` pixel shader):

```hlsl
// === ORIGINAL ChopChop.exe (research/2026-12-10-shader-recovery/dxbc/UOP1__Toon/p0_ps_kw_LIGHTMAP_ON.3dmigoto.annotated.hlsl:191-196) ===
  r5.xyzw = t0.Sample(s0_s, r4.yz).xyzw;  // t0 = unity_Lightmap (RGBA32 RGBM)
  r4.y = log2(abs(r5.w));
  r4.y = 2.20000005 * r4.y;
  r4.y = exp2(r4.y);
  r4.y = 34.4932404 * r4.y;
  r6.xyw = r5.yzx * r4.yyy;               // <-- RGBM decode applied BEFORE RGBToHSV!

// === OURS (Library/ShaderCache/0/00785f0b4f1b81673f5e9564604debca.bin:L314-L315) ===
  r3.xyzw = t0.Sample(s0_s, w3.xy).yzwx;  // t0 = unity_Lightmap (SAME RGBA32 RGBM texture!)
  r4.x = cmp(r3.x >= r3.y);               // <-- ZERO RGBM decode! Alpha (M) is discarded; raw RGB enters RGBToHSV!
```

#### Quantitative Impact on Extracted Lightmaps (All 11 Lightmapped Scenes / 145 Lightmaps)

Every single AssetRipper-extracted lightmap in our project (`145 / 145` files across `Beach`, `Beach_Night`, `Field_Farms`, `Field_Hill`, `Forest`, `Mountain_Path`, `Town_Inner`, `Town_Market`, `Town_Upper`, `MainMenu`, and `TestingGround`) is still in the original RGBM format:

```yaml
# Assets/Scenes/Locations/Beach/Lightmap-0_comp_light.texture2D
  m_Width: 1024
  m_Height: 1024
  m_TextureFormat: 4    # RGBA32 (8-bit per channel)
  m_LightmapFormat: 2   # RGBM
  m_ColorSpace: 1       # sRGB
```

Because RGBM normalizes `max(R, G, B)` close to `1.0` and encodes **all luminance & baked-shadow attenuation in the Alpha (`M`) channel**, discarding `M` feeds values `>= 0.913` into `UOP1_MainLightAndGI`'s 4-stop HSV Value toon ramp (whose top clamp stop is `0.7652 -> 1.0`):

| Scene (`Lightmap-0` mip0 sample) | Metric | p10 (deep shadow) | p25 | p50 (median) | p90 (direct sun) | Baked Contrast (p90/p10 lin) |
|---|---|---:|---:|---:|---:|---:|
| **`Beach`** (`30,987` texels) | Raw Alpha (`M`) | `0.043` | `0.137` | `0.169` | `0.224` | — |
| `Beach` | Raw linear `RGB` max (**ours input**) | `0.913` | `0.956` | `0.973` | `1.000` | — |
| `Beach` | Decoded RGBM max (**original input**) | `0.032` | `0.418` | `0.663` | `1.232` | — |
| `Beach` | **Toon Ramp Output — OURS (`FULL_HDR`)** | **`1.000`** | **`1.000`** | **`1.000`** | **`1.000`** | **`1.00×`** (collapsed!) |
| `Beach` | **Toon Ramp Output — ORIGINAL (`RGBM`)** | **`0.313`** | **`0.724`** | **`0.951`** | **`1.000`** | **`12.89×`** |
| **`Beach_Night`** (`29,915` texels) | **Toon Ramp Output — OURS (`FULL_HDR`)** | **`0.476`** | — | **`1.000`** | **`1.000`** | — (night blown out to daylight!) |
| `Beach_Night` | **Toon Ramp Output — ORIGINAL (`RGBM`)** | **`0.183`** | — | **`0.443`** | **`0.702`** | — |

#### Why the User Perceived *"Almost Identical, Only Shadows Slightly Different"* on `Beach`

1. **Real-time directional shadows (`0–20m`) are 100% intact.** `URPAsset.asset`, `Sun_DirectionalLight`, `UOP1_SampleMainLightShadow`, and the 2-stop `shadowRamp` (`(0.248, 0.327, 0.481) -> 1.0`) are mathematically identical to upstream. Within `20m` of the camera, palm trees, rocks, the protagonist, and props still cast crisp real-time shadows onto the sand.
2. **Dynamic (non-lightmapped) objects are unaffected.** Characters, NPCs, and dynamic props take the `#else` branch of `UOP1_MainLightAndGI` (`SampleSH` + `dot(N, L) * shadowAtten`), never sampling `unity_Lightmap`.
3. **Baked shadows, baked AO, and distant shadows (`>20m`) vanish.** On `Beach`, `giToon` clamps to `1.0` across >90% of baked geometry (leaving only faint RGB chroma tint). Therefore:
   - Beyond `20m`, where `distFade = saturate((dist - 20) * 0.05)` fades out real-time shadows (`20–40m`) to hand off to baked shadows, **distant baked shadows disappear completely**.
   - Within `20m`, baked ambient occlusion (`m_AO: 1`, `m_CompAOExponentDirect: 2`), soft sky/bounce occlusion in crevices, and baked-shadow darkening under static overhangs vanish, making shadows visibly flatter and slightly lighter/cleaner than in `ChopChop.exe`.
   - On `Beach_Night` (where median `M = 0.082`), the same bug blows out the baked night lightmap from `0.443` median up to `1.000` daylight intensity.

---

### 1.2 Full Elimination Audit of All Other Rendering / Shadow Components

To guarantee no secondary shadow bug was missed, every other pipeline component was diffed exhaustively:

#### A. `UniversalRenderPipelineAsset` (`URPAsset.asset`) — **D1 / P2** (values `D0`, duplicate path `P2`)
Every single rendering parameter is **identical** between upstream `Assets/Settings/Graphics/URPAsset.asset`, ours `Assets/Settings/Graphics/URPAsset.asset`, and ours `Assets/Timelines/Tracks/URPAsset.asset`:

| Parameter | Upstream | Ours (both copies) | Match |
|---|---:|---:|---|
| `m_MainLightShadowmapResolution` | `2048` | `2048` | Exact |
| `m_ShadowDistance` | `20` | `20` | Exact |
| `m_ShadowCascadeCount` | `4` | `4` | Exact |
| `m_Cascade2Split` | `0.36397538` | `0.36397538` | Exact |
| `m_Cascade3Split` | `{0.1, 0.66}` | `{0.1, 0.66}` | Exact |
| `m_Cascade4Split` | `{0.1487805, 0.3173155, 0.46997404}` | `{0.1487805, 0.3173155, 0.46997404}` | Exact |
| `m_ShadowDepthBias` / `m_ShadowNormalBias` | `1` / `1` | `1` / `1` | Exact |
| `m_SoftShadowsSupported` / `m_ShadowType` | `1` / `1` | `1` / `1` | Exact |
| `m_AdditionalLightsRenderingMode` / `PerObjectLimit` | `1` (PerPixel) / `8` | `1` / `8` | Exact |
| `m_AdditionalLightShadowsSupported` | `0` | `0` | Exact |
| `m_MSAA` / `m_RenderScale` / `m_SupportsHDR` | `1` / `1` / `1` | `1` / `1` / `1` | Exact |
| `m_RequireDepthTexture` / `m_RequireOpaqueTexture` | `1` / `1` | `1` / `1` | Exact |
| `m_ColorGradingMode` / `LutSize` | `0` (LDR) / `32` | `0` / `32` | Exact |

> **Duplicate Asset Trap (`D1 / P2`)**: Both `ProjectSettings/GraphicsSettings.asset` (`m_CustomRenderPipeline`) and `ProjectSettings/QualitySettings.asset` (`customRenderPipeline`) point to `guid: 9ebc1047a3404d845bbdc2bc7e63b1ec` = **`Assets/Timelines/Tracks/URPAsset.asset`** (which binds `Assets/Timelines/Tracks/ToonRendererData.asset`), **not** `Assets/Settings/Graphics/URPAsset.asset` (`guid: 167110747dcf1d5468d18820e47bacae`). Editing the `Assets/Settings/Graphics/` copy has zero effect at runtime until references are consolidated.

#### B. `ToonRendererData.asset` & All 6 `ScriptableRendererFeature` Assets — **D1 / P1** (parameters `D0`, split/duplicated files `D1`)
All `6/6` `RenderObjects` features (plus `m_OpaqueLayerMask: 2855`, `m_TransparentLayerMask: 295`, `m_ShadowTransparentReceive: 1`, `m_RenderingMode: 0`, and all `56/56` `PostProcessData` shader/LUT refs) match upstream **identically** in both `Assets/Settings/Graphics/` and `Assets/Timelines/Tracks/`:

| # | Feature (`RenderObjects`) | Event | Queue | LayerMask | Override Material | Depth Override | Stencil State (Ref / Comp / Pass / Fail) | Match |
|---:|---|---:|---:|---:|---|---|---|---|
| 0 | `OccludingObjects` | `300` (AfterRenderingOpaques) | `0` (Opaque) | `2048` | None | Off | On: `Ref=1, Always(8), Replace(2), Keep(0)` | Exact |
| 1 | `CharacterObstructed` | `300` | `0` (Opaque) | `512` | `ObstructedCharacters_Dither` | On: `GreaterEqual(7), Write=0` | On: `Ref=1, Equal(3), Keep(0), Keep(0)` | Exact |
| 2 | `ObstructedTransparentFiller` | `500` (AfterRenderingTransparents) | `0` (Opaque) | `4096` | `ObstructedCharacters_Dither` | On: `GreaterEqual(7), Write=0` | On: `Ref=1, Equal(3), Keep(0), Keep(0)` | Exact |
| 3 | `HideWaterMask` | `300` | `0` (Opaque) | `1024` | None | Off | On: `Ref=5, Never(1), Keep(0), Replace(2)` | Exact |
| 4 | `CharacterUnobstructedTransparents` | `300` | `1` (Transparent) | `512` | None | Off | Off | Exact |
| 5 | `Water` | `450` (BeforeRenderingTransparents) | `1` (Transparent) | `16` | None | On: `LessEqual(4), Write=0` | On: `Ref=5, NotEqual(6), Keep(0), Keep(0)` | Exact |

*(Note: Upstream `ToonRendererData.asset` also carries an unreferenced orphaned sub-asset `DepthNormalsFeature` (fileID `6060256440939812884`) not listed in `m_RendererFeatures`, which AssetRipper extracted as `Assets/Settings/Graphics/DepthNormalsFeature.asset` — also unreferenced.)*

#### C. `QualitySettings.asset` & `GraphicsSettings.asset` — **D1 / P0**
- `QualitySettings.asset`: Single quality level `High` is byte-identical in every field (`shadows: 2`, `shadowResolution: 1`, `shadowDistance: 40`, `shadowCascades: 2`, `antiAliasing: 2`, etc.; URP shadows are governed by `URPAsset.asset`).
  - Minor metadata diff: `m_PerPlatformDefaultQuality` has stock indices (`Standalone: 5`, `Android: 2`, `WebGL: 3`) vs `0` in upstream. Because `m_QualitySettings.Count == 1`, Unity clamps index `5 -> 0` (`High`) at startup (`P0` currently, minor `P1` footgun if extra quality tiers are added later).
- `GraphicsSettings.asset`: `m_AlwaysIncludedShaders` includes 26 extra built-in shader fileIDs (including duplicate `16000`/`16001` entries from AssetRipper) and explicit `m_TierSettings` entries matching Unity's Standalone defaults. Zero runtime effect (`D1 / P0`).

#### D. `Beach.unity` Directional Light, `RenderSettings`, & `LightingData` — **D0 / P0** (re-bake `Locations.lighting`: **D2 / P2**)
- **`Sun_DirectionalLight`** (upstream prefab `Assets/Prefabs/Lights/Sun_Directional_Morning.prefab` + `Beach.unity` PrefabInstance `1315505986` vs ours `Beach.unity` fileID `6781`):
  - Transform: `pos=(0, 50, 0)`, `rot=(0.35388622, -0.06748072, 0.09314904, 0.9281887)` — **exact**.
  - Light: `m_Type: 1`, `m_Color: {1, 0.9662554, 0.8537736, 1}`, `m_Intensity: 1`, `m_BounceIntensity: 2`, `m_Lightmapping: 1` (Mixed), `m_Shadows: {m_Type: 2 (Soft), m_Strength: 1, m_Bias: 0.05, m_NormalBias: 0.4, m_NearPlane: 0.2}` — **exact**. (Only `m_ShadowAngle` is `0` vs `3` in prefab — bake-only soft-sun angle, zero runtime effect.)
- **`RenderSettings`**: `m_Fog: 1`, `m_FogColor: {0.37303567, 0.7172354, 0.8490566, 1}`, `m_FogMode: 3` (Exp2), `m_FogDensity: 0.0005`, `m_AmbientSkyColor`/`Equator`/`Ground`/`Mode: 0`, `m_SubtractiveShadowColor: {0.32489324, 0.36377177, 0.46226418, 1}`, `m_IndirectSpecularColor: {0.2022469, 0.36970854, 0.5160026, 1}` — **exact**.
- **`Beach/LightingData.asset`**: All `10/10` lightmaps, `1,058/1,058` `m_LightmappedRendererDataIDs` (verified intersecting `Beach.unity`'s `1,123` MeshRenderers), `7/7` `m_Lights`, `m_LightProbes`, `m_BakedAmbientProbeInLinear`, and `m_BakedReflectionProbeCubemaps` are intact.
- **`Locations.lighting` (`D2 / P2`)**: Re-bake settings drifted to Unity defaults:

```diff
--- UPSTREAM/Assets/Settings/LightBakingSettings/Locations.lighting
+++ OURS/Assets/Settings/LightBakingSettings/Locations.lighting
-  m_RealtimeEnvironmentLighting: 1
-  m_BakeBackend: 2
-  m_LightmapMaxSize: 1024
-  m_BakeResolution: 10
-  m_TextureCompression: 0
-  m_AO: 1
-  m_MixedBakeMode: 1
-  m_LightmapsBakeMode: 0
+  m_RealtimeEnvironmentLighting: 0
+  m_BakeBackend: 0
+  m_LightmapMaxSize: 4096
+  m_BakeResolution: 40
+  m_TextureCompression: 1
+  m_AO: 0
+  m_MixedBakeMode: 2
+  m_LightmapsBakeMode: 1
```
  Zero runtime effect until someone re-bakes lighting in the Editor.

#### E. Shadow Sampling in `UOP1_ToonCore.hlsl` vs Upstream `CustomLighting.hlsl` & `ToonLightingModel.shadersubgraph` — **D0 / P0**
- Upstream `CustomLighting.hlsl` (`MainLight_float`) calls the deprecated URP 10.6.0 overload `SampleShadowmap(shadowCoord, ..., shadowSamplingData, shadowStrength, false)`, which constructs `half4(shadowStrength, 1.0, 0.0, 0.0)` and delegates to `SampleShadowmap(..., shadowParams, false)`.
- Ours `UOP1_ToonCore.hlsl` (`UOP1_SampleMainLightShadow`) calls `MainLightRealtimeShadow(shadowCoord)`, which reads `GetMainLightShadowParams()` (`shadowParams.x = shadowStrength`) and calls the exact same `SampleShadowmap(..., shadowParams, false)`. In URP `10.6.0` `Shadows.hlsl:25-47`, `shadowParams.y` is unused (`// TODO`), so both paths compile to **identical** 9-tap tent PCF shadow sampling (`_SHADOWS_SOFT`) and cascade selection (`_MAIN_LIGHT_SHADOWS_CASCADE`).
- All 4 gradients, constants, `20..40m` camera distance fade, dynamic SH `3*GI + step(1, 1 - 3*GI)` fallback, unmasked main specular, and pre-emission linear fog in `UOP1_ToonCore.hlsl` match `ToonLightingModel.shadersubgraph`, `AdditionalLightsToon.shadersubgraph`, and `Fog.shadersubgraph` to single-precision float accuracy (`< 1e-7`).

---

## 2. All 16 Custom Shaders Audit (`Assets/Shader/` vs `Assets/Shaders/`)

### 2.1 Complete Pairing & Verification Table

Every recovered `.shader` was programmatically compared against its upstream `.shadergraph` for property names, types, default values, keywords, render states (`SurfaceType`, `AlphaMode`, `AlphaClip`, `TwoSided` → `Tags`/`Queue`/`Cull`/`Blend`/`ZWrite`), `ShadowCaster` vertex displacement parity, and lighting/effect math:

| # | Upstream `.shadergraph` | Recovered `.shader` (`Shader` Name) | Props (UP / Ours) | Default Val Diffs | Render State (`Queue` / `Cull` / `Blend` / `ZWrite`) | Keywords & `ShadowCaster` Parity | Drift | Pain |
|---:|---|---|---:|---:|---|---|---:|---:|
| 1 | `Toon.shadergraph` | `UOP1_Toon.shader` (`UOP1/Toon`) | 9 / 9 | **0** | `AlphaTest` / `Back` / `One Zero` / `On` (Exact) | Full shadow+LM+add+fog+inst; SC clip `0.5` | `D1` | `P1` |
| 2 | `Toon_DetailMaskTint.shadergraph` | `UOP1_Toon_DetailMaskTint.shader` (`UOP1/Toon_DetailMaskTint`) | 10 / 10 | **0** | `Geometry` / `Back` / `One Zero` / `On` (Exact) | Exact 3-channel detail mask hard-light/overlay tint; SC exact | `D1` | `P1` |
| 3 | `Toon_Glow.shadergraph` | `UOP1_Toon_Glow.shader` (`UOP1/Toon_Glow`) | 10 / 10 | **0** | `AlphaTest` / `Back` / `One Zero` / `On` (Exact) | Rim/Glow `Vector1_3e3b6395...` (`0.2`) + emission exact; SC clip `0.5` | `D1` | `P1` |
| 4 | `Toon_Ground.shadergraph` | `UOP1_Toon_Ground.shader` (`UOP1/Toon_Ground`) | 3 / 2* | **0** | `Geometry` / `Back` / `One Zero` / `On` (Exact) | 35° XZ world-pos UV projection exact; \*see note below | `D1` | `P1` |
| 5 | `Toon_Ground_VertexColour.shadergraph` | `UOP1_Toon_Ground_VertexColour.shader` (`UOP1/Toon_Ground_VertexColour`) | 12 / 12* | **0** | `Geometry` / `Back` / `One Zero` / `On` (Exact) | `shader_feature_local _DEBUG_VERTEX_COLOR_ON` + 4-tex RGBA blend exact | `D1` | `P1` |
| 6 | `Toon_RandomPositionTint.shadergraph` | `UOP1_Toon_RandomPositionTint.shader` (`UOP1/Toon_RandomPositionTint`) | 12 / 13† | **0** | `Geometry` / `Back` / `One Zero` / `On` (Exact) | `multi_compile_local _ HAS_WIND_ON`; world-pos tint + wind in Main & SC | `D1` | `P1` |
| 7 | `Toon_Shaking.shadergraph` | `UOP1_Toon_Shaking.shader` (`UOP1/Toon_Shaking`) | 11 / 11 | **0** | `AlphaTest` / `Back` / `One Zero` / `On` (Exact) | `UOP1_ShakingDisplaceWS` in **both** Main VS and `ShadowCaster` VS + clip `0.5` | `D1` | `P1` |
| 8 | `Toon_Slime.shadergraph` | `UOP1_Toon_Slime.shader` (`UOP1/Toon_Slime`) | 11 / 11 | **0** | `Transparent` / `Back` / `SrcAlpha OneMinusSrcAlpha` / `Off` (Exact) | Transparent toon + Fresnel/Rim; Main & SC exact | `D1` | `P1` |
| 9 | `Toon_Wind.shadergraph` | `UOP1_Toon_Wind.shader` (`UOP1/Toon_Wind`) | 11 / 11 | **0** | `Geometry` / `Back` / `One Zero` / `On` (Exact) | `UOP1_WindDisplaceWS` (vertex color `.g` mask) in **both** Main VS and `ShadowCaster` VS | `D1` | `P1` |
| 10 | `Water_Rivers.shadergraph` | `UOP1_Water_Rivers.shader` (`UOP1/Water_Rivers`) | 17 / 17 | **0** | `Transparent` / `Off` / `SrcAlpha OneMinusSrcAlpha` / `Off` (Exact) | Wave displacement in Main & SC, depth fade, foam, refraction, fog, toon light exact | `D1` | `P1` |
| 11 | `Water_Sea.shadergraph` | `UOP1_Water_Sea.shader` (`UOP1/Water_Sea`) | 17 / 18‡ | **0** | `Transparent` / `Off` / `SrcAlpha OneMinusSrcAlpha` / `Off` (Exact) | Wave displacement in Main & SC, foam, depth fade, refraction; `SeaFoam.png` bound in `.meta` `nonModifiableTextures` | `D1` | `P1` |
| 12 | `Fire.shadergraph` | `UOP1_Fire.shader` (`UOP1/Fire`) | 1 / 1 | **0** | `Transparent` / `Back` / `SrcAlpha One, One One` / `Off` (Exact) | Additive VFX + alpha clip in Main & SC exact | `D1` | `P1` |
| 13 | `Glass.shadergraph` | `UOP1_Glass.shader` (`UOP1/Glass`) | 5 / 5 | **0** | `Transparent` / `Back` / `SrcAlpha OneMinusSrcAlpha` / `Off` (Exact) | Fresnel opacity + `UOP1_MainLightAndGI` + `_SHADOWS_SOFT` exact | `D1` | `P1` |
| 14 | `ObstructedCharacter_Dither.shadergraph` | `UOP1_ObstructedCharacter_Dither.shader` (`UOP1/ObstructedCharacter_Dither`) | 2 / 2 | **0** | `AlphaTest` / `Back` / `One Zero` / `On` (Exact) | 4×4 Bayer screen-space dither + `_TintColor` + `_AlphaClipTreshold` exact | `D1` | `P1` |
| 15 | `Smoke.shadergraph` | `UOP1_Smoke.shader` (`UOP1/Smoke`) | 1 / 1 | **0** | `Transparent` / `Back` / `SrcAlpha OneMinusSrcAlpha` / `Off` (Exact) | Alpha-blended VFX + alpha clip in Main & SC exact | `D1` | `P1` |
| 16 | `Slash.shadergraph` | `Shader Graphs_Slash.shader` (`Shader Graphs/Slash`) | 1 / 1 | **0** | `Transparent` / `Off` / `SrcAlpha One, One One` / `Off` (Exact) | Two-sided additive slash trail exact | `D1` | `P1` |

#### Property Count Footnotes (All Zero-Drift Explanations)
- **\* `Texture2D_68FC8F24` (`SpecularMap`) in `Toon_Ground` & `Toon_Ground_VertexColour`**: Upstream declares `SpecularMap` on the blackboard and wires it into `ToonShading`, **but** leaves `ToonShading`'s `Specular Color` input hardcoded to `(0, 0, 0, 0)` (verified directly in both `.shadergraph` JSONs). Unity's ShaderGraph compiler dead-code-eliminated `Texture2D_68FC8F24` from both DXBC and `m_ParsedForm`, so omitting it has **zero runtime or material impact**.
- **† `_DEBUG_VERTEX_COLOR` & `HAS_WIND`**: ShaderGraph Boolean keywords automatically generate Material Inspector `[Toggle]` float properties in the compiled shader; our `.shader` files declare them identically.
- **‡ `_SampleTexture2D_8be6625426a343f09fa1a27e16ec1d13_Texture_1` in `UOP1_Water_Sea.shader`**: Inline `Sample Texture 2D` node referencing `SeaFoam.png` in `Water_Sea.shadergraph`, promoted by ShaderGraph to a `nonModifiableTextures` property — faithfully bound via `UOP1_Water_Sea.shader.meta` to `guid: 37302787b1c70f344909875185424b07` (`SeaFoam.png`).

### 2.2 Upstream `.shadergraph` Files Not Present in Ours (`D0 / P0` for Runtime)

Upstream `Assets/Shaders/` contains 4 additional top-level `.shadergraph` files (plus `Debug/VertexColourDebug.shadergraph` and `Unused/*`) that were never shipped in `ChopChop.exe`:
- `AggroEffect.shadergraph` — **0** upstream materials reference it.
- `Toon_Dissolve.shadergraph` — **0** upstream materials reference it.
- `Toon_DoubleSided.shadergraph` — **0** upstream materials reference it.
- `Toon_Rocks.shadergraph` — referenced only by `4` unshipped WIP materials (`Assets/Art/Nature/Rocks_Big/Rock_Big{1..4}_Moss.mat`).

Because none of these were compiled into `original/files/`, their absence is expected and causes **zero drift (`D0 / P0`)** for the shipped game baseline.

---

## 3. Materials Audit (`538` Ours vs `247` Upstream)

### 3.1 Inventory & Duplication Breakdown

| Category | Count | Notes |
|---|---:|---|
| **Total `.mat` files in Ours** | **538** | `527` game/resource + `11` mod materials (`Assets/Mods/ChefsWardrobe/Materials/`) |
| **Total `.mat` files in Upstream** | **247** | `47` are unshipped WIP/Whiteboxing/Unused (`23` in `Scenes/Whiteboxing`, `10` Props, `5` Nature, `3` Accessories, `3` WIP, `2` Effects, `1` Characters) |
| **Unique base material names in Ours** | **170** | `368` files are AssetRipper per-Addressable-bundle duplicates (`*_0.mat`, `*_1.mat`, …) |
| **Matched to Upstream `.mat`** | **514 / 514** | 100% of shipped game materials matched by canonical name |
| **Extra (non-game) `.mat` in Ours** | **24** | `11` `ChefsWardrobe` mod mats + `10` TMP font/sprite embedded sub-materials + `3` ProBuilder `Resources/materials/` |

### 3.2 Shader Binding Distribution

| Shader | Ours (`.mat` count) | Upstream (`.mat` count) | Notes |
|---|---:|---:|---|
| `UOP1/Toon` | 208 | 106 | Includes 6 `ChefsWardrobe` mod mats |
| `UOP1/Toon_RandomPositionTint` | 104 | 15 | High per-scene bundle duplication |
| `UOP1/Toon_DetailMaskTint` | 56 | 25 | |
| `UOP1/Toon_Wind` | 37 | 22 | |
| `URP/Particles/Unlit` | 25 | 6 | Includes 2 `ChefsWardrobe` mod mats |
| `Skybox/Procedural` | 12 | 8 | |
| `UOP1/Toon_Shaking` | 12 | 2 | |
| `UOP1/Toon_Ground` | 11 | 2 | |
| `UOP1/Toon_Ground_VertexColour` | 11 | 5 | |
| `UOP1/Water_Sea` | 10 | 3 | |
| `TextMeshPro/Mobile/Distance Field` | 8 | 2 | Includes extracted TMP font sub-mats |
| `URP/Unlit` | 7 | 8 | |
| `UOP1/Water_Rivers` | 6 | 2 | |
| `UOP1/Glass` | 5 | 7 | |
| `UOP1/Toon_Glow` | 4 | 2 | Includes 2 `ChefsWardrobe` mod mats |
| `UOP1/Toon_Slime` | 4 | 5 | |
| `UOP1/Fire` | 3 | 1 | Includes 1 `ChefsWardrobe` mod mat |
| `TextMeshPro/Bitmap` | 3 | 0 | Extracted TMP font sub-mats |
| `URP/Simple Lit` | 2 | 2 | |
| `UOP1/ObstructedCharacter_Dither` | 2 | 1 | Referenced by both `ToonRendererData` copies |
| `UOP1/Smoke` | 2 | 1 | |
| `Hidden/InternalErrorShader` | 2 | 0 | `Assets/Resources/materials/{Collider,Trigger}.mat` (unreferenced) |
| `Shader Graphs/Slash`, `TMP/Sprite`, `Sprites/Default` | 1 each (4 total) | 2 | |
| *(Unshipped upstream-only: `URP/Lit` 13, `Toon_Rocks` 4, `Campfire` 1, `VertexColourDebug` 1, `Skybox/6 Sided` 1)* | 0 | 20 | Whiteboxing/WIP only |

### 3.3 Forensic Property-Level Diff Across All `514` Matched Game Materials

| Property Class | Mismatches (of 514) | Drift / Pain | Details |
|---|---:|---:|---|
| Shader binding (`m_Shader`) | **0** | `D0 / P0` | 100% exact shader match |
| Shader keywords (`m_ShaderKeywords`) | **0** | `D0 / P0` | 100% exact (`HAS_WIND_ON`, `_FADING_ON`, `_SOFTPARTICLES_ON`, `_EMISSION`, etc.) |
| Custom render queue (`m_CustomRenderQueue`) | **0** | `D0 / P0` | 100% exact |
| Colors & vectors (`m_Colors`, incl. `_MainColor`, `_SpecularColor`, `_Tiling`, `_Offset`) | **0** | `D0 / P0` | 0 diffs above `2e-3` tolerance |
| Floats (`m_Floats`, incl. `_Smoothness`, wind/wave/glow params) | **0** | `D0 / P0` | 0 diffs above `2e-3` tolerance |
| Textures (`m_TexEnvs`, incl. `_MainTexture`, `_SpecularMap`, scale/offset) | **12** | `D0 / P0` | **All 12 are benign/equivalent:** `7× Probuilder_Toon_0..6.mat` bind extracted `GridBox_Default_0..6` (same texture as upstream's ProBuilder package `guid: 6344bf96...`); `5× Statue_Material_0..4.mat` have `null` for `_SpecularMap` & `Texture2D_300EB541` because upstream's `Statue_Material.mat` itself points to broken/missing GUIDs (`9e52134e...`, `550b1695...`) that resolved to `null` at build time! |

### 3.4 Minor Material Hygiene Issues (`D1 / P1`)
1. **368 Per-Bundle Duplicate Materials**: Editing e.g. `Beach` sand or a shared prop material in `Assets/Art/.../Materials/` may require finding which `_N` copy a specific scene references (`P1` authoring friction for mods/level edits).
2. **2 Unreferenced Broken ProBuilder Resource Materials**: `Assets/Resources/materials/Collider.mat` and `Trigger.mat` bind `Hidden/InternalErrorShader` (`fileID: 203`) because `com.unity.probuilder` is not in `Packages/manifest.json`. Verified **0 references** across all `.unity` scenes (`P0` runtime, `P1` hygiene).

---

## 4. Post-Processing Volumes Audit (`D1 / P0`)

Both URP `VolumeProfile` assets in `Assets/Settings/Graphics/` were compared component-by-component and field-by-field against upstream:

### 4.1 `PostProcessing.asset` (Global Gameplay Volume) — **3 / 3 Exact**

| Component | Active | Upstream Location | Ours Location | Exact Overrides | Match |
|---|---:|---|---|---|---|
| `Bloom` | `1` | Embedded sub-asset | `Assets/Settings/PostProcessing/Bloom.asset` | `threshold=1.5`, `intensity=5`, `scatter=0.5` | **100% Exact** |
| `ColorAdjustments` | `1` | Embedded sub-asset | `Assets/Settings/PostProcessing/ColorAdjustments.asset` | `postExposure=0.2`, `saturation=10` | **100% Exact** |
| `ShadowsMidtonesHighlights` | `1` | Embedded sub-asset | `Assets/Timelines/Tracks/ShadowsMidtonesHighlights.asset` | `shadows=(0.8807, 0.8889, 1, -0.0408)`, `shadowsStart=0`, `shadowsEnd=0.5` | **100% Exact** |

*(Note: Upstream `PostProcessing.asset` contains 3 unreferenced orphaned sub-assets — `WhiteBalance` ×2 and `ShadowsMidtonesHighlights` ×1 with all overrides off — which AssetRipper also extracted unreferenced into `Assets/Timelines/Tracks/{WhiteBalance,WhiteBalance_0,ShadowsMidtonesHighlights_0}.asset`. Neither project uses `Tonemapping`.)*

### 4.2 `PostUnderwater.asset` (Underwater Volume) — **4 / 4 Exact**

| Component | Active | Upstream Location | Ours Location | Exact Overrides | Match |
|---|---:|---|---|---|---|
| `ColorAdjustments` | `1` | Embedded sub-asset | `Assets/Settings/PostProcessing/ColorAdjustments_0.asset` | Exact match | **100% Exact** |
| `DepthOfField` | `1` | Embedded sub-asset | `Assets/Timelines/Tracks/DepthOfField.asset` | Exact match | **100% Exact** |
| `LensDistortion` | `1` | Embedded sub-asset | `Assets/Timelines/Tracks/LensDistortion.asset` | `intensity=0.299` | **100% Exact** |
| `Vignette` | `1` | Embedded sub-asset | `Assets/Settings/PostProcessing/Vignette.asset` | Exact match | **100% Exact** |

---

## 5. Prioritized Remediation Checklist

| Priority | Issue | Severity | Fix |
|---:|---|---:|---|
| **1 (Critical)** | **Broken RGBM Lightmap Decoding (`UNITY_LIGHTMAP_FULL_HDR`) across all 11 lightmapped scenes (`145` lightmaps)** | `D3 / P3` | In `ProjectSettings/ProjectSettings.asset`, restore `m_BuildTargetGroupLightmapEncodingQuality:` with `- m_BuildTarget: Standalone` / `m_EncodingQuality: 1` (or set *Project Settings → Player → Other Settings → Lightmap Encoding = Normal Quality* for Standalone), then rebuild shaders/player. Restores 12.89× baked shadow contrast on `Beach` and proper night lighting on `Beach_Night`. |
| **2 (High Hygiene)** | **Duplicate `URPAsset` & `ToonRendererData` bound in `Assets/Timelines/Tracks/`** | `D1 / P2` | Re-point `ProjectSettings/GraphicsSettings.asset` (`m_CustomRenderPipeline`) and `ProjectSettings/QualitySettings.asset` (`customRenderPipeline`) to `Assets/Settings/Graphics/URPAsset.asset` (`guid: 167110747dcf1d5468d18820e47bacae`), and delete the orphaned duplicates in `Assets/Timelines/Tracks/`. |
| **3 (Medium)** | **`Locations.lighting` drifted to Unity defaults** | `D2 / P2` | Restore `m_MixedBakeMode: 1` (Subtractive), `m_LightmapsBakeMode: 0` (Non-Directional), `m_AO: 1`, `m_LightmapMaxSize: 1024`, `m_BakeResolution: 10`, `m_TextureCompression: 0` if scenes will ever be re-baked. |
| **4 (Low)** | **`QualitySettings.asset` `m_PerPlatformDefaultQuality` indices (`Standalone: 5`) & unused `Resources/materials/{Collider,Trigger}.mat`** | `D1 / P1` | Reset `m_PerPlatformDefaultQuality` entries to `0`; delete the 2 unreferenced ProBuilder `Hidden/InternalErrorShader` materials (and optionally deduplicate the `368` per-bundle material copies). |

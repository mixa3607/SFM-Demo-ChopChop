# Stage 3 Track 2: URP Shader Recovery Research

Research workspace for recovering Chop Chop's custom URP 10.6.0 (`Unity 2020.3.17f1`) shaders from AssetRipper's extracted `primary-content/Assets/Shader/*.json` dumps (LZ4-compressed D3D11 DXBC + `m_ParsedForm` metadata).

## Scope

After unpacking real TextMeshPro Essential Shaders (`com.unity.textmeshpro@3.0.6`), removing 9 unreferenced ProBuilder editor materials, and consolidating 146 duplicate/redundant AssetRipper dummy `.shader` files (`unity-project` commit `161ba71`), the project uses **29 shaders**:

- **13 real TextMeshPro shaders** (`Assets/TextMesh Pro/Shaders/`)
- **16 canonical custom URP Shader Graph shaders** (`Assets/Shader/`, 467 materials):
  - `UOP1/Toon*` family (9 shaders, 439 materials): `Toon`, `Toon_RandomPositionTint`, `Toon_DetailMaskTint`, `Toon_Wind`, `Toon_Shaking`, `Toon_Ground`, `Toon_Ground_VertexColour`, `Toon_Slime`, `Toon_Glow`
  - Water family (2 shaders, 16 materials): `Water_Sea`, `Water_Rivers`
  - VFX / Misc (5 shaders, 12 materials): `Glass`, `Fire`, `Smoke`, `ObstructedCharacter_Dither`, `Shader Graphs/Slash`

## DXBC Decompiler Benchmark (102 Blobs / 16 Shaders)

| Tool | Result (102 DXBC) | Time | Notes |
|---|---:|---:|---|
| `AndresTraks/HlslDecompiler` (stock) | **0 / 102** | 3.3s | Fails 100% (`DxbcReader.cs:233`): Unity strips `RDEF` chunks; tool requires `RDEF` for shader version and CB/resource declarations. Even after patching version parsing from `SHEX`, only **22/102** survive (empty `ShadowCaster`/`DepthOnly` PS). |
| `bo3b/3Dmigoto v1.4.10` (`cmd_Decompiler.exe`) | **102 / 102** | 2.7s | Works directly on stripped Unity DXBC without `RDEF`; emits full IEEE-754 float constants and clean HLSL expressions. |
| `etnlgd/HLSLDecompiler v0.2` | **102 / 102** | 2.5s | Fork of older `3Dmigoto v1.2.45` (injects `IniParams`/`StereoParams`); strictly superseded by `3Dmigoto v1.4.10`. |
| `AssetRipper` `ShaderExportMode.Decompile` | N/A | — | Gated behind `GameFileLoader.Premium` in `vendor/asset-ripper/sources/`. |

## A/B/C Subagent Benchmark (`UOP1/Toon` + `UOP1/Water_Sea`)

Three isolated subagents reconstructed both `UOP1/Toon` (207 PS asm lines) and `UOP1/Water_Sea` (851 PS asm lines) into `abc-benchmark/`:

- **Arm A**: `bo3b/3Dmigoto v1.4.10` raw `.hlsl` + `meta.json` (`59` events)
- **Arm B**: `bo3b/3Dmigoto v1.4.10` + [`annotate_hlsl.py`](annotate_hlsl.py) inline Unity CB/texture symbols + `meta.json` (`56` events)
- **Arm C**: `fxc.exe /dumpbin` `.asm` only + `meta.json` (`52` events)

### Findings

1. **Unity `2020.3.17f1` URP `10.6.0` compilation (`verify-shaders`)**: All 6 shaders hit one shared URP 10.6.0 include quirk (`CommonMaterial.hlsl` must precede `Lighting.hlsl`/`Shadows.hlsl` for `LerpWhiteTo`). With that single include added, **all 6/6 shaders compiled with 0 errors and 0 warnings**.
2. **Contract & math fidelity**: All 3 arms matched `12/12` (`Toon`) and `21/21` (`Water_Sea`) Properties, 3 passes, SRP Batcher `UnityPerMaterial`, and every subtle Shader Graph quirk (`length(amp.xxx) - amp`, raw UV on `_SpecularMap`, `3*GI + step(1, 1-3*GI)` fallback, `NormalFromHeight` cofactor tangent projection, foreground refraction bleed rejection).
3. **Key advantage of Arm B (`3Dmigoto v1.4.10` + `annotate_hlsl.py`)**:
   - `fxc /dumpbin` (Arm C) rounds float literals to 6 digits (`0.564131`, `0.1792935`), whereas `3Dmigoto` preserves full single-precision IEEE-754 floats (`0.564130604`, `0.179293498`).
   - Inline Unity symbol comments from `annotate_hlsl.py` eliminate manual register-to-property translation errors across larger shaders.
4. **Two pipeline improvements discovered for full 16-shader recovery**:
   - Fix vertex-shader `params.constantBuffers` extraction in [`extract_dxbc.py`](extract_dxbc.py) so VS `UnityPerMaterial` fields (like wave/wind/shaking parameters) are also auto-annotated.
   - Extract one shadowed/fog/lightmap variant (`_MAIN_LIGHT_SHADOWS`, `LIGHTMAP_ON`, `FOG_EXP2`) alongside `base` — checking `_MAIN_LIGHT_SHADOWS` on `UOP1/Toon` proved that `shadowAttenuation` multiplies `NdotL` before the toon ramp, while main specular is **not** masked by `shadowAttenuation` (all 3 arms guessed otherwise from the unshadowed `base` variant alone!).

## Full 16-Shader Recovery & Oracle Audit

Upgraded [`extract_dxbc.py`](extract_dxbc.py) extracted **210** DXBC subprograms across all 16 custom shaders (`base` + `kw__MAIN_LIGHT_SHADOWS`, `kw_LIGHTMAP_ON`, `kw_FOG_EXP2`, `kw__ADDITIONAL_LIGHTS`, `feat_HAS_WIND_ON`, with `0` parse errors and `105/105` VS constant buffers decoded; `210/210` decompiled by `bo3b/3Dmigoto v1.4.10` and symbol-annotated by [`annotate_hlsl.py`](annotate_hlsl.py)).

All 16 shaders + shared `Assets/Shader/UOP1_ToonCore.hlsl` were reconstructed directly into `unity-project` (`0` DummyShaders remaining) and audited by two independent read-only Oracles against upstream `.shadergraph`/`.shadersubgraph`/`CustomLighting.hlsl`:

- **4 shaders scored `10/10` out of the gate**: `UOP1/Fire`, `UOP1/Smoke`, `UOP1/ObstructedCharacter_Dither`, `Shader Graphs/Slash`.
- **`UOP1/Glass` scored `9.8/10`** (`0` criticals).
- **All 11 remaining shaders (`9` `UOP1/Toon*` + `Water_Sea` + `Water_Rivers`) matched 100% of original math** (`LIGHTMAP_ON` 4-stop HSV + 2-stop shadow ramp + 20–40m distance fade, dynamic SH, unmasked main specular, linear ShaderGraph Fog before emission, 35° XZ ground rotation, vertex wind/shaking/waves, `SeaFoam.png` `.meta` binding) and shared one URP 10.6.0 pragma issue: `#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE` had to be split into two separate `#pragma multi_compile` lines (URP 10.6.0 enables both simultaneously).
- Fixed the split shadow pragmas across all 11 shaders, `_RECEIVE_SHADOWS_OFF` guard in `UOP1_ToonCore.hlsl`, `multi_compile_local _ HAS_WIND_ON` in `Toon_RandomPositionTint`, `multi_compile_fragment _ _SHADOWS_SOFT` in `Glass`, and `_DEBUG_VERTEX_COLOR_ON` channel mixer in `Toon_Ground_VertexColour`.
- Final Unity `2020.3.17f1` verification:
  - `verify-shaders`: **29/29** (`0` errors, `0` warnings, `0` DummyShaders)
  - `audit`: **535** materials, **305** AnimationClips, **15/15** scenes (`0` broken shaders, `0` hard errors)
  - `smoke-test`: `Initialization` → `PersistentManagers` → `MainMenu` + `Localization` → `Gameplay` + `Beach` (`0` exceptions, `0` errors)


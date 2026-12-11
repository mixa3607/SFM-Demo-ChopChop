# SFM (Source-First Modding)

Source-First Modding (`SFM`) is a Windows + WSL2 workshop for recovering compiling, IL-verified C# sources from compiled Unity IL2CPP games, then building standalone Unity Editor projects and runtime mods from real sources instead of blind `DummyDll` stubs.

This repository is currently configured for the target declared in [`game.yaml`](game.yaml); live pipeline progress is tracked in [`STATUS.md`](STATUS.md).

## Clean-room demo & audit results

[![Original vs Rebuilt — 1:1 Frame-Locked Wipe](research/2026-12-11-demo-capture/output/original-vs-rebuilt-wipe.webp)](research/2026-12-11-demo-capture/output/original-vs-rebuilt-wipe.mp4)

*1:1 frame-locked wipe comparing the compiled IL2CPP build (`Original`) against the SFM-recovered Unity build (`Rebuilt`) — click for the [full 60 FPS MP4](research/2026-12-11-demo-capture/output/original-vs-rebuilt-wipe.mp4) ([capture harness](research/2026-12-11-demo-capture/README.md)).*

<details>
<summary>Side-by-side 60 FPS video &amp; 1:1 comparison screenshots</summary>

[![Original vs Rebuilt — 1:1 Side-by-Side](research/2026-12-11-demo-capture/output/original-vs-rebuilt-sbs.webp)](research/2026-12-11-demo-capture/output/original-vs-rebuilt-sbs.mp4)

*Side-by-side 1:1 replay — click for the [full 60 FPS MP4](research/2026-12-11-demo-capture/output/original-vs-rebuilt-sbs.mp4).*

![Main Menu — 3D Backdrop, UI & Localization](research/2026-12-11-demo-capture/output/screenshots/01-main-menu.png)

![Beach — URP Water, Foliage & Lighting](research/2026-12-11-demo-capture/output/screenshots/02-beach-shaders.png)

![Beach — Running Jump & StateMachine](research/2026-12-11-demo-capture/output/screenshots/03-jump-parkour.png)

![Beach — Melee Attack & VFX](research/2026-12-11-demo-capture/output/screenshots/04-combat-swing.png)

![Inventory UI — Addressables & Localization](research/2026-12-11-demo-capture/output/screenshots/05-inventory-ui.png)

</details>

This repository demonstrates the full SFM pipeline end-to-end against the compiled IL2CPP Windows build of *Chop Chop* under a **clean-room boundary**: C# reconstruction (`340` classes), IL-verified polishing (`358` files), C# 8.0 lowering, Unity project bootstrap/assets/scenes/Addressables/Localization/Timeline recovery, and both runtime mods were produced without inspecting upstream `UnityTechnologies/open-project-1`. Two explicitly authorized, isolated read-only oracle checks against upstream were used solely to diagnose systemic bug classes in the underlying core recovery tools — Stage 1a `Cpp2IL` IL2CPP `v27.1` lifting ([`2026-12-10-cpp2il-recovery-quality`](research/2026-12-10-cpp2il-recovery-quality/README.md)) and Stage 3 URP `10.6.0` DXBC shader pragma/keyword quirks ([`2026-12-10-shader-recovery`](research/2026-12-10-shader-recovery/README.md)). Only after locking the finished repository was a full post-mortem diff audit run against upstream source.

- **Deliverables:** a standalone compiling Unity Editor project ([`unity-project/`](unity-project/README.md)) that builds a playable `StandaloneWindows64` player, plus two live-verified BepInEx IL2CPP mods in [`profiles/demo/profile.yaml`](profiles/demo/profile.yaml) — code-only [`Sfm.Mods.ChefFu`](mods/mixa3607--SfmMods/src/Mods.ChefFu/README.md) and AssetBundle-backed [`Sfm.Mods.ChefsWardrobe`](mods/mixa3607--SfmMods/src/Mods.ChefsWardrobe/README.md).
- **Verified fidelity ([full audit report](research/2026-12-11-upstream-audit/README.md)):**
  - **0 blockers (`P4`)** and **0 regressions affecting IL2CPP runtime modding**.
  - **C# & shaders:** `363/363` runtime types recovered (`0` logic defects across all `110` gameplay/`UOP1.StateMachine` files; `100%` of raw Cpp2IL errors healed by LLM reconstruction), and `16/16` custom URP shaders + `514/514` matched materials at `D0` math parity.
  - **Data & content:** `100%` runtime parity across all `15/15` shipped scenes (`0` broken scripts), `106/106` prefabs, `481/481` ScriptableObjects, `10/10` Timelines, `878/878` Addressables entries, `495/495` localization strings, and `24/24` `AnimationEvent`s.
  - **Honest gaps (Editor authoring / rebuilt-player fidelity only):** missing RGBM lightmap encoding flag in `ProjectSettings` (root cause of reduced baked-shadow contrast), missing inventory item-inspector descriptions in the rebuilt player (visible during the Inventory segment of the comparison video above), two LLM-dropped null/validity guards (`InventorySO.IngredientsAvailability`, `SceneLoader.UnloadPreviousScene`), one lost `AvatarMask` (`PigChefAttackMask`), plus unavoidable build-time stripping of Editor scripts, ShaderGraph node graphs, FBX sources, and Prefab Variants.
- **Cost & agent autonomy:**
  - **Subscription cost (no pay-per-token API billing):** bulk C# reconstruction (`340` classes) and polish (`358` files) used **~4% of an OpenCode Go plan ($10/month)** on `deepseek-v4.1-flash` (~$0.40 amortized). Orchestration, RE research, toolkit/Cpp2IL development, 16 URP shaders, both runtime mods, and the post-lock upstream audit ran on a **Google AI Pro plan ($20/month)** using `Gemini 4 Neon` (exact monthly quota share not reported by the plan; completed within a single cycle).
  - **Autonomy (this run, including greenfield tooling — ~85–90%):** all C#, HLSL, TypeScript, and Unity build/asset code across the `34` demo-run commits (`25` on `master`, `9` on `unity-project`; subsequent post-audit commits on `master` hold standalone toolkit hardening prepared for backport to the template repo) was authored and verified by the agent and subagents over ~1 day with **~48 short human prompts** — roughly 55% architecture/scope approvals, 25% policy gates and host actions (authorizing clean-room/audit boundaries, `git push`, visual screenshot & playtest check), and 20% first-time environment/tooling blockers (WSL-to-NTFS BepInEx launch, Cpp2IL v27.1 fixes).
  - **Projected autonomy (excluding tooling build-out — ~95%+):** with the promoted toolkit (`Cpp2IL` fixes, `Sfm.Tools`, `unity-project-bootstrap`, `vendor/3dmigoto`, `Sfm.Editor`), repeating the workflow on a comparable Unity IL2CPP title reduces human involvement to ~5–10 high-level checkpoints (baseline setup, stage locks, mod selection, and visual sign-off).

## High-level flow

```mermaid
flowchart LR
    original["original/files"] --> extract["1. Extract & Decompile"]
    extract --> source["2. Reconstruct & Polish (LLM + IL verify)"]
    source --> lower["3. Lower to Unity C#"]
    lower --> unity["4a. Standalone Unity Project"]
    lower --> mods["4b. Mods & Profiles"]
    original --> mods
```

Runtime mods (BepInEx) can be built before every class is reconstructed, but the workshop is structured around recovering clean sources first and treating them as the foundation for both Unity project work and mods.

## Documentation

- [Setup & onboarding](docs/setup.md) — hard host requirements (Windows + WSL2, IDA Pro 9.5), game onboarding, `game.yaml` / `game.local.yaml`, and vendor tool setup.
- [Pipeline workflow & stage locks](docs/workflow.md) — stage boundaries, change propagation rules, and exit criteria.
- [Tested stack & field notes](docs/tested-stack.md) — verified Unity line, RE tools, workhorse LLM models, and known boundaries.
- [Repository status](STATUS.md) — current stage checklist for the active game baseline.
- [All docs & dev conventions](docs/README.md) — `.NET` and `Deno` conventions, plus component links.

## Component entry points

- [`extracted/`](extracted/README.md) — extraction and source-materialization recipes.
- [`tools/Sfm.Tools/`](tools/Sfm.Tools/README.md) — `.NET` CLI (`config`, `profile`, `reconstruct`, `polish`, `lower`, `unity`, `lfs`).
- [`tools/deno/`](tools/deno/README.md) — `Deno` tools (`mcp-bridge`, `mcp-reconstruct`, `class-reconstruct`, `class-polish`).
- [`unity-project/`](unity-project/README.md) — standalone Unity project submodule pointer (`sources/`).
- [`mods/`](mods/README.md) & [`profiles/`](profiles/README.md) — mod recipes and layered Windows game profiles.
- [`AGENTS.md`](AGENTS.md) — repository structure, write boundaries, and contributor rules.

## License

This repository's own code, scripts, and documentation are licensed under the [Mozilla Public License 2.0](LICENSE) (`MPL-2.0`).

Third-party tools and mods referenced as submodules under `vendor/` and `mods/` retain their own upstream licenses. This repository does not include game files or proprietary third-party software (such as IDA Pro or Unity Editor).

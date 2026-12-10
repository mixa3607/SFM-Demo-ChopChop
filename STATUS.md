# Pipeline Status

Stage tracking for the active game baseline declared in [`game.yaml`](game.yaml).
Stage definitions, propagation rules, and exit criteria live in [`docs/workflow.md`](docs/workflow.md).

## Stage 0 — Baseline (Hard-Lock #1)

- [x] `original/files/` verified with `original/manifest.json` (`./original/check.sh`)
- [x] `game.yaml` configured (`game.name`, `game.version`, `game.exeName`, `game.dataDir`, `game.unityVersion`, `game.langVersion`)
- [x] Local providers and secrets configured in gitignored `game.local.yaml`

## Stage 1 — Static Extraction (Soft-Lock)

### Stage 1a — Binary & code extraction
- [x] `extracted/il2cpp-metadata`
- [x] `extracted/ida-db` — *deviation*: `extracted/ida-db/output/` (`*.i64`) is gitignored and not stored in Git LFS
- [x] `extracted/cpp2il`
- [x] `extracted/decompiled-cs`

### Stage 1b — Independent extracts
- [x] `extracted/unity-assets`
- [x] `extracted/bepinex-libs` — *deviation*: not packed/stored in Git LFS (`output.tar` omitted); profile execution uses Windows NTFS `profiles.localDir` (see `research/2026-12-10-bepinex-libs-timeout/`)

## Stage 2 — Source Loop (Replayable until Unity Handoff)

- [x] `extracted/reconstructed-cs`
- [x] `extracted/polished-cs`
- [x] `extracted/lowered-cs`

## Hard-Lock #2 — Unity Handoff

- [x] Static pipeline frozen at baseline Git tag (`unity-baseline-v1.0`)
- [x] Standalone Unity Editor repository bootstrapped and pinned at `unity-project/sources` (`f630cbc` on orphan branch `unity-project`)

> [!IMPORTANT]
> Once Unity Handoff is completed, Stages 0–2 are hard-locked for the Unity project. Do not regenerate `extracted/` expecting changes to flow into `unity-project/sources`; ongoing Unity fixes belong directly in the standalone Unity repository.

## Stage 3 — Ongoing Work

- [x] **Unity project** (`unity-project/sources`, pinned at `38448db` on branch `unity-project`) — Addressables, Localization, Timeline, all 16 custom URP shaders, StandaloneWindows64 player build + live verification, domain-organized scripts/art, and `ChefsWardrobe` AssetBundle pipeline completed
- [x] **Runtime mods & profiles** (`mods/`, `profiles/`) — `Sfm.Mods.Shared`, `Sfm.Mods.ChefFu` (parkour, combat overdrive, toggleable `UOP1.StateMachine` HUD), `Sfm.Mods.ChefsWardrobe` (reproducible Unity `2020.3.17f1` AssetBundle + resurrected `CustomizationTab` + Beach pickups + save-file guard), `Sfm.Mods.ConfigReloader` IL2CPP IMGUI fix, and `profiles/demo` verified live in `ChopChop.exe`

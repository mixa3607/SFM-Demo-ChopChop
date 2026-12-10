# Stage 2 — Reconstruct & Polish Run Log (Chop Chop v1.0)

Tracks every `class-reconstruct` and `class-polish` batch configuration, outcome, agent complaint/note (`reconstruct_report_note`), and fix applied between batches.

- Target baseline: `game.yaml` (*Chop Chop* v1.0, `Unity 2020.3.17f1`, IL2CPP `v27.1`), Cpp2IL `82587a2`.
- Model: `opencode-go/deepseek-v4.1-flash#high` (`reconstruct`), `opencode-go/deepseek-v4.1-flash#low` (`polish`).
- Inventory: [`inventory.json`](inventory.json)
  - `UOP1.StateMachine` (13 files): 8 Tier 1 (explicit problems), 5 Tier 2 (clean-looking)
  - `Assembly-CSharp` (345 files): 184 Tier 1 (explicit problems, incl. 5 `DG/Tweening`), 146 Tier 2 (clean-looking), 15 pure enums/interfaces (0 methods)

## Batch Log

| Batch | Config | Assembly | Scope | Result | Notes / Complaints |
| --- | --- | --- | --- | --- | --- |
| 01 | [`configs/batch-01-uop1-tier1.yaml`](configs/batch-01-uop1-tier1.yaml) | `UOP1.StateMachine` | 8 Tier 1 types | **8/8 passed** (3m 4s) | 0 notes, 0 warnings (`2026-12-09T23-23-43-957Z-b4b1f9c3`) |
| 02 | [`configs/batch-02-uop1-tier2.yaml`](configs/batch-02-uop1-tier2.yaml) | `UOP1.StateMachine` | 4 Tier 2 types (`IStateComponent` skipped: no native methods) | **4/4 passed** (22s) | 0 notes, 0 warnings (`2026-12-09T23-28-01-024Z-af443118`) |
| 03 | [`configs/batch-03-ac-tier1-part1.yaml`](configs/batch-03-ac-tier1-part1.yaml) | `Assembly-CSharp` | 24 Tier 1 game types (heaviest #1–24) | **24/24 passed** (13m 9s) | 8 notes (`2026-12-09T23-28-44-546Z-968753fd`): 4x field-like `event` init bug in `SemanticFactVerifier`, 3x `/OPT:ICF` delegate aliases (`DOSetter.Invoke`, `AudioConfigurationChangeHandler.Invoke`), 1x benign `ambiguity` (`MenuSelectionHandler`). **Fixed both in `SemanticFactVerifier.cs` & `config/reconstruct.yaml`; re-queued 6 classes in Batch 04.** |
| 04 | [`configs/batch-04-ac-tier1-part2.yaml`](configs/batch-04-ac-tier1-part2.yaml) | `Assembly-CSharp` | 6 clean re-runs from Batch 03 + 26 Tier 1 game types (#25–50) | **32/32 passed** (7m 47s) | 4 notes (`2026-12-09T23-44-37-689Z-66639b42`): 0 notes on all 26 new types & on `UISettingsGraphics/Language`, `UIPopup`; 3x `DOSetter.Invoke` ICF alias missed because `IsComdatSatisfied` checked `ResolveTypeIds` before `icfAliases` (generic `DOSetter<T>` returned 0 rows). **Fixed in `NativeFactsVerifier.cs`; re-queued 3 classes in Batch 05.** |
| 05 | [`configs/batch-05-ac-tier1-part3.yaml`](configs/batch-05-ac-tier1-part3.yaml) | `Assembly-CSharp` | 3 clean re-runs + 45 Tier 1 game types (#51–95) | **48/48 passed** (9m 36s) | 3 notes (`2026-12-09T23-54-34-164Z-fa590f7a`): 0 notes on all 3 re-runs (`DOSetter` ICF fix confirmed); 2x cross-assembly UnityEngine inlining (`MultiInputButton.OnSubmit` inlined `Button.OnSubmit`/`StartCoroutine`, `Save.LoadFromJson` inlined `JsonUtility.FromJsonOverwrite`), 1x benign `RotateAction` using `protected OriginSO` instead of `internal _originSO`. No systemic checker bugs. |
| 06 | [`configs/batch-06-ac-tier1-part4.yaml`](configs/batch-06-ac-tier1-part4.yaml) | `Assembly-CSharp` | 40 Tier 1 game types (#96–135) | **40/40 passed** (4m 39s) | 3 benign notes (`2026-12-10T00-04-53-262Z-4edf4a89`): 2x `OriginSO` property vs `internal _originSO` (`IsMovingCondition`, `TimeElapsedRandomCondition`), 1x `FallCatcher` recovering inlined `Damageable.Kill()`. 0 warnings, 0 checker issues. |
| 07 | [`configs/batch-07-ac-tier1-part5.yaml`](configs/batch-07-ac-tier1-part5.yaml) | `Assembly-CSharp` | 41 Tier 1 game types (#136–176) | **41/41 passed** (2m 26s) | 1 benign note (`2026-12-10T00-09-51-312Z-0fdcd855`): `AudioConfigurationSO` noting `/OPT:ICF` COMDAT folding of `get_Priority`/`set_Priority` onto `QuestlineSO` (same `[this+0x20]` int getter/setter). 0 warnings, 0 checker issues. |
| 08 | [`configs/batch-08-ac-tier1-dg-and-generics.yaml`](configs/batch-08-ac-tier1-dg-and-generics.yaml) | `Assembly-CSharp` | 4 `DG/Tweening` + 4 open-generic/nested Tier 1 types | **8/8 passed** (4m 56s) | 2 benign notes (`2026-12-10T00-12-33-796Z-d2e7afed`): `DOTweenModuleUtils` (`Type.GetMethod` 5-arg overload vs protected `GetMethodImpl`), `DOTweenCYInstruction` (`TweenExtensions.IsComplete()`/`CompletedLoops()` vs inlined `internal` fields of `DOTween.dll`). All 4 open-generic/nested types passed cleanly. **100% of Tier 1 complete (192/192).** |
| 09 | [`configs/batch-09-ac-tier2-part1.yaml`](configs/batch-09-ac-tier2-part1.yaml) | `Assembly-CSharp` | 48 Tier 2 types (#1–48) | **48/48 passed** (6m 09s) | 3 critical checker-bug notes (`2026-12-10T00-17-51-359Z-9d683ed3`): top-level delegates (`AudioCueFinishAction`, `AudioCuePlayAction`, `AudioCueStopAction`) failed `ContractVerifier` because `MethodKind.DelegateInvoke` was omitted, forcing class workarounds; `ReconstructionExporter` also lacked `DelegateDeclarationSyntax` and `AttributeTargets.Delegate`. **Fixed all three in `Sfm.Tools`, verified 13/13 tests + live check, re-queued 3 delegates in Batch 10.** |
| 10 | [`configs/batch-10-ac-tier2-part2.yaml`](configs/batch-10-ac-tier2-part2.yaml) | `Assembly-CSharp` | 3 delegate re-runs + 48 Tier 2 types (#49–96) | **51/51 passed** (1m 57s) | 0 notes, 0 warnings (`2026-12-10T00-28-30-685Z-e0d9e489`). All 3 delegates passed cleanly in 11–17s (down from 213–345s). |
| 11 | [`configs/batch-11-ac-tier2-part3.yaml`](configs/batch-11-ac-tier2-part3.yaml) | `Assembly-CSharp` | 48 Tier 2 types (#97–144, incl. `FactorySO<T>`) | **48/48 passed** (1m 41s) | 0 notes, 0 warnings (`2026-12-10T00-30-42-289Z-0cbaa9f6`). **100% of runnable types across both assemblies complete (12 `UOP1.StateMachine` + 328 `Assembly-CSharp` = 340/340).** |

## Export & Materialization (`extracted/reconstructed-cs`)

- Exported via `./tools/sfm-tools.sh reconstruct export` for both `UOP1.StateMachine` (12 classes, 0 notes) and `Assembly-CSharp` (328 classes, 10 benign notes).
- Materialized via `./extracted/reconstructed-cs/extract.sh`.
- **IL2CPP v27.1 `[DefaultMember]` finding**: `UOP1.StateMachine.csproj` compiled with 0 errors immediately. `Assembly-CSharp.csproj` hit a single `CS0021` (`GameInput.cs:581`: `ReadOnlyArray<InputControlScheme>[idx]`) because Il2CppDumper on IL2CPP v27.1 cannot emit real `[System.Reflection.DefaultMember("Item")]` custom attributes onto `DummyDll/Unity.InputSystem.dll` (only `[Il2CppDummyDll.AttributeAttribute(Name = "DefaultMemberAttribute", ...)]`). Extended `ProjectLoader` (polish) and `CSharp9LowerService` (lower) to call `CandidateCompiler.RestoreMissingDefaultMembers(module)` on referenced DummyDlls; full-assembly Roslyn + AsmResolver polish verification on `Assembly-CSharp` now passes with 0 compile errors (468 types, 2,056 methods, 28,469 instructions).

## Polish Batch Log

| Batch | Config | Assembly | Scope | Result | Notes |
| --- | --- | --- | --- | --- | --- |
| P01 | [`configs/polish-01-uop1-all.yaml`](configs/polish-01-uop1-all.yaml) | `UOP1.StateMachine` | All 13 files (`all: true`) | *running* | — |

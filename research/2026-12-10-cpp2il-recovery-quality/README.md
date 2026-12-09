# Cpp2IL Recovery Quality Research (Chop Chop v1.0 vs Private v31.1 Baseline)

## Question and inputs

Can the highest-impact decompilation failures on *Chop Chop* v1.0 (`Unity 2020.3.17f1`, IL2CPP metadata `v27.1`) be fixed in the repository's Cpp2IL fork (`a64cf930d46582b11db7e775272cf4cb02cc9f1e`) **without regressions** on a private Unity `2022.3.62f2` (`v31.1`) comparative baseline and without introducing silent semantic corruption?

Inputs:

- Target game: `original/files/` (*Chop Chop* v1.0, `Unity 2020.3.17f1`, IL2CPP `v27.1`), `extracted/ida-db/output/GameAssembly.dll.i64`, `extracted/il2cpp-metadata/output/il2cpp.h`
- Comparative baseline (read-only): private Unity `2022.3.62f2` (IL2CPP `v31.1`) game build with persisted IDA hints (`684` game-logic focus files out of `1,108` total `Assembly-CSharp` files)
- Baseline Cpp2IL: `vendor/cpp2il/install/Cpp2IL` (`a64cf930d46582b11db7e775272cf4cb02cc9f1e`), `vendor/ilspy/install/ilspycmd` (`05c2e753`)
- Isolated prototype workspace (gitignored): `cpp2il-work/` and `out/` (`bench.py`, `candidate.patch`, `report_baseline.json`, `report_final.json`, `run_final_*`)

## Root causes identified on Chop Chop (`a64cf93`)

1. **Inlined Boehm incremental GC write barrier (~80% of all artifacts)**:
   - `WriteBarrierRecovery` already existed in the fork, but returned immediately because `X86KeyFunctionAddresses.GetWriteBarrier()` returned `0` (all 5 corlib anchors in Unity 2020.3 either inlined the barrier or called an outlined setter), even though PE exports `il2cpp_gc_is_incremental` (`0x1801F6F50`) and `il2cpp_gc_wbarrier_set_field` (`0x1801F70E0`) expose the flag address (`0x181594E60`) directly.
   - Address-materialized reference field stores (`lea r8, [this+off]; mov [r8], val`) were not folded from `Add(base, imm)` into `MemoryOperand`, leaving `this + offset` (`CS0019`) and `Unmanaged memory store`.
2. **Hardcoded IL2CPP `v31.1` struct offsets and literal benchmark VAs**:
   - `RgctxResolver`, `MetadataInitGuardRemover`, `InlinedIsInstRecovery`, `NativeHelperRecovery`, `DelegateConstructorRecovery`, and `InvokerRecovery` hardcoded post-v29 `MethodInfo`/`Il2CppClass` offsets (e.g. `MethodInfo::klass` `+0x20` vs `+0x18`, `rgctx_data` `+0x38` vs `+0x30`, `Il2CppClass::bitflags1` `+0x135` vs `+0x132`, `typeHierarchyDepth` `+0x130` vs `+0x12C`) and literal VAs from the earlier private `v31.1` baseline.
   - Outlined v27.1 helpers (`0x1800605C0` leaf `Delegate..ctor`, `0x18005B2A0` `GetInterfaceMethod`, `0x180055740` `SzArrayRefSet`, `0x180059330` etc. `OutlinedRefFieldSetter`) were missed.
3. **`shufps` packed lane extraction gaps (21 / 21 failures in Chop Chop)**:
   - `TryPlanPackedSlice` did not walk past `movss reg, reg` (`offset >= 4`) or `movsd reg, reg` (`offset >= 8`), did not handle `movq xmm, r64` (8-byte `Vector2` GPR transfers), and did not recover MSVC's static-`Vector3` stack-spill high-dword loads.
4. **Silent semantic bugs uncovered by isolated oracle verification (and fixed at root cause)**:
   - `Simplifier.ReplaceLocalsUntilReassignment` forwarded mutable memory reads (`FieldReference`/`MemoryOperand`/`ArrayAccess`) across intervening stores and calls (causing off-by-one post-increment and swap-clobber bugs in both games).
   - 7 passes running before `StackStructRecovery` called `DeadCodeEliminator.Run` (`keepStackSlots: false`) instead of `EliminateDeadRegisters`, wiping stack-struct sub-slot writes (including `.y`/`.z` vector lanes and `AudioCueKey.AudioCue`) once write barriers stopped referencing them.
   - `StackStructRecovery` / `SsaSimplifier` could forward a reference-type local into a value-type `FieldReference`, zero out-param address-taken stack slots in `ReplaceUndefinedCopySource`, or hoist `slot = 0` across blocks in `EnsureSlotDefined`.
   - `MetadataResolver.Generics.FindMethodInfoTarget` trusted stale volatile registers on unknown native calls (`@18023EE90` mis-resolved to `Dictionary.FindEntry`, plus 17 false positives on the private `v31.1` baseline), while `InternalCallGuardRemover.BindCallsToResolvedPointers` did not bind `[methodInfo + 0]` dereferences.

## A/B benchmark results (`a64cf93` baseline -> refactored candidate)

All runs executed with `--use-processor attributeanalyzer --output-as dll_il_recovery` via `out/bench.py` (unblocked Roslyn `csc` audit + `measure.py --report-only`).

### Chop Chop — `Assembly-CSharp.dll` (349 files)

| Metric | Baseline (`a64cf93`) | Candidate | Delta |
| --- | ---: | ---: | ---: |
| `NoteDecompilerIssue` | 11,187 | **712\*** | **-10,475 (-93.6%)** |
| `Not implemented: shufps` | 21 | **0** | **-21 (-100%)** |
| `il_expected_mismatch` | 6,736 | **905\*** | **-5,831 (-86.6%)** |
| `discarded_out` | 23 | **2** | **-21 (-91.3%)** |
| Roslyn unblocked semantic errors | 5,015 | **865\*** | **-4,150 (-82.8%)** |
| Roslyn clean files (sem/syn) | 169 / 349 (48.4%) | **266 / 349 (76.2%)** | **+97** |

*\*Note: `GameInput.cs` accounts for 403 of the remaining 712 `NoteDecompilerIssue`s (inlined interface lookup feeding delegate ctors in `SetCallbacks`). Outside `GameInput.cs`, only ~309 issues remain across 348 files. Small +/-12 NDI variance on `DG/Tweening/DOTweenModuleUnityVersion.cs` comes from pre-existing parallel `attributeanalyzer` nondeterminism.*

### Chop Chop — `UOP1.StateMachine.dll` (15 files)

| Metric | Baseline (`a64cf93`) | Candidate | Delta |
| --- | ---: | ---: | ---: |
| `NoteDecompilerIssue` | 426 | **57** | **-369 (-86.6%)** |
| `Indirect call` / `Indirect jump` | 19 / 2 | **0 / 0** | **-19 / -2 (-100%)** |
| `il_expected_mismatch` | 230 | **32** | **-198 (-86.1%)** |
| Roslyn unblocked semantic errors | 111 | **19** | **-92 (-82.9%)** |
| Roslyn clean files (sem/syn) | 7 / 15 (46.7%) | **10 / 15 (66.7%)** | **+3** |

### Comparative Baseline — Private Unity `2022.3.62f2` / IL2CPP `v31.1` (`Assembly-CSharp.dll`, 1,108 files / 684 Focus)

| Configuration & Metric | Baseline (`a64cf93`) Full / Focus | Candidate Full / Focus | Delta Full / Focus |
| --- | ---: | ---: | ---: |
| **Hinted** `NoteDecompilerIssue` | 3,578 / 1,512 | **3,108 / 1,321** | **-470 / -191** |
| **Hinted** `Not implemented: shufps` | 174 / 86 | **156 / 73** | **-18 / -13** |
| **Hinted** `discarded_out` | 71 / 42 | **46 / 29** | **-25 / -13** |
| **Hinted** `il_expected_mismatch` | 3,422 / 1,175 | **3,321 / 1,087** | **-101 / -88** |
| **Hinted** Roslyn semantic errors | 2,364 / 978 | **2,194 / 909** | **-170 / -69** |
| **Hinted** Roslyn clean files | 762 / 525 | **770 / 532** | **+8 / +7** |
| **Standalone** `NoteDecompilerIssue` | 4,849 / 2,209 | **4,367 / 2,033** | **-482 / -176** |
| **Standalone** `discarded_out` | 59 / 34 | **43 / 26** | **-16 / -8** |
| **Standalone** `il_expected_mismatch` | 5,927 / 2,913 | **5,866 / 2,825** | **-61 / -88** |

### Tradeoffs / minor metric movements noted transparently

- On the private `v31.1` baseline (Hinted, non-Focus third-party `ES3Types/*`), `il_unknown_type` increased `+20` (`343 -> 363`, Focus improved `-1`) after `InterfaceDispatchRecovery` excised 70 interface-dispatch loops (net `-470` NDI, `-296` `goto_IL`, `-170` Roslyn semantic errors).
- Stopping `FindMethodInfoTarget` from trusting stale registers surfaced 17 previously mis-resolved native helpers on the private `v31.1` baseline as honest `Method not found` (replacing false `((Dictionary<,>)null).FindEntry` calls; `null_receiver_call` fell `-22`, `find_entry` fell `-9`).

## Refactoring and verification

- Extracted shared `Cpp2IL.Core/Analysis/Il2CppRuntimeOffsets.cs` (78 lines) replacing scattered versioned `MethodInfo`/`Il2CppClass` offsets across 6 passes.
- Split 6 large modified production files into cohesive `partial` files (`InvokerRecovery` -> 3 files, `MetadataResolver.Fields` -> 4 files, `MetadataInitGuardRemover` -> 3 files, `DelegateConstructorRecovery` -> 2 files, `InterfaceDispatchRecovery` -> 2 files, `X86InstructionSet.PackedExtraction` -> 2 files).
- Split monolithic `Cpp2IL.Core.Tests/AuditBugFixesTests.cs` (1,075 lines) into 5 focused test/helper files (`SyntheticIlTestHelpers.cs`, `X86LiftingAndNumericOpsTests.cs`, `StackStructsAndFieldRecoveryTests.cs`, `SsaSimplifierAndControlFlowTests.cs`, `NewobjCallsAndHintsRecoveryTests.cs`).
- Build & tests: `dotnet build -c Release -f net10.0` (0 warnings on touched files); NUnit suite **435 / 435 passed** (8 new regression tests); `bench.py` confirmed **zero metric delta** before vs after refactoring.

## Oracle audit status (isolated verification against upstream source)

With explicit user authorization, isolated oracle subagents audited candidate output against upstream `UnityTechnologies/open-project-1` strictly for Cpp2IL silent semantic bugs:

- Pass 1 (after initial Waves 1–4): found 4 concrete Cpp2IL bugs (`Simplifier` memory aliasing, premature stack-slot DCE + `List<T>.Enumerator` forwarding, `FindMethodInfoTarget` stale-register mis-resolution, and `shufps` `.y` lane drops) — **all 4 fixed at root cause**.
- Pass 2 (post-fix): confirmed all Wave 1/2/4 fixes clean (0 new silent bugs); caught 3 `StackStructRecovery.Writes` regressions (`DropReward.OnStateEnter`, `DropReward.DropOneReward`, `ClickToPlaceHelper.OnDrawGizmos` / `CollectableItem.AnimateItem`) — fixed in Step A.
- Pass 3 (final Step A verification): **all 4 Step A regressions confirmed fixed** — `DropReward.OnStateEnter` (`CLEAN`), `CollectableItem.AnimateItem` (`CLEAN`, exact `(180f, 180f, 180f)`), `ClickToPlaceHelper.OnDrawGizmos` (vector math `CLEAN`, exact `(0.3f, 0.3f, 0.3f)`), and `DropReward.DropOneReward` (`dropGroup._drops.GetEnumerator()` restored and all 3 scatter axes exact; only pre-existing base-position `.y`/`.z` artifacts remain).

### Upstream `SamboyCoding/Cpp2IL@b5ad444` Comparison on Chop Chop (`Unity 2020.3.17f1`, IL2CPP `v27.1`)

| Assembly & Metric | Upstream `b5ad444` | Fork `a64cf93` (`--ida-hints`) | Fork `82587a2` (standalone) | Fork `82587a2` (`--ida-hints`) |
| --- | ---: | ---: | ---: | ---: |
| **`Assembly-CSharp.dll` (349 files)** | | | | |
| `NoteDecompilerIssue` *(fork reports unresolved stores)* | 9,975 | 11,187 | **734** | **712 (-92.9%)** |
| `ilspy_error` | 3 | 0 | **0** | **0 (-100%)** |
| `il_expected_mismatch` | 13,100 | 6,736 | **1,057** | **905 (-93.1%)** |
| `il_unknown_type` | 7,552 | 1,548 | **129** | **128 (-98.3%)** |
| `empty_if` | 1,776 | 0 | **2** | **2 (-99.9%)** |
| `unsafe_as` / `null_init_deref` | 47 / 44 | 0 / 0 | **0 / 0** | **0 / 0 (-100%)** |
| `discarded_out` / `ptr_deref_cast` | 40 / 21 | 23 / 2 | **2 / 2** | **2 / 2 (-95% / -90%)** |
| Roslyn unblocked semantic errors | 12,254 | 5,015 | **1,003** | **865 (-92.9%)** |
| Roslyn clean files (`0` syn/sem) | 129 / 349 (37.0%) | 169 / 349 (48.4%) | **245 / 349 (70.2%)** | **266 / 349 (76.2%)** |
| **`UOP1.StateMachine.dll` (15 files)** | | | | |
| `NoteDecompilerIssue` | 391 | 426 | **65** | **57 (-85.4%)** |
| `il_expected_mismatch` / `il_unknown_type` | 556 / 262 | 230 / 29 | **36 / 4** | **32 / 4 (-94% / -98%)** |
| `empty_if` | 40 | 0 | **0** | **0 (-100%)** |
| Roslyn unblocked semantic errors | 447 | 111 | **22** | **19 (-95.7%)** |
| Roslyn clean files (`0` syn/sem) | 7 / 15 (46.7%) | 7 / 15 (46.7%) | **9 / 15 (60.0%)** | **10 / 15 (66.7%)** |

## Conclusions and promotion

- Promoted into `vendor/cpp2il/sources` as commit `82587a2dca5acd621853f1f3fe808ab1104e2219` (`development`), pinned in `vendor/cpp2il/fetch.sh`, rebuilt `vendor/cpp2il/install/`, and regenerated `extracted/cpp2il/output/` and `extracted/decompiled-cs/output/`.
- Optional follow-up (separate task): `export_ida_hints.py` single-`jmp` thunk follow on `il2cpp_resolve_icall` (`InternalCalls::Resolve`) and inlined `SetCallbacks` interface-lookup-to-delegate recovery in `GameInput.cs`.

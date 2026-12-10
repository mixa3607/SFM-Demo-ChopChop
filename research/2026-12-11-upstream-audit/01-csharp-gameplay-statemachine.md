# Upstream Diff Audit 01: C# Gameplay, Characters & StateMachine

- **Upstream (ground truth)**: `UnityTechnologies/open-project-1@608eac98` (`UOP1_Project/Assets/Scripts/`)
- **Recovered (clean-room)**: `mixa3607/SFM-Demo-ChopChop@1d62829` (`unity-project` branch, `Assets/Scripts/`)
- **Scope**: 100% of files across `StateMachine/` (22), `Characters/` (86), `Input/` (2), `Camera/` (1), `Animation/` (1), `Effects/` (5), `Gameplay/` (3), and `Interaction/` (2).

## Executive Verdict

**Runtime gameplay fidelity is 100% semantically intact across all 110 compiled runtime files (189 / 189 runtime types matched).**

- **Zero `D3` or `D4` runtime logic defects** were found anywhere in the StateMachine engine, character locomotion/physics, combat/damage/drops, AI/NavMesh, input bindings, camera, VFX, game-state, or interaction systems.
- **Zero `D2` player-build behavioral defects** were found: every serialized field name, field default value, physics constant, threshold, clamp, coroutine yield, event subscription/unsubscription pair, and public/protected signature matches upstream (including `GameInput.cs`'s 69,881-byte `InputActionAsset.FromJson(...)` payload, which is byte-for-byte identical).
- Even upstream's own quirks are reproduced faithfully (e.g., `StateTransition.TryGetTransiton` misspelling, `GameStateSO.ResetToPreviousGameState` inverted combat-event polarity, `RoamingMovementAction` integer `Random.Range(-1, 1)` returning only `-1` or `0`, `NPCMovement` missing `OnDisable`, `Critter` not unsubscribing `OnDie` on alert-zone exit, and `AnimatorMoveSpeedAction`'s unused `(AnimatorParameterActionSO)` cast property).
- **All real Pain (`P2`) comes from two sources**:
  1. **Unity Editor authoring ergonomics (`D4` Editor-only / `P2`)**: Editor assemblies and `#if UNITY_EDITOR` blocks are absent from IL2CPP player builds, leaving `TransitionTableSO`/`StateSO` without custom editors or `StateMachineDebugger`, `PathwayConfigSO.Waypoints` hidden behind `[HideInInspector]`, and `InputReader` without Editor-mode `Cheats` activation (`D2` Editor Play Mode / `P1`).
  2. **IL2CPP compile-time inlining (`D1` / `P2` modding friction)**: `AscendAction` and `SlideAction` inline `Protagonist` physics `const`s as raw float literals, and several classes inline helper/event calls (`PlayAudio`, `UpdateGameState`, `RaiseEvent`, `ApplyHitEffect`), creating silent traps for C# modders editing constants or patching those methods.

## Coverage & Drift × Pain Summary by Subsystem

| Subsystem | Upstream Files (Runtime / Editor / Unused) | Upstream Types (Matched / Editor-Missing) | Recovered Files | Worst Runtime Drift × Pain | Worst Editor-Only Drift × Pain | Key Findings |
| --- | :---: | :---: | :---: | :---: | :---: | --- |
| `StateMachine/` | 22 (12 / 10 / 0) | 32 (20 / 12) | 13 | `D1` × `P1` | `D4` × `P2` | Core engine 100% 1:1; missing `StateMachine/Editor/` suite, `StateMachineDebugger`, and Play-Mode domain-reload hook; stripped `[CreateAssetMenu]` args. |
| `Characters/` (Core & Config) | 24 (24 / 0 / 0) | 34 (34 / 0) | 27 | `D1` × `P2` | `D4` × `P2` | `Protagonist`, `Damageable`, `Attack`, `Critter`, `HealthSO`, `NPC`, `ZoneTriggerController` 100% intact; `CritterAudio`/`NPCAudio` inline `PlayAudio`; `PathwayConfigSO.Waypoints` stuck `[HideInInspector]` without Editor tool. |
| `Characters/StateMachine/Actions/` | 34 (33 / 1 / 0) | 58 (57 / 1) | 63 | `D1` × `P2` | `D4` × `P1` | All 33 runtime actions 100% semantically intact; `AscendAction`/`SlideAction` inline `Protagonist` gravity constants; `RaiseVoidEventAction`/`ShakeCamAction` inline `RaiseEvent`; `GetHitFlashingEffectAction.OnUpdate` inlines `ApplyHitEffect`; missing `AnimatorParameterActionSOEditor`. |
| `Characters/StateMachine/Conditions/` | 28 (27 / 0 / 1) | 55 (55 / 0) | 55 | `D1` × `P1` | — | All 27 runtime conditions 100% semantically intact; `IsHoldingExtraActionConditionSO.cs` is 100% commented out in upstream; `HasHitHeadCondition` uses magic int `2` for `CollisionFlags.Above`. |
| `Input/` | 2 (2 / 0 / 0) | 9 (9 / 0) | 2 | `D1` × `P1` | `D2` × `P1` | `InputReader` & active `GameInput` 100% intact (69,881-byte JSON + 162 callbacks exact); `GameInput.cs` contains a 4,617-line `#if false` raw Cpp2IL dump; `InputReader` missing `#if UNITY_EDITOR _gameInput.Cheats.Enable()`. |
| `Camera/` | 1 (1 / 0 / 0) | 1 (1 / 0) | 1 | `D1` × `P1` | — | `CameraManager` 100% semantically intact; missing `[Range(0.5f, 3f)]` on `_speedMultiplier`. |
| `Animation/` | 1 (1 / 0 / 0) | 1 (1 / 0) | 1 | `D0` × `P0` | — | `RandomIdleAnimationBehaviour` exact 1:1. |
| `Effects/` | 5 (5 / 0 / 0) | 5 (5 / 0) | 5 | `D1` × `P1` | — | `DissolveHelper`, `PlayerEffectController`, `FireLight`, `Watermill`, `VFXUtil` 100% intact; `DissolveHelper` missing `[ContextMenu]` attributes and inlines `VFXUtil.RemapValue`. |
| `Gameplay/` | 3 (3 / 0 / 0) | 4 (4 / 0) | 4 | `D1` × `P2` | — | `GameManager`, `GameStateSO`, `SpawnSystem` 100% intact; `GameStateSO.AddAlertEnemy`/`RemoveAlertEnemy` inline `UpdateGameState`. |
| `Interaction/` | 2 (2 / 0 / 0) | 3 (3 / 0) | 3 | `D1` × `P2` | — | `Interaction` & `InteractionManager` 100% intact; `InteractionManager` inlines `RaiseEvent()` calls and uses `foreach` + `Remove` + `break` in `RemovePotentialInteraction`. |
| **Total** | **122 (110 / 11 / 1)** | **202 (189 / 13)** | **174** | **0 `D3`/`D4` runtime** | **11 Editor files** | **100% runtime type & semantic coverage.** |

### Notes on Missing & Extra Files

- **Missing runtime files**: **0**.
- **Commented-out upstream file (0 compiled types)**: `Characters/StateMachine/Conditions/IsHoldingExtraActionConditionSO.cs` (entire file is wrapped in `/* Unused. Kept for reference ... */` in upstream).
- **Missing Editor-only files (11 files, 13 types — stripped from IL2CPP player build)**:
  - `StateMachine/Debugging/StateMachineDebugger.cs` (`#if UNITY_EDITOR`)
  - `StateMachine/Editor/StateEditor.cs`, `TransitionTableEditor.cs`, `TransitionTableEditorWindow.cs`, `Templates/ScriptTemplates.cs` (`ScriptTemplates`, `DoCreateStateMachineScriptAsset`), `Utilities/AddTransitionHelper.cs` (`AddTransitionHelper`, `TransitionItemSO`), `Utilities/ContentStyle.cs`, `Utilities/InitOnlyAttributeDrawer.cs`, `Utilities/SerializedTransition.cs`, `Utilities/TransitionDisplayHelper.cs`
  - `Characters/StateMachine/Actions/Editor/AnimatorParameterActionSOEditor.cs`
- **Extra files in recovered folders**:
  - `UOP1.StateMachine/SfmReconstructionAttribute.cs` and `Assembly-CSharp/Gameplay/SfmReconstructionAttribute.cs`: clean-room reconstruction metadata attribute.
  - Files placed in different domain folders by automated folder sorting (all exist elsewhere in upstream): `AudioCuePlayAction.cs`/`AudioCueStopAction.cs`/`AudioCueFinishAction.cs` (delegates from upstream `Events/ScriptableObjects/AudioCueEventChannelSO.cs` placed under `Assembly-CSharp/StateMachine/`), `Characters/NPCMovementSwitcher.cs` (upstream `Events/`), `Interaction/InteractionSO.cs` (upstream `UI/`), and `Gameplay/FallCatcher.cs`, `EditorTeleporter.cs`, `ClickToPlaceHelper.cs`, `LightmapScaleSetter.cs`, `ReadOnlyAttribute.cs`, `PoolTester.cs`, `LocalPoolTester.cs`, `ParticlePoolSO.cs`, `ParticleFactorySO.cs` (upstream `SceneManagement/`, `EditorTools/`, `Pool/`).

---

## Detailed Findings (`D2+` and `P2+`)

### 1. Constant-Folded `Protagonist` Physics Constants in `AscendAction` & `SlideAction` — `D1` × `P2`

- **Upstream**:
  - `Characters/StateMachine/Actions/AscendActionSO.cs:33-37`
  - `Characters/StateMachine/Actions/SlideActionSO.cs:19`
- **Recovered**:
  - `Assembly-CSharp/StateMachine/AscendAction.cs:32-34`
  - `Assembly-CSharp/StateMachine/SlideAction.cs:19`
- **Impact**: IL2CPP folds `const float` values into call sites, so `AscendAction` and `SlideAction` hardcode literal floats (`0.03f`, `0.6f`, `5f`) while `Protagonist.cs` still defines `GRAVITY_MULTIPLIER`, `GRAVITY_COMEBACK_MULTIPLIER`, and `GRAVITY_DIVIDER` (and `DescendAction.cs`/`AerialMovementAction.cs` still reference them). Behavior is identical today, but a modder editing `Protagonist.GRAVITY_MULTIPLIER` will silently change falling speed (`DescendAction`) without changing jump ascent (`AscendAction`) or slope sliding (`SlideAction`).

```csharp
// Upstream: Characters/StateMachine/Actions/AscendActionSO.cs:33-37
_gravityContributionMultiplier += Protagonist.GRAVITY_COMEBACK_MULTIPLIER;
_gravityContributionMultiplier *= Protagonist.GRAVITY_DIVIDER;
_verticalMovement += Physics.gravity.y * Protagonist.GRAVITY_MULTIPLIER * _gravityContributionMultiplier * Time.deltaTime;
```
```csharp
// Recovered: Assembly-CSharp/StateMachine/AscendAction.cs:32-34
_gravityContributionMultiplier = (_gravityContributionMultiplier + 0.03f) * 0.6f;
float gravityY = Physics.gravity.y;
_verticalMovement = verticalMovement + Time.deltaTime * (gravityY * 5f * _gravityContributionMultiplier);
```

```csharp
// Upstream: Characters/StateMachine/Actions/SlideActionSO.cs:19
float speed = -Physics.gravity.y * Protagonist.GRAVITY_MULTIPLIER * .4f;

// Recovered: Assembly-CSharp/StateMachine/SlideAction.cs:19
float slideSpeed = -gravity.y * 5f * 0.4f;
```

---

### 2. Inlined Helper & Event-Channel Calls Bypassing Mod Patch Points — `D1` × `P2`

Several recovered classes inline small methods or `*.RaiseEvent(...)` wrappers directly into callers. Runtime behavior is 100% identical in an unmodified build, but Harmony/source patches targeting the central helper method will silently miss these call sites:

| Call Site (Recovered) | Upstream Call | Inlined Form (Recovered) |
| --- | --- | --- |
| `Assembly-CSharp/Audio/CritterAudio.cs:22-65` | `PlayAudio(cue, _audioConfig, transform.position)` | Directly checks `_gameState.CurrentGameState != GameState.Cutscene` and calls `_sfxEventChannel.RaisePlayEvent(...)` (5 methods) |
| `Assembly-CSharp/Audio/NPCAudio.cs:19-69` | `PlayAudio(cue, _audioConfig, transform.position)` | Same inline expansion across 4 methods (`ProtagonistAudio` keeps calling `PlayAudio`) |
| `Assembly-CSharp/Characters/GameStateSO.cs:39-61` | `UpdateGameState(GameState.Combat)` / `UpdateGameState(GameState.Gameplay)` | `AddAlertEnemy` and `RemoveAlertEnemy` inline `_onCombatStateEvent.RaiseEvent(...)` and state swap directly |
| `Assembly-CSharp/Interaction/InteractionManager.cs:57,60,77,148,152` | `_onObjectPickUp.RaiseEvent(...)`, `_onCookingStart.RaiseEvent()`, `_toggleInteractionUI.RaiseEvent(...)` | Directly invokes `*.OnEventRaised?.Invoke(...)` |
| `Assembly-CSharp/StateMachine/RaiseVoidEventAction.cs:28-32` | `_voidEvent.RaiseEvent()` | Directly invokes `if (voidEvent.OnEventRaised != null) voidEvent.OnEventRaised();` |
| `Assembly-CSharp/StateMachine/ShakeCamAction.cs:20-24` | `OriginSO.camShakeEvent.RaiseEvent()` | Directly invokes `if (camShakeEvent.OnEventRaised != null) camShakeEvent.OnEventRaised();` |
| `Assembly-CSharp/StateMachine/GetHitFlashingEffectAction.cs:42-49` | `ApplyHitEffect()` inside `OnUpdate()` | Duplicates `ApplyHitEffect()` body directly inside `OnUpdate()` |
| `Assembly-CSharp/Gameplay/DissolveHelper.cs:60` | `VFXUtil.RemapValue(normalizedDeltaTime, 0, _dissolveDuration, 0, 1)` | Inlined algebraically to `normalizedDeltaTime / _dissolveDuration` |

```csharp
// Upstream: Gameplay/GameStateSO.cs:34-42
public void AddAlertEnemy(Transform enemy)
{
    if (!_alertEnemies.Contains(enemy))
        _alertEnemies.Add(enemy);

    UpdateGameState(GameState.Combat);
}
```
```csharp
// Recovered: Assembly-CSharp/Characters/GameStateSO.cs:33-46
public void AddAlertEnemy(Transform enemy)
{
    if (!_alertEnemies.Contains(enemy))
        _alertEnemies.Add(enemy);
    if (_currentGameState == GameState.Combat)
        return;
    _onCombatStateEvent.RaiseEvent(value: true);
    _previousGameState = _currentGameState;
    _currentGameState = GameState.Combat;
}
```

---

### 3. Missing `StateMachine/Editor/` Tooling, `StateMachineDebugger`, and Play-Mode Reload Hook — `D4` (Editor-only; `D0` Runtime) × `P2`

- **Upstream**:
  - `StateMachine/Editor/*` (9 files, 11 types: `TransitionTableEditor`, `TransitionTableEditorWindow`, `StateEditor`, `ScriptTemplates`, `AddTransitionHelper`, `TransitionDisplayHelper`, `SerializedTransition`, `ContentStyle`, `InitOnlyAttributeDrawer`)
  - `StateMachine/Debugging/StateMachineDebugger.cs` (`#if UNITY_EDITOR`)
  - `StateMachine/Core/StateMachine.cs:12-16,24-45`, `StateCondition.cs:74-76`, `StateTransition.cs:49-51,64-66` (`#if UNITY_EDITOR` blocks)
- **Recovered**: Absent (compiled out of the IL2CPP player binary).
- **Impact (Unity Editor authoring)**:
  1. Authoring `TransitionTableSO` and `StateSO` assets falls back to Unity's raw default Inspector arrays (`TransitionItem[]`, `ConditionUsage[]`) rather than the visual `TransitionTableEditorWindow` / `TransitionTableEditor`.
  2. No in-Inspector `StateMachineDebugger` (`currentState` readout or per-transition console tracing).
  3. Missing `AssemblyReloadEvents.afterAssemblyReload` in `StateMachine.cs`: live script hot-reloading while in Unity Editor Play Mode will not re-run `_transitionTableSO.GetInitialState(this)`, leaving `_currentState` null until Play Mode is restarted.

```csharp
// Upstream: StateMachine/Core/StateMachine.cs:29-45 (absent in recovered UOP1.StateMachine/UOP1/StateMachine/StateMachine.cs)
#if UNITY_EDITOR
private void OnEnable()
{
    UnityEditor.AssemblyReloadEvents.afterAssemblyReload += OnAfterAssemblyReload;
}
private void OnAfterAssemblyReload()
{
    _currentState = _transitionTableSO.GetInitialState(this);
    _debugger.Awake(this);
}
private void OnDisable()
{
    UnityEditor.AssemblyReloadEvents.afterAssemblyReload -= OnAfterAssemblyReload;
}
#endif
```

---

### 4. `PathwayConfigSO.Waypoints` Trapped Behind `[HideInInspector]` Without Its Custom Editor — `D4` (Editor-only; `D0` Runtime) × `P2`

- **Upstream**: `Characters/Config/PathwayConfigSO.cs:14-54`
- **Recovered**: `Assembly-CSharp/Characters/PathwayConfigSO.cs:10-11`
- **Impact (Unity Editor authoring)**: Upstream hides `Waypoints` with `[HideInInspector]` because a dedicated custom Editor renders and edits waypoints visually using the `#if UNITY_EDITOR` visualization fields (`_lineColor`, `_probeRadius`, `DisplayProbes`, etc.). In the recovered project, the runtime `[HideInInspector]` attribute survived while the Editor tooling was stripped, making NPC patrol waypoints invisible in the standard Unity Inspector (requiring Debug Inspector mode or removing `[HideInInspector]` to edit).

```csharp
// Upstream: Characters/Config/PathwayConfigSO.cs:14-21
[HideInInspector]
public List<WaypointData> Waypoints;
#if UNITY_EDITOR
[SerializeField] private Color _lineColor = Color.black;
// ... 9 more Editor-only fields & properties ...
#endif
```
```csharp
// Recovered: Assembly-CSharp/Characters/PathwayConfigSO.cs:10-11
[HideInInspector]
public List<WaypointData> Waypoints;
```

---

### 5. `InputReader.OnEnable()` Omits `#if UNITY_EDITOR` Cheat Map Activation — `D2` (Editor Play Mode; `D0` Player Build) × `P1`

- **Upstream**: `Input/InputReader.cs:63-65`
- **Recovered**: `Assembly-CSharp/Input/InputReader.cs:117-127`
- **Impact**: `_gameInput.Cheats.SetCallbacks(this)` is still wired, but `_gameInput.Cheats.Enable()` was inside `#if UNITY_EDITOR` and stripped from the player binary. In Unity Editor Play Mode, the cheat menu hotkey will not fire `CheatMenuEvent` unless `_gameInput.Cheats.Enable()` is restored.

```csharp
// Upstream: Input/InputReader.cs:63-65
#if UNITY_EDITOR
    _gameInput.Cheats.Enable();
#endif
```

---

## Notable `D1` × `P1` / `P0` Cosmetic & Structural Findings

1. **4,617-line `#if false` raw Cpp2IL dump inside `Assembly-CSharp/Input/GameInput.cs:618-5234` (`D1` × `P1`)**:
   - The active code (`L1-617` and `L5235-5302`) is 100% semantically identical to upstream (all 4 action maps, 27 actions, 162 callback `+=`/`-=` bindings, `Dispose()`, and the 69,881-byte `FromJson` string match exactly). However, lines 618–5234 contain a dead `#if false` Cpp2IL dump (`unsafe_Disabled`, `Cpp2ILInjected_Disabled`, `CallConstructor_Disabled`) that bloats the file from 2,208 to 5,302 lines and pollutes text/symbol search. This is the only file out of all 174 recovered files with leftover `#if false` / `_Disabled` code.
2. **All 67 `[CreateAssetMenu(...)]` attributes stripped to bare `[CreateAssetMenu]` (`D1` × `P1`)**:
   - Every creatable `ScriptableObject` across `StateMachine/`, `Characters/`, and `Input/` lost its `fileName` and `menuName` arguments (e.g., `"State Machines/Actions/Ascend"` -> flat root `Assets > Create > AscendActionSO`). Zero runtime impact; mild Unity Editor menu clutter.
3. **Stripped Inspector / metadata attributes (`D1` × `P1`)**:
   - `[Range(0.5f, 3f)]` missing on `CameraManager._speedMultiplier` (`Assembly-CSharp/Camera/CameraManager.cs:22`).
   - `[Range(0.1f, 100f)]` missing on `AerialMovementActionSO._speed` & `_acceleration` (`Assembly-CSharp/StateMachine/AerialMovementActionSO.cs:12,16`).
   - `[ContextMenu("Trigger Dissolve")]` & `[ContextMenu("Reset Dissolve")]` missing on `DissolveHelper` (`Assembly-CSharp/Gameplay/DissolveHelper.cs:23,34`).
   - `[FormerlySerializedAs("_currentGameState")]` & `[FormerlySerializedAs("gameStateManager")]` missing on `IsInSpecificGameStateSO` (`Assembly-CSharp/StateMachine/IsInSpecificGameStateSO.cs:11,14`) — harmless unless loading legacy pre-rename assets.
   - `[AttributeUsage(AttributeTargets.Field)]` missing on `InitOnlyAttribute` (`UOP1.StateMachine/UOP1/StateMachine/InitOnlyAttribute.cs:6`).
   - `[Header(...)]` and `[Tooltip(...)]` attributes stripped across all scripts (replaced by clear XML `<summary>` comments in recovered code).
   - Missing `Characters/StateMachine/Actions/Editor/AnimatorParameterActionSOEditor.cs` (`D4` Editor-only × `P1`): Inspector shows `boolValue`, `intValue`, and `floatValue` simultaneously instead of filtering by `parameterType`.
4. **Lowered Unity math & decompiler idioms (`D1` × `P0–P1`)**:
   - `RotateAction.cs:42-59` (`Notes = 1`): `Mathf.SmoothDampAngle` lowered to inline `DeltaAngle`/`Repeat` (`57.29578f`, `Mathf.Floor`, `360f`, `180f`) + `Mathf.SmoothDamp(..., Time.deltaTime)` — mathematically identical.
   - `HasHitHeadCondition.cs:27`: `(int)_characterController.collisionFlags == 2` instead of `CollisionFlags.Above` (identical value `2`).
   - `InteractionManager.cs:131-138`: `RemovePotentialInteraction` uses `foreach` + `_potentialInteractions.Remove(interaction); break;` instead of `LinkedListNode` iteration (safe only because of the immediate `break`; `O(N)` second lookup).
   - `GetHitFlashingEffectAction.cs:73-106`, `Protagonist.cs:109-143`, `PlayLandParticlesAction.cs:44-52`, `AerialMovementAction.cs:43-74`, `MovingCritterAttackController.cs:28-52`: lowered `Color.Lerp`, `Mathf.Clamp01`, `Mathf.Lerp`, `Mathf.InverseLerp`, `Mathf.Sign`, and component-wise `Vector3` math — all verified algebraically equivalent.
   - `HasReachedWaypoint.cs:28`: `if (_agent.stoppingDistance < remainingDistance) return false;` vs upstream `remainingDistance <= stoppingDistance` — identical for all finite/`+Infinity` values (diverges only on `NaN`, which `NavMeshAgent.remainingDistance` does not produce).
   - `IsTargetDeadCondition.cs:19`: adds defensive `_critterScript != null` guard (strictly safer than upstream).
   - `TimeElapsedRandomCondition.cs:14-25` (`Notes = 1`) and `HorizontalMoveAction.cs:11-26`: verbose explicit `InvalidCastException` checks in `_originSO` getter.
   - Multi-class files split 1-type-per-file (`110` runtime files -> `174` recovered files) and flattened folder placement (zero runtime impact in Unity).

---

## Verification Checklist of Audited Gameplay-Critical Systems

- **Core `UOP1.StateMachine`**: `StateMachine`, `State`, `StateAction`, `Condition`, `StateCondition`, `StateTransition` (`ShouldTransition` AND/OR short-circuit groups), `TransitionTableSO` (`GetInitialState`, `ProcessConditionUsages`), `StateSO`, `StateActionSO`, `StateConditionSO`, `DescriptionSMActionBaseSO`, `IStateComponent`, `InitOnlyAttribute` — **all verified 100% semantically 1:1**.
- **Protagonist & Physics**: `Protagonist` (camera-relative XZ projection, zero-input forward bias `+0.01f`, run/attack speed overrides `1f`/`0.05f`, `Lerp(..., dt * 4f)`, all 6 physics `const`s), `HorizontalMoveAction`, `AscendAction`, `DescendAction`, `AerialMovementAction` (including air resistance sign-crossing snap-to-zero), `ApplyMovementVectorAction`, `RotateAction`, `GroundGravityAction`, `SlideAction`, `StopMovement`, `ClearInputCache_OnEnter`, `IsHoldingJumpCondition`, `IsMovingCondition`, `IsActuallyMovingCondition`, `IsCharacterControllerGroundedCondition`, `HasHitHeadCondition`, `IsSlidingCondition` — **all verified 100% semantically 1:1**.
- **Combat, Health, Drops & Critters**: `Damageable` (private `HealthSO` creation, `ReceiveAnAttack`, `Kill`, `Revive`, `Cure`), `HealthSO`, `Attack` (friendly-fire tag check, `!GetHit` guard), `Attacker`, `Critter`, `MovingCritterAttackController`, `ZoneTriggerController`, `DropReward` (special drop + ordered group cascade + roulette + circular scatter), `SpecialDroppableRewardConfigSO`, `GetHitFlashingEffectAction`, `ResetGetHitState`, `ResetHealth`, `DestroyEntity`, `ChasingTargetAction`, `CritterFaceProtagonist`, `PlayerIsInZone`, `IsEntityGettingHit`, `IsDeadCondition`, `IsTargetDeadCondition`, `IsAttackReloadedCondition` — **all verified 100% semantically 1:1**.
- **NPCs, Dialogue & Interactions**: `NPC`, `NPCMovement`, `NPCMoveToNextDestination`, `PathwayMovementAction`, `RoamingMovementAction`, `NPCFaceProtagonist`, `StopAgent`, `HasReachedWaypoint`, `NPCMovementStopCondition`, `IsNPCIdleCondition`, `IsNPCWalkingCondition`, `IsNPCTalkingCondition`, `IsNPCDialogueCondition`, `IsDialogueActiveCondition`, `IsANewLineDisplayedCondition`, `IsNPCSayingTheLineCondition`, `InteractionManager`, `Interaction`, `IsPickingUpCondition` — **all verified 100% semantically 1:1**.
- **Input, Camera, GameState, Spawning & Effects**: `InputReader`, `GameInput`, `CameraManager`, `GameManager`, `GameStateSO`, `SpawnSystem`, `PlayerEffectController`, `DissolveHelper`, `FireLight`, `Watermill`, `VFXUtil`, `RandomIdleAnimationBehaviour`, `ChangeGameStateAction`, `IsInSpecificGameStateCondition`, `TimeElapsedCondition`, `TimeElapsedRandomCondition`, `AlwaysFalseCondition`, `HasReceivedEventCondition`, `RaiseVoidEventAction`, `ShakeCamAction`, `AnimatorParameterAction`, `AnimatorMoveSpeedAction`, `PlayAudioCueAction`, `ControlWalkingParticlesAction`, `PlayJumpParticlesAction`, `PlayLandParticlesAction`, `PlayLiftoffJumpParticlesAction` — **all verified 100% semantically 1:1**.

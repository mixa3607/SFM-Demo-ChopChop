# Sfm.Mods.ChefFu

Code-only gameplay mod for *Chop Chop* (BepInEx 6 IL2CPP) that upgrades Hamlet's parkour movement, adds character-action combat feel, and provides an optional live `UOP1.StateMachine` HUD. All settings bind to BepInEx `ConfigEntry` values and react immediately on hot-reload via `Sfm.Mods.ConfigReloader`.

## Controls

| Action | Default Binding | Config Key |
| --- | --- | --- |
| Forward Dash (ground & air) | `LeftShift` | `[Parkour] DashKey` |
| Extra Air Jump | Standard Jump input while airborne | `[Parkour] ExtraAirJumps` |
| Toggle StateMachine HUD | `F8` | `[StateMachineHud] StateMachineHudKey` |

Hotkeys are read via `BepInEx.UnityInput.Current` (compatible with Unity's New Input System, `activeInputHandler: 1`).

## Features & Configuration

Configuration file: `BepInEx/config/mixa3607.sfm.cheffu.cfg`.

### `[General]`
- `Enabled` (`true`): Master switch. Disabling immediately restores cached vanilla ScriptableObject tuning values, cancels active dash/hitstop, and returns combat damage to vanilla.

### `[Parkour]`
- `MoveSpeedMultiplier` (`1.35`, range `0.5..4.0`): Live-scales `HorizontalMoveActionSO.speed` and `AerialMovementActionSO._speed` relative to cached vanilla defaults.
- `JumpForceMultiplier` (`1.2`, range `0.5..3.0`): Live-scales `AscendActionSO.initialJumpForce` relative to cached vanilla defaults.
- `ExtraAirJumps` (`2`, range `0..5`): Enables mid-air multi-jumping when Jump is pressed while airborne, replaying jump particles and liftoff SFX and resetting upward velocity smoothly.
- `AttackWhileMoving` (`true`): Removes the `0.05` movement speed cap while attacking in `Protagonist.RecalculateMovement`.
- `DashEnabled` (`true`), `DashKey` (`LeftShift`), `DashSpeed` (`18.0`), `DashDuration` (`0.18`), `DashCooldown` (`0.65`): Bursts Hamlet horizontally along `movementInput` (or `transform.forward`), zeroes gravity for the dash duration, plays slash particles, and works both on the ground and mid-air.

### `[Combat]`
- `DamageMultiplier` (`2`, range `1..20`): Multiplies Hamlet's outgoing melee damage against enemies without affecting enemy damage dealt to Hamlet.
- `GodMode` (`false`): Blocks enemy damage to Hamlet's `Damageable` (while still allowing `FallCatcher` respawn kills).
- `HitstopMs` (`45`, range `0..200`): Brief `0.05` time-scale hit-freeze on player melee hits, restored via unscaled time without interfering with game pause (`Time.timeScale == 0`).
- `CameraShakeForce` (`0.35`, range `0..2.0`): Triggers `CameraManager.impulseSource.GenerateImpulse(force)` on melee hits, falling back silently if unavailable.
- `ShowComboHud` (`true`): Draws a mid-right combo rank banner (`D`, `C`, `B`, `A`, `S`, `MICHELIN STAR!`) with a `4.0s` decay timer and world-projected floating damage numbers (`-2`, `-4!`).

### `[StateMachineHud]`
- `ShowStateMachineHud` (`false`): Toggles the bottom-left StateMachine & physics inspector card (current player state, grounded/airborne, horizontal/vertical velocity, jump/attack input flags, remaining air jumps, dash cooldown bar, and active multiplier summary).
- `StateMachineHudKey` (`F8`): Live hotkey that updates `ShowStateMachineHud`.
- `ShowNpcStates` (`true`): Draws world-projected state tags above nearby critters and NPCs (`UOP1.StateMachine.StateMachine` within `28m` of the camera) while the StateMachine HUD is open.

## Build & Publish

```sh
dotnet build mods/mixa3607--SfmMods/src/Mods.ChefFu/Sfm.Mods.ChefFu/Sfm.Mods.ChefFu.csproj -c Release
dotnet publish mods/mixa3607--SfmMods/src/Mods.ChefFu/Sfm.Mods.ChefFu/Sfm.Mods.ChefFu.csproj -c Release
```

Published layer output is written to `Sfm.Mods.ChefFu/bin/publish/BepInEx/plugins/Sfm.Mods.ChefFu/` (declared by `layer.yaml` as `sfm-mods-cheffu`).

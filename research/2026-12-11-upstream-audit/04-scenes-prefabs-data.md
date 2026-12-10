# Upstream Diff Audit 04 — Scenes, Prefabs, ScriptableObjects, Timelines, Addressables & Localization

## Executive Summary

A programmatic, 100%-coverage YAML and metadata audit comparing the clean-room recovered Unity project (`mixa3607--SFM-Demo-ChopChop/Assets/`) against the original upstream source (`UnityTechnologies--open-project-1/UOP1_Project/Assets/`, HEAD `608eac98`) reveals **near-100% runtime data fidelity across all six non-code data domains**, with **zero blocker (`P4`) or broken-gameplay (`P3`) regressions**.

Every apparent missing-script or null-reference defect discovered in our recovered scenes, prefabs, and ScriptableObjects traces back to either (a) an asset already broken in upstream itself (`InteractionItem.prefab`, `GenericOink.asset`, `HeadToCentre.asset`, `Lemonade.asset`, `EliteRewards.asset`) or (b) WIP/editor-only assets explicitly excluded from the shipping build (`ExcludedFromBuild` Addressables group, `EditorColdStartup`, `EditorTeleporter`, `ProBuilderMesh`, `#if UNITY_EDITOR` gizmo/sync metadata). The two most actionable post-recovery authoring drifts are **Addressables `BundleMode` regression** (`PackSeparately` -> `PackTogether` on 5 scene/music groups) and **missing editor-only `StringTableCollection` wrappers** (preventing Unity's Localization Tables Editor UI from editing the otherwise byte-identical string tables directly).

| Area | Scope (Upstream vs. Ours) | Drift | Pain | Key Finding |
|---|---|---:|---:|---|
| **1. Scenes** | 50 total (15 shipped) vs. 15 | **D1** | **P1** | 15/15 shipped scenes recovered; **0 null / 0 unresolved scripts**; 100% runtime `MonoBehaviour` parity on expanded key scenes; all 3,795 `PrefabInstance`s flattened. |
| **2. Prefabs** | 483 total (106 shipped) vs. 134 | **D1** | **P1–P2** | 106/106 matched prefabs preserve colliders, layers, tags, transforms, and full IK rigs (`RigBuilder`, `TwoBoneIKConstraint`, `MultiAimConstraint`). 100% variant/nested flattening (2,600 -> 0 `PrefabInstance`s). 1 null script (`InteractionItem.prefab`) is upstream-inherited (`D0`). |
| **3. ScriptableObjects** | 489 vs. 531 (`ScriptableObjects/` + `Audio/`) | **D1–D2** | **P1** | 481/481 shipped SOs matched with **0 new null-reference regressions** (`TransitionTableSO` 7/7, `StateSO` 44/44, `AudioCueSO` 42/42, `DialogueDataSO` 42/42, `ItemSO` 23/23). 47 exact-clone `_0.._4` bundle duplicates under `Runtime/`; `#if UNITY_EDITOR` gizmo/sync fields stripped. |
| **4. Timelines / Cutscenes** | 12 `.playable` + 6 `.signal` vs. 20 `.playable` + 182 `Tracks/*.asset` | **D1** | **P1** | 10/10 shipped timelines, 6/6 signals, 34/34 `DialogueClip`s, and 100% of reachable tracks/clips/markers recovered identically (including `SweetDishCutscene` 47/47 tracks, 108/108 clips and `BeachCandyCutscene` 18/18 tracks, 2/2 signals via externalized `Tracks/*.asset` sub-assets). 10 duplicate `_0.._3` `.playable` copies. |
| **5. Addressables** | 18 groups / 88 entries (893 expanded) vs. 17 groups / 878 entries | **D2** | **P1–P2** | **878/878** exact runtime leaf asset parity and **32/32** label assignment parity. **Real drift**: 5 scene/music groups regressed `BundleMode` from `PackSeparately` (1) to `PackTogether` (0); 10 group names lowercased; localization `m_BundleNaming` changed `NoHash` (1) -> `AppendHash` (0). |
| **6. Localization & Text** | 3 locales / 9 tables / 495 strings vs. identical | **D1–D2** | **P1** | **495/495 (100.0%)** translated entries (`377 en`, `90 fr`, `28 it`), **349/349** `SharedTableData` keys/IDs, and `ContributorsList` (102 B) match character-for-character. 9 editor-only `StringTableCollection` wrappers + `GoogleSheetService_ChopChop.asset` absent. |

---

## 1. Scenes (`Assets/Scenes/`)

**Grade: `D1` (Structural Flattening) × `P1` (Mild Authoring Annoyance)**

### Scene Inventory & Build Settings
Both projects declare identical `ProjectSettings/EditorBuildSettings.asset` containing only `Assets/Scenes/Initialization.unity` (`enabled: 1`); all other scenes load via Addressables.

- **Upstream total**: `50` `.unity` scenes:
  - **15 shipped / Addressables-included scenes** (100% present in Ours): `Initialization`, `PersistentManagers`, `Gameplay`, `MainMenu`, 10 `Locations/*` (`Beach`, `Beach_Night`, `Field_Farms`, `Field_Hill`, `Forest`, `Mountain_Cave`, `Mountain_Path`, `Town_Inner`, `Town_Market`, `Town_Upper`), and `WIP/TestingGround`.
  - **35 non-shipping upstream scenes** (absent from player build, expected): `Whiteboxing/` (20), `WIP/` (8: `ArtShowcase`, `IslandMaster`, `NightGround`, `Settings System`, `SunsetGround`, `TestingGround_Questline`, `TestingGround_Small`, `UI Integration`), `Examples/` (5: `AudioExample`, `CutsceneExample`, `Cutscenes`, `InventoryScene`, `LocalizationTest`), `Locations/_EmptyLocation.unity` (1), and `Scripts/Pool/Example/Assets/Example.unity` (1).

### Per-Scene Quantitative Comparison (All 15 Shipped Scenes)

In upstream, scenes instantiate environment chunks, characters, UI, and cutscenes via `PrefabInstance` (`classID: 1001`). In the compiled build, Unity flattens all `PrefabInstance`s into plain scene GameObjects. Across all 15 recovered scenes, **null scripts = 0** and **unresolved script GUIDs = 0**.

| Scene | Up Direct GOs | Up Root GOs | Up PrefabInstances | Up Direct MBs | Our GOs | Our Root GOs | Our PrefabInstances | Our MBs | Our Null / Unresolved |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| `Initialization.unity` | 1 | 1 | 0 | 1 | 1 | 1 | 0 | 1 | 0 / 0 |
| `PersistentManagers.unity` | 11 | 6 | 1 | 12 | 12 | 7 | 0 | 14 | 0 / 0 |
| `MainMenu.unity` | 23 | 14 | 70 | 3 | 1,232 | 18 | 0 | 287 | 0 / 0 |
| `Gameplay.unity` | 0 | 0 | 6 | 0 | 492 | 5 | 0 | 684 | 0 / 0 |
| `Beach.unity` | 10 | 10 | 682 | 1 | 1,908 | 26 | 0 | 140 | 0 / 0 |
| `Beach_Night.unity` | 17 | 11 | 681 | 7 | 1,522 | 20 | 0 | 76 | 0 / 0 |
| `Field_Farms.unity` | 13 | 13 | 120 | 0 | 2,145 | 29 | 0 | 180 | 0 / 0 |
| `Field_Hill.unity` | 15 | 11 | 316 | 0 | 1,240 | 26 | 0 | 105 | 0 / 0 |
| `Forest.unity` | 14 | 9 | 35 | 0 | 717 | 21 | 0 | 50 | 0 / 0 |
| `Mountain_Cave.unity` | 15 | 11 | 169 | 4 | 506 | 22 | 0 | 84 | 0 / 0 |
| `Mountain_Path.unity` | 10 | 10 | 36 | 0 | 293 | 19 | 0 | 50 | 0 / 0 |
| `Town_Inner.unity` | 18 | 13 | 46 | 9 | 524 | 28 | 0 | 65 | 0 / 0 |
| `Town_Market.unity` | 19 | 17 | 157 | 0 | 2,906 | 27 | 0 | 337 | 0 / 0 |
| `Town_Upper.unity` | 14 | 13 | 76 | 0 | 3,617 | 24 | 0 | 406 | 0 / 0 |
| `TestingGround.unity` | 14 | 12 | 720 | 4 | 2,327 | 45 | 0 | 248 | 0 / 0 |
| **Total (15 scenes)** | **194** | **141** | **3,115** | **41** | **19,442** | **318** | **0** | **2,727** | **0 / 0** |

### Expanded Upstream vs. Ours Verification on Key Scenes
Recursively expanding upstream `PrefabInstance` hierarchies proves **100% runtime `MonoBehaviour` parity** on key manager and gameplay scenes; every single delta is a Unity build-time strip:

- **`Initialization.unity`**: Upstream `1 GO / 1 MB` vs. Ours `1 GO / 1 MB` — **0 diffs** (`InitializationLoader`).
- **`PersistentManagers.unity`**: Upstream expanded `12 GOs / 14 MBs` vs. Ours `12 GOs / 14 MBs` — **0 diffs** (`SceneLoader`, `AudioManager`, `SaveSystem`, `FadeController`, `SettingsSystem`, etc.).
- **`MainMenu.unity`**: Upstream expanded `329 MBs` vs. Ours `287 MBs` (`-42`) — **100% explained** by `EditorColdStartup` (`1 -> 0`) and `ProBuilderMesh` (`41 -> 0`, baked to static `MeshFilter`s at build time). Zero gameplay script diffs.
- **`Gameplay.unity`**: Upstream expanded `515 GOs / 739 MBs` vs. Ours `492 GOs / 684 MBs` (`-55 MBs`) — **100% explained** by Unity stripping the `EditorOnly`-tagged `EditorTeleporter` debug UI prefab (`EditorTeleporter`: `1->0`, `LocationTeleporterButton`: `10->0`, `LayoutElement`: `10->0`, `Button`: `37->27`, `Image`: `273->263`, `TextMeshProUGUI`: `109->99`, `CanvasScaler`/`GraphicRaycaster`/`ContentSizeFitter`/`VerticalLayoutGroup`: `-1` each).
- **`Beach.unity`**: Upstream raw expansion vs. Ours differs only by `EditorColdStartup` (`1 -> 0`), `ProBuilderMesh` (`4 -> 0`), and `15` components (`Attacker`, `Damageable`, `InteractionManager`, `Protagonist`, `StateMachine` × 3) that were explicitly removed in upstream via `m_RemovedComponents` on the 3 cutscene stand-in `PigChef` `PrefabInstance`s inside `BeachCandyCutscene.prefab` (×2) and `BeachIntroCutscene.prefab` (×1).
- **`Town_Inner.unity`**: Upstream expanded `96 MBs` vs. Ours `65 MBs` (`-31`) — **100% explained** by `EditorColdStartup` (`1 -> 0`) and `ProBuilderMesh` (`30 -> 0`).

---

## 2. Prefabs (`Assets/Prefabs/`)

**Grade: `D1` (Flattening; `D0` on Runtime Values) × `P1–P2` (Variant/Nested Flattening Pain)**

### Inventory & Flattening Quantification

| Metric | Upstream (All `Assets/`) | Upstream (`Assets/Prefabs/`) | Ours (All `Assets/`) |
|---|---:|---:|---:|
| Total `.prefab` files | 483 | 449 | 134 (`126 Prefabs`, `6 Mods`, `2 Resources`) |
| Plain prefabs (no variant, no nested) | 87 | 73 | 134 |
| **Prefab Variants** (`m_TransformParent: 0` PI) | **253** | **248** | **0** |
| **Prefabs with Nested Prefabs** | **191** | **176** | **0** |
| Both Variant + Nested | 48 | 48 | 0 |
| Total `PrefabInstance` links | **2,600** | **1,907** | **0** |
| Matched basenames (Ours vs. Upstream) | — | — | **106** (45 were Variants, 53 had Nested PIs) |
| Null / Unresolved `MonoBehaviour` scripts | 1 (`InteractionItem.prefab`) | 1 | 1 (`InteractionItem.prefab`) / 0 |

- **Why 374 upstream prefabs are absent as standalone `.prefab` files**: Static environment, scene-chunk, and decorative prefabs (`_SceneChunks`: 108, `Food`: 68, `Nature`: 50, `Whiteboxing`: 27, `Props`: 20, `Accessories`: 19, `Tableware`: 16, `TownStructures`: 16, `Items`: 10, `Cutscenes`: 9, `Prototyping`: 8, `_Compositions`: 6, `Furniture`: 5, `Lights`: 4, `EditorTools`: 3, `Art/*`: 4, `WIP`: 2, `Unique`: 1, `Shaders/Unused`: 1) are baked directly into scene hierarchies at player build time and never registered in Addressables. Only prefabs referenced via Addressables (`SharedPrefabs`: 94) or runtime prefab fields survive as standalone prefabs.
- **28 Ours-only prefabs**: `22` Unity SRP Core `DebugUI *.prefab` (`Assets/Prefabs/UI/...` and `Assets/Resources/DebugUI*.prefab`) shipped in the player build + `6` custom mod prefabs under `Assets/Mods/` (`Hat_FlamingPepperCrown`, `Hat_GoldenToque`, `Pickup_WardrobeGlow`, `Vfx_ChefClangBurst`, `Weapon_CastIronPan`, `Weapon_GoldenCleaver`).
- **Single Null Script (`InteractionItem.prefab`) — Upstream-Inherited (`D0`/`P0`)**: `Assets/Prefabs/UI/GameplayScene/InteractionItem.prefab` has 1 `<NULL_SCRIPT>` `MonoBehaviour` in Ours. In Upstream, that exact same component is already `<UNRESOLVED:349da538f36aa4586bea2dabc1823587:11500000>` (a deleted script with orphaned fields `_interactionName`, `buttonPromptSetter`).

### Deep Check of Critical Gameplay Prefabs

Note on upstream naming: the three critter archetypes are named **`Gluecose`** (SlimeCritter), **`Groen`** -> **`PlantCritter`** (PlantCritter), and **`Klipper`** -> **`Klipper_TerraRequest`** -> **`MountainRockCritter Variant`** (RockCritter). `CookingPot` (`PotOverFire.prefab`) is a static scene prop baked into 6 location scenes (`Beach`, `Beach_Night`, `Field_Farms`, `Forest`, `Town_Upper` ×1 each; `Town_Market` ×3), not a standalone Addressables prefab.

| Prefab | Upstream Architecture | Ours Flattened | Transforms / Layer / Tag | Colliders / Physics / NavMesh / Animator | IK Rigging & Gameplay `MonoBehaviour`s | Status |
|---|---|---|---|---|---|---|
| **`PigChef.prefab`** | Base + 11 nested PIs (`PigChef_Idle.fbx`, `PhoenixChick`, `WalkingCane`, `Knife`, `Lantern`, `Pouch`, 5 VFX) | 158 GOs, 0 PIs | Layer `9`, Tag `Player`, scale `(1,1,1)` | 2× `CapsuleCollider` (`r=0.3 h=1.3` trigger; `r=0.0914 h=1.135`), 1× `BoxCollider` trigger, 1× `CharacterController` (`h=1.3 r=0.3 slope=50 step=0.15`), 2× `Rigidbody`, 2× `Animator` (`PigChef.controller`, `PhoenixChick.controller`) — **exact match** | `RigBuilder` (`m_RigLayers`: 2 active rigs), 2× `Rig` (`w=1`), `MultiAimConstraint` (`w=1`), `MultiParentConstraint` (`w=0`), 2× `TwoBoneIKConstraint` (RightArm->RightForeArm->RightHand `w=1`, LeftArm->LeftForeArm->LeftHand `w=0`, `posW/rotW/hintW=1`). All 17 gameplay MBs + `FireLight` from nested `Lantern` intact. (`RigBuilder.m_Effectors` editor gizmo list stripped.) | **D1 / P1** |
| **`Gluecose.prefab`** *(SlimeCritter)* | Base + nested `TriggerZone` ×2 | Flattened | Tag `Critter` | Exact match | All 8 direct MBs (`StateMachine`, `Critter`, `MovingCritterAttackController`, `Attacker`, `Damageable`, `NPCMovement`, `CritterAudio`, `Attack`) + 2 flattened `ZoneTriggerController` | **D1 / P1** |
| **`PlantCritter.prefab`** *(Variant of `Groen`)* | Variant of `Groen.prefab` | 34 GOs, 0 PIs | Layer `0`, Tag `Critter`, scale `(1,1,1)` | 2× `CapsuleCollider`, 1× `BoxCollider` trigger, 2× `SphereCollider` triggers (`r=7`, `r=1.5`), `Animator` (`PlantCritter_1.controller`) | `StateMachine`, `Critter`, `Attacker`, `Damageable`, `CritterAudio`, `BoneRenderer`, `Attack`, 2× `ZoneTriggerController` | **D1 / P1** |
| **`MountainRockCritter Variant.prefab`** *(Variant of `Klipper_TerraRequest` -> `Klipper`)* | 2-level Variant chain | 22 GOs, 0 PIs | Layer `0`, Tag `Critter`, scale `(1,1,1)` | 5× `SphereCollider` (`r=0.4, 0.35, 0.45, 5, 1.5`), `NavMeshAgent` (`r=0.5 h=2 speed=0.8 angSpeed=240`), `Animator` (`RockCritter_2.overrideController`, `rootMotion=1`) | `NPCMovement`, `Damageable`, `Attacker`, `Critter`, `StateMachine`, `MovingCritterAttackController`, `CritterAudio`, `Attack`, 2× `ZoneTriggerController` | **D1 / P1** |
| **`BardHare.prefab`** | Base + 3 nested PIs (`BardHare_idle.fbx`, `Sitar`, `DialogueShot`) | 94 GOs, 0 PIs | Layer `0`, Tag `NPC`, scale `(1,1,1)` | `BoxCollider` (`c=(0,0.57,0) s=(1,1,1)`), `Animator` (`BardHare_3.controller`) | `RigBuilder` (`m_RigLayers`: 1 active rig), `Rig` (`w=1`), 2× `TwoBoneIKConstraint` (`LeftUpLeg->LeftLeg->LeftHeel`, `RightUpLeg->RightLeg->RightHeel`, `w=0`, `posW/rotW/hintW=1`), `NPC`, `StepController`, `NPCAudio`, `BoneRenderer`, `StateMachine`, flattened Cinemachine `DialogueShot` | **D1 / P1** |
| **`Collectable_GoldenEgg.prefab`** | Variant of `Collectable_Item` + nested `RockCritter_GoldenEgg` | 6 GOs, 0 PIs | Layer `0`, Tag `Pickable`, pos `(0,0,0)` | `SphereCollider` trigger (`c=(0,0.75,0) r=0.5`), 3× `MeshFilter`/`MeshRenderer`, 1× `Light` | `CollectableItem` (1) — exact match (`Collectable_RockCritterEgg` & `Collectable_SlimeCritterEgg` likewise exact) | **D1 / P1** |
| **`Canvas-Gameplay.prefab` & `InventoryScreen.prefab`** | `InventoryScreen` has 10 nested PIs (`InventoryTab` ×3, `LineInventoryItem` ×4 -> `InventoryItem` ×16, `ActionButton`, `Inventory Inspector`, `Button`) | `InventoryScreen`: 276 GOs; `Canvas-Gameplay`: full flattened UI | Layer `5` (`UI`), scale `(1,1,1)` | `CanvasRenderer` (271 on `InventoryScreen`), `CanvasScaler`, `GraphicRaycaster` | All UI managers (`UIManager`, `UIInventory`, `UIInventoryTabs`, `UIInventoryItem` ×16, `UIInventoryInspector`, `UIDialogueManager`, `UIHealthBarManager`, `UISettingsController`, `UIPause`, `UIPopup`, `LocalizeStringEvent` ×70, `LocalizeSpriteEvent` ×17) intact. Editing a single `InventoryItem` now requires editing all 16 flattened copies (`P2`). | **D1 / P2** |

---

## 3. ScriptableObjects (`Assets/ScriptableObjects/` & `Assets/Audio/`)

**Grade: `D1–D2` × `P1` (Mild Authoring Friction)**

### Coverage by Script Type
Scanning all `.asset` files under `Assets/ScriptableObjects/` and `Assets/Audio/`: **Upstream = 489 SOs**, **Ours = 531 SOs**, yielding **481 exact `(script, filename)` matched pairs**.

| Script Type | Upstream | Ours | Field Parity Notes |
|---|---:|---:|---|
| `TransitionTableSO` | 7 | 7 | **7/7 exact match (0 diffs)** |
| `StateSO` | 44 | 44 | **44/44 exact match (0 diffs)** |
| `AnimatorParameterActionSO` | 30 | 30 | **30/30 exact match (0 diffs)** |
| `AudioCueSO` | 42 | 42 | **42/42 semantic match** (only `.wav` -> `.ogg` clip extension diff) |
| `AudioConfigurationSO` | 6 | 6 | **6/6 exact match (0 diffs)** |
| `DialogueDataSO` | 42 | 42 | **42/42 runtime parity** (see schema/auto-sync note below) |
| `ActorSO` | 8 | 8 | **8/8 exact match** (only regenerated `SharedTableData` GUIDs; `m_KeyId` 100% identical) |
| `ItemSO` | 23 | 23 | **23/23 runtime parity** (only regenerated `_guid`/table GUID + `.png` -> `.asset` Sprite + upstream stale YAML; 1 upstream-broken sprite in `Lemonade.asset`) |
| `ItemRecipeSO` | 7 | 7 | **7/7 runtime parity** (only regenerated `_guid`/table GUID + Sprite ref) |
| `InventorySO` / `InventoryTabSO` / `ItemTypeSO` | 2 / 3 / 5 | 2 / 3 / 5 | **10/10 runtime parity** |
| `QuestlineSO` / `QuestSO` / `StepSO` | 6 / 7 / 14 | 6 / 7 / 14 | **27/27 runtime parity** (only regenerated `SerializableScriptableObject._guid` + upstream un-reserialized `_rewardItemCount`) |
| `LocationSO` / `GameplaySO` / `MenuSO` | 15 / 2 / 1 | 15 / 2 / 1 | **15/15 shipped scenes resolve cleanly**; 5 WIP `SceneData` SOs (`ArtShowcase`, `CutsceneExample`, `IslandMaster`, `TestingGround_Questline`, `WhiteboxingMaster_v1`) have unresolved `sceneReference` because those scenes are in `ExcludedFromBuild` |
| Event Channels (`Void`, `Item`, `Bool`, `Int`, `Float`, `Load`, `AudioCue`, `Dialogue*`, etc.) | 66 | 76 | All 66 matched (`+10` `NPCMovementEventChannelSO` clones in `Runtime/`) |
| `HealthConfigSO` / `AttackConfigSO` / `GetHitEffectConfigSO` / `DroppableRewardConfigSO` / `PathwayConfigSO` | 26 | 49 | All shipped configs matched; `+37` exact `_0.._4` clones in `Runtime/`; 6 unused upstream configs absent (`NoDrop`, `SlimeCritterReward`, `NPCRoamingAroundCenter`, `NPCNotMoving`, `NPCPathwayConfigTownsfolk3/4`) |

### Dissection of Serialized Field Differences (481 Matched Pairs)
Of 481 matched SOs, **196 match 100% verbatim** and **285 show field diffs**, every single one accounted for by 5 benign or upstream-side causes:

1. **Cosmetic GUID / Extension Remapping (`D1`/`P0`)**: Regenerated `SerializableScriptableObject._guid` and `LocalizedString` `SharedTableData` GUIDs (`m_KeyId` values match 100%!), `.wav` -> `.ogg` on all 42 `AudioCueSO`s, and `.png` -> `.asset` Sprite refs on 30 `ItemSO`/`ItemRecipeSO`s.
2. **Stale Un-Reserialized Upstream YAML vs. Active C# Schema (`D0`/`P0`)**: C# field declarations in `DialogueDataSO.cs`, `HealthConfigSO.cs`, `ItemSO.cs`, and `StepSO.cs` are **100% identical** between Upstream and Ours. Upstream's Git-committed `.asset` files simply still carried obsolete pre-refactor YAML keys (`HealthConfigSO._maxHealth` instead of `_initialHealth` on 3 files; `ItemSO._ingredientsList/_resultingDish` on 10 files; `DialogueDataSO._actor/_choices/_dialogueLines` on 17 files; `TimeElapsedConditionSO.cacheResult` on 14 files), whereas the Unity player build serialized the true active schema into Ours.
3. **`DialogueDataSO` `#if UNITY_EDITOR` Auto-Populator (`D2`/`P1`)**: Upstream's `DialogueDataSO.cs` runs an `#if UNITY_EDITOR` constructor `Line(string _name)` that populates `_lines` from the `"Questline Dialogue"` `StringTableCollection`. As a result, 13 upstream `.asset` files on disk have empty `[]` or stale copy-pasted `_lines` (e.g., `CD-S1-Q1-QL6`, `CUT-CANDY`, `CUT-OPEN`, `CUT-SLIME`, `CUT-TOWN`, `CUT-LOSE` pointing to `CUT-WIN`), whereas Ours preserves the **clean, runtime-baked `_lines`** generated at player build time. Authoring new dialogues in Ours requires populating `_lines` manually rather than relying on the stripped editor auto-sync (`P1`).
4. **Stripped `#if UNITY_EDITOR` Gizmo Fields (`D2`/`P1`)**: `PathwayConfigSO` (9 assets) lost 7 editor-only gizmo fields wrapped in `#if UNITY_EDITOR` (`_lineColor`, `_textSize`, `_textColor`, `_probeRadius`, `DisplayProbes`, `RealTimeEnabled`, `ToggledNavMeshDisplay`).
5. **AssetRipper Per-Bundle Duplication (`D1`/`P1`)**: Non-Addressable config SOs pulled into multiple AssetBundles were exported with numeric suffixes under `Assets/ScriptableObjects/Runtime/` (`76` total files). Verification confirms **47 / 47 suffixed `_0.._4` copies match their base Runtime SO 100% identically (`0` differing)**.
6. **Zero New Null-Reference Regressions (`D0`/`P0`)**:
   - The **2 `<NULL_SCRIPT>` SOs** in Ours (`GenericOink.asset`, `HeadToCentre.asset`) are already `<UNRESOLVED:e49a73eb0802e10429213abfb59e46e1>` in Upstream itself.
   - `Lemonade.asset._previewImage` (`<NULL>`) is already `<UNRESOLVED:f198ed7afc54747bfa967941ab818061>` in Upstream.
   - `EliteRewards.asset._dropGroups[1]._drops[0]._item` (`<NULL>`) is already an unresolved GUID (`5e312e3f158d6b545906c888adc3c8a4`) in Upstream.

---

## 4. Cutscenes / Timelines (`Assets/Cutscenes/` vs. `Assets/Timelines/`)

**Grade: `D1` (Externalized Track/Signal Sub-Assets & Duplicates) × `P1` (Mild Authoring Friction)**

### Inventory & Track/Clip/Marker Parity
- **Upstream**: `12` `.playable` files (`9` in `Assets/Cutscenes/` + `FarmingAnimation.playable` + 2 non-shipping: `RecorderTimeline.playable`, `WaterTestTimeline.playable`) and `6` `.signal` assets in `Assets/Cutscenes/Signals/`. (`AudioTests.playable` is only used in `Examples/AudioExample.unity`.)
- **Ours**: `20` `.playable` files in `Assets/Timelines/` (`10` unique shipped timelines + `10` AssetRipper per-bundle duplicates: `BeachCandyCutscene_0..3`, `ExampleCutscene_0..3`, `SlimeCutscene_0..1`, `FarmingAnimation_0`), `0` `.signal` files, and `182` externalized track/signal `.asset` files in `Assets/Timelines/Tracks/` (including all **6/6 `SignalAsset`s**: `EnterTimeline`, `ExitTimeline`, `LoadScene`, `PauseGameplayMusic`, `TownsfolkBackGoingAway`, `TownsfolkFrontGoingAway`, plus suffixed duplicates and `SignalEmitter` assets).

```mermaid
flowchart LR
    U["Upstream .playable (embedded child tracks & local SignalEmitters)"] --> B["Unity Player Build"]
    B --> O1["Ours Assets/Timelines/*.playable (top-level tracks)"]
    B --> O2["Ours Assets/Timelines/Tracks/*.asset (GroupTrack children, Animation override tracks, SignalEmitters, SignalAssets)"]
    O1 -. "m_Children / m_Markers GUID refs" .-> O2
```

Crucially, once external `m_Children` and `m_Markers` GUID references into `Assets/Timelines/Tracks/` are followed, **every single shipped timeline achieves 100% track, clip, `DialogueClip` payload, and `SignalEmitter` timestamp parity**:

| Playable Asset | Reachable Tracks (Up / Ours) | Clips (Up / Ours) | `DialogueClip`s (Up / Ours, Semantic Match) | `SignalEmitter` Markers (Up / Ours) | Notes |
|---|---:|---:|---:|---:|---|
| `BeachCandyCutscene.playable` | 18 / **18** *(17 + 1 ext)* | 71 / **71** | 10 / 10 (**100%**) | 2 / **2** (`1.35s EnterTimeline`, `71.3667s ExitTimeline`) | Child `Foot IK override` track & its 2 `SignalEmitter`s live in `Tracks/`. `Beach.unity` binds `BeachCandyCutscene_1.playable` (14/16 non-null bindings). |
| `BeachGameEndCutscene.playable` | 5 / **5** | 5 / **5** | 0 / 0 | 1 / **1** (`41.8167s LoadScene`) | Exact match. `Beach_Night.unity` (4/23 bindings, PlayOnAwake=1). |
| `BeachIntroCutscene.playable` | 6 / **6** | 9 / **9** | 0 / 0 | 0 / **0** | Exact match. `Beach.unity` (4/6 bindings). |
| `ExampleCutscene.playable` | 5 / **5** | 9 / **9** | 2 / 2 (**100%**\*) | 0 / **0** | \*Explicit null `LineEndedEvent` serialized. |
| `FarmingAnimation.playable` | 3 / **3** | 5 / **5** | 0 / 0 | 0 / **0** | Exact match. `Field_Farms.unity` (2/5 bindings, PlayOnAwake=1). |
| `SavoryDishCutscene.playable` | 15\*\* / **15** | 34 / **34** | 4 / 4 (**100%**) | 4 / **4** (`0.6333s`, `19.4667s`, `27.3833s`, `46.1s`) | \*\*Upstream had 1 unreferenced orphan 0-clip `Activation Track (2)`. `Town_Upper.unity` (9/57 bindings). |
| `SlimeCutscene.playable` | 19 / **19** | 40 / **40** | 3 / 3 (**100%**) | 0 / **0** | Exact match. `Field_Farms.unity` binds `SlimeCutscene_0.playable` (15/36 bindings). |
| `SweetDishCutscene.playable` | 47\*\* / **47** *(22 + 25 ext)* | 108 / **108** *(62 + 46 ext)* | 13 / 13 (**100%**) | 2 / **2** (`0.6333s PauseGameplayMusic`, `83.3833s LoadScene`) | `Crowd` `GroupTrack` references `Tracks/Front.asset` (9 children) & `Tracks/Back.asset` (14 children) = 25 external tracks / 46 clips. \*\*Upstream had 1 orphan 0-clip track. `Town_Upper.unity` (40/62 bindings). |
| `TownCutscene.playable` | 3 / **3** | 4 / **4** | 2 / 2 (**100%**\*) | 0 / **0** | \*Explicit null `LineEndedEvent` serialized. `Town_Market.unity` (1/21 bindings). |

---

## 5. Addressables (`Assets/AddressableAssetsData/`)

**Grade: `D2` (Bundling Policy & Naming Drift) × `P1–P2` (Re-bundling Needed for Optimal Streaming/Modding)**

### Exact Entry & Label Reconciliation
At first glance, Upstream shows `88` raw entries across `18` groups while Ours shows `878` entries across `17` groups. Expanding Upstream's **`23` folder-level Addressables entries** reconciles the count down to the exact single file:

- Upstream raw entries: `88` (including `23` folder entries) -> **`893` expanded leaf assets**
- Minus `ExcludedFromBuild` (`IncludeInBuild = 0`): **`-6`** WIP scenes (`ArtShowcase`, `CutsceneExample`, `IslandMaster`, `TestingGround_Questline`, `TestingGround_Small`, `WhiteboxingMaster_v1`) -> `887`
- Minus editor-only presets / input-actions in `Settings`: **`-3`** (`FBXImporter.preset`, `TextureImporter_Crunch.preset`, `GameInput.inputactions`) -> `884`
- Minus upstream missing-script SOs skipped by Addressables build in `DataScriptableObjects`: **`-2`** (`GenericOink.asset`, `HeadToCentre.asset`) -> `882`
- Minus 4 nested-folder duplicate registrations in Upstream `LogicScriptableObjects` (Upstream added both `Assets/ScriptableObjects/EventChannels` and its subfolder `.../EventChannels/Interaction`, double-counting `OnCookingStart`, `OnObjectPickup`, `StartTalking`, `ToggleInteractUI`): **`-4`** -> **`878` = 100.0% exact match to Ours (`878`)!**

All **37/37** non-path logical addresses (`Actors Shared Data`, `English (en)`, `Questline Dialogue_en`, etc.) and all **32/32** label assignments (`Locale`: 3, `Locale-en`: 9, `Locale-fr`: 9, `Locale-it`: 6, `Preload`: 5) match verbatim. Only 1 unused label (`Locale-fr-CA`) from Upstream's settings label table is absent in Ours.

### Group Bundling & Settings Drift Table

| Group (Upstream -> Ours) | Leaf Assets (Up -> Ours) | `BundleMode` (Up -> Ours) | `BundleNaming` (Up -> Ours) | Drift Impact |
|---|---:|---|---|---|
| `LocationScenes` -> `locationscenes` | 10 -> 10 | **`1` (`PackSeparately`) -> `0` (`PackTogether`)** | `0` -> `0` | **D2 / P2**: Packs all 10 locations into one monolithic bundle instead of 1 per scene |
| `ManagerScenes` -> `managerscenes` | 2 -> 2 | **`1` (`PackSeparately`) -> `0` (`PackTogether`)** | `0` -> `0` | **D2 / P1**: Bundles `Gameplay` + `PersistentManagers` together |
| `MenuScenes` -> `menuscenes` | 1 -> 1 | **`1` -> `0`** | `0` -> `0` | **D2 / P0**: Single entry (identical bundle) |
| `WIPScenes` -> `wipscenes` | 1 -> 1 | **`1` -> `0`** | `0` -> `0` | **D2 / P0**: Single entry (`TestingGround`) |
| `MusicTracks` -> `musictracks` | 7 -> 7 | **`1` (`PackSeparately`) -> `0` (`PackTogether`)** | `0` -> `0` | **D2 / P2**: Packs all 7 music tracks into one bundle instead of streaming per track |
| `Localization-String-Tables-{en,fr,it}` | 9 / 9 / 6 -> 9 / 9 / 6 | `0` -> `0` | **`1` (`NoHash`) -> `0` (`AppendHash`)** | **D2 / P1**: Bundle filenames include hash suffix |
| `DataScriptableObjects`, `LogicScriptableObjects`, `SFX`, `Settings`, `SharedPrefabs` (lowercased) | 187 / 266 / 264 / 8 / 94 -> exact | `0` -> `0` | `0` -> `0` | **D1 / P1**: Folder entries expanded to leaf entries; group names lowercased |
| `Localization-Assets-Shared`, `Localization-Locales`, `Built In Data`, `Default Local Group` | 9 / 3 / 2 / 0 -> exact | `0` -> `0` | `0` -> `0` | **D0 / P0** (`m_ReadOnly` 1 -> 0 on locales) |
| `ExcludedFromBuild` | 6 -> *(absent)* | `0` (`inc=0`) -> — | — | **D1 / P0**: Excluded from shipping build |

Additionally, `AddressableAssetSettings.asset` has `m_BuildAddressablesWithPlayerBuild: 2` (`NoBuild`) in Upstream vs. `0` (`PreferencesValue`) in Ours (`D2`/`P1`); `m_BuildRemoteCatalog` (`0`), `m_ContiguousBundles` (`0`), and `m_OptimizeCatalogSize` (`0`) match identically.

---

## 6. Localization (`Assets/LocalizationFiles/` & `Assets/TextData/`)

**Grade: `D1–D2` (`D0` Runtime Data, `D2` Missing Editor Wrappers) × `P1` (Editor Workflow Friction)**

### Locales, Collections & Entry-by-Entry String Parity
- **Locales (3/3 exact)**: `English (en)`, `French (fr)`, `Italian (it)` — exact codes, names, and `LocalizationSettings.asset` structure (`m_StartupSelectors`, `m_AvailableLocales`, `m_AssetDatabase`, `m_StringDatabase`, `m_Metadata`).
- **AssetTableCollections**: `0` in both Upstream and Ours (project uses only StringTables).
- **StringTableCollections (9/9 exact)** — **zero text differences across all 495 localized strings and all 349 `SharedTableData` keys/IDs**:

| StringTableCollection | Shared Keys / IDs (Up / Ours) | `en` Entries (Exact / Diff) | `fr` Entries (Exact / Diff) | `it` Entries (Exact / Diff) |
|---|---:|---:|---:|---:|
| `Actors` | 15 / 15 | 15 (15 / **0**) | 0 (0 / **0**) | 0 (0 / **0**) |
| `Buttons` | 1 / 1 | 1 (1 / **0**) | 1 (1 / **0**) | *(not in Up/Ours)* |
| `Critters` | 3 / 3 | 3 (3 / **0**) | 3 (3 / **0**) | *(not in Up/Ours)* |
| `Interactions` | 6 / 6 | 6 (6 / **0**) | 6 (6 / **0**) | 0 (0 / **0**) |
| `Inventory Item Description` | 30 / 30 | 30 (30 / **0**) | 11 (11 / **0**) | 11 (11 / **0**) |
| `Inventory Item Name` | 31 / 31 | 31 (31 / **0**) | 11 (11 / **0**) | 11 (11 / **0**) |
| `Questline Dialogue` | 197 / 197 | 225 (225 / **0**) | 1 (1 / **0**) | 0 (0 / **0**) |
| `Scene Names` | 2 / 2 | 2 (2 / **0**) | 2 (2 / **0**) | *(not in Up/Ours)* |
| `UI Misc` | 64 / 64\* | 64 (64 / **0**) | 55 (55 / **0**) | 6 (6 / **0**) |
| **Total** | **349 / 349** | **377 (377 / 0)** | **90 (90 / 0)** | **28 (28 / 0)** |

*\*Note: Upstream `UI Misc Shared Data` itself contains 2 duplicate key names (`Language` ×2, `Resolution` ×2 across 64 distinct IDs), preserved identically in Ours.*

### Missing Editor-Only Localization Assets & `Assets/TextData/`
- **10 missing editor-only assets under `Assets/LocalizationFiles/` (`D2`/`P1`)**: Upstream contains `49` files (including 2 `.DS_Store`), whereas Ours contains `37` runtime files. The missing `10` assets are the **9 `StringTableCollection` editor wrapper assets** (`Actors.asset`, `Buttons.asset`, `Critters.asset`, `Interactions.asset`, `Inventory Item Description.asset`, `Inventory Item Name.asset`, `Questline Dialogue.asset`, `Scene Names.asset`, `UI Misc.asset`) plus `GoogleSheetService_ChopChop.asset`. Because `StringTableCollection` inherits from `LocalizationTableCollection` (an editor-only wrapper stripped from player builds), runtime localization works 100% identically, but Unity's **Window -> Asset Management -> Localization Tables** GUI will not list these collections until lightweight wrapper `.asset` files pointing to the existing `SharedData` and locale tables are regenerated.
- **`Assets/TextData/ContributorsList.txt` (`D1`/`P0`)**: Upstream stores the credits file at `Assets/TextData/ContributorsList.txt` (`102` bytes). Ours recovers it **byte-for-byte identically (`102` bytes)** at `Assets/Settings/Credits/ContributorsList.json` (plus 2 bundle duplicates `_0.json`, `_1.json`).

---

## Summary of Actionable Follow-Ups (Prioritized by Pain)

1. **Restore Addressables `BundleMode = PackSeparately` (`1`)** on `locationscenes`, `managerscenes`, `menuscenes`, `musictracks`, and `wipscenes` (and optionally restore PascalCase group names & `NoHash` naming on localization string tables) — eliminates monolithic scene/music bundle loading (`D2`/`P2`).
2. **Regenerate the 9 `StringTableCollection` editor wrapper `.asset` files** under `Assets/LocalizationFiles/AssetTables/` linking existing `SharedData` and `*_en/_fr/_it` tables — restores Unity Localization Tables Editor UI authoring (`D2`/`P1`).
3. **Deduplicate AssetRipper `_0.._4` clones** if cleaning the project for long-term authoring: `47` identical SO clones in `Assets/ScriptableObjects/Runtime/`, `10` duplicate `.playable` files in `Assets/Timelines/` (repointing `Beach.unity` and `Field_Farms.unity` `PlayableDirector`s to the canonical non-suffixed playables), and `2` duplicate `ContributorsList_{0,1}.json` files (`D1`/`P1`).

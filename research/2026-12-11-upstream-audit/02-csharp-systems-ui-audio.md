# Upstream Diff Audit 02 — C# Systems, Inventory, UI, Quests, Dialogues, Cutscenes, Audio & EditorTools

- **Upstream (ground truth)**: `UnityTechnologies/open-project-1` (`608eac98`) — `UOP1_Project/Assets/Scripts/`
- **Recovered project**: `mixa3607/SFM-Demo-ChopChop` — `Assets/Scripts/`
- **Audit scope**: 100% of files across 17 upstream domains (`Inventory`, `UI`, `Menu`, `Quests`, `Dialogues`, `Cutscenes`, `SaveSystem`, `SceneManagement`, `Audio`, `Events`, `Pool`, `Factory`, `RuntimeAnchors`, `Localization`, `Systems`, `BaseClasses`, `EditorTools`) plus recovered extra directories (`DG/`, `UOP1/`, `Properties/`).

---

## Executive Summary

| Metric | Count | Notes |
| --- | ---: | --- |
| Upstream `.cs` files audited | **173** | 216 declared types total |
| Runtime `.cs` files matched | **148 / 148 (100%)** | 174 / 174 runtime types; 0 missing runtime classes; 0 missing non-editor methods; 0 lost runtime `[SerializeField]` |
| Editor-only `.cs` files absent | **25 / 25** | 42 types, all inside `Editor/` folders (excluded from IL2CPP build by Unity) |
| **Runtime-breaking bugs (`D3/P3`)** | **1** | `InventorySO.IngredientsAvailability` dropped `if (ingredients == null) return null;` — NRE crash on every non-recipe inventory item inspect |
| **High-impact Editor authoring gaps (`D3/P3`)** | **2** | `SerializableScriptableObject.OnValidate` GUID gen stripped; `EditorColdStartup` + `SceneLoader` cold-start stripped |
| **Moderate runtime/modding/authoring drifts (`D2/P2`–`D1/P2`)** | **5** | `SceneLoader` missing `OperationHandle.IsValid()`; `DialogueTrack` lost `[TrackClipType]`; `ComponentPoolSO` `Destroy` vs `DestroyImmediate`; IL2CPP inlined Harmony hook targets; `DialogueDataSO` Editor auto-sync; 45 `[CreateAssetMenu]` args stripped |
| **Beneficial reconstructor deltas (`D2/P0`)** | **2** | `AudioManager.OnDestroy` fixed `StopMusic` unsubscribe leak; `FileManager.LoadFromFile` moved file creation inside `try` |

> **Verdict**: Runtime recovery fidelity is remarkably high — **147 of 148 runtime files are semantically faithful** to the compiled baseline (even reproducing three quirks/bugs from upstream itself). However, **one silent LLM reconstruction regression** in `InventorySO.IngredientsAvailability` causes an immediate `NullReferenceException` when inspecting any non-recipe item in the Inventory UI, and **expected IL2CPP stripping of `#if UNITY_EDITOR` blocks and custom-attribute metadata** creates real friction for Unity Editor mod authoring (especially GUID generation on new ScriptableObjects and cold-starting scenes).

---

## Drift × Pain Matrix (All 173 Audited Files)

Rubric: **Drift** `D0` (1:1) · `D1` (cosmetic/structural/Editor-only) · `D2` (subtle behavioral/edge-case/hook drift) · `D3` (material logic/workflow breakage) · `D4` (missing/stubbed runtime logic). **Pain** `P0` (none) · `P1` (mild) · `P2` (moderate) · `P3` (high) · `P4` (blocker).

| Drift \ Pain | `P0` (None) | `P1` (Mild) | `P2` (Moderate) | `P3` (High) | `P4` (Blocker) | Total |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| **`D0`** (Exact / 1:1) | 4 | 0 | 0 | 0 | 0 | **4** |
| **`D1`** (Cosmetic / structural / Editor-only) | 56 | 56 | 42 | 0 | 0 | **154** |
| **`D2`** (Subtle behavioral / hook / Editor drift) | 2 | 1 | 9 | 0 | 0 | **12** |
| **`D3`** (Material breakage) | 0 | 0 | 0 | 3 | 0 | **3** |
| **`D4`** (Stubbed/missing runtime) | 0 | 0 | 0 | 0 | 0 | **0** |
| **Total** | **62** | **57** | **51** | **3** | **0** | **173** |

*(Notes on file-level classification: the 42 `D1/P2` files are ScriptableObjects whose `[CreateAssetMenu(...)]` arguments were stripped to bare `[CreateAssetMenu]` and had no higher-severity drift; the 3 `D3/P3` files are `InventorySO.cs`, `SerializableScriptableObject.cs`, and `EditorColdStartup.cs`; `SceneLoader.cs` is classified `D2/P2` for its dropped `OperationHandle.IsValid()` plus stripped Editor cold-start.)*

---

## Summary by Subsystem

| Domain | Upstream Files | Runtime Matched | Editor Absent | Worst Drift × Pain | Key Findings |
| --- | ---: | ---: | ---: | :---: | --- |
| `Inventory/` | 11 | 11 / 11 | 0 | **`D3 / P3`** | **`InventorySO.IngredientsAvailability` missing `null` guard (NRE crash)**; 6 `[CreateAssetMenu]` args stripped |
| `SaveSystem/` | 5 | 5 / 5 | 0 | **`D3 / P3`** | **`SerializableScriptableObject.OnValidate` stripped (new SOs have empty `_guid`)**; `FileManager` safer `try`; `SaveSystem` inlines `Save.SaveSettings` |
| `EditorTools/` | 25 | 6 / 6 | 19 | **`D3 / P3`** | **`EditorColdStartup` empty stub (all 6 `[SerializeField]` inside `#if UNITY_EDITOR`)**; `LightmapScaleSetter.OnValidate` stubbed; `ReadOnlyDrawer` + 18 Editor tools absent |
| `SceneManagement/` | 12 | 12 / 12 | 0 | **`D2 / P2`** | **`SceneLoader.UnloadPreviousScene` dropped `OperationHandle.IsValid()`** + stripped `LocationColdStartup` & `editorAsset` unload; 5 `[CreateAssetMenu]` args stripped |
| `Cutscenes/` | 8 | 8 / 8 | 0 | **`D2 / P2`** | **`DialogueTrack` lost `[TrackClipType(typeof(DialogueClip))]`** + hard cast; `CutsceneTrigger` & `DialogueBehaviour` inline `RaiseEvent` |
| `Pool/` | 7 | 7 / 7 | 0 | **`D2 / P2`** | **`ComponentPoolSO.OnDisable` calls `Destroy` instead of `#if UNITY_EDITOR DestroyImmediate`**; 2 `[CreateAssetMenu]` args stripped |
| `Quests/` | 8 | 5 / 5 | 3 | **`D2 / P2`** | `QuestManagerSO` inlines `FinishStep`/`FinishQuest`/`FinishQuestline` & `RaiseEvent`; `QuestEditorWindow` suite absent; `GetPath()` stripped |
| `Dialogues/` | 5 | 4 / 4 | 1 | **`D2 / P2`** | `DialogueDataSO` stripped `#if UNITY_EDITOR` auto-sync from `"Questline Dialogue"` table; `CustomMetadata` absent |
| `UI/` | 37 | 37 / 37 | 0 | **`D2 / P2`** | `UIInventory` inlines `RaiseEvent` & triggers `InventorySO` NRE on non-recipe items; `UIManager`/`UIDialogueChoiceFiller` inline `RaiseEvent`; `UISettingItemFiller` faithfully preserves upstream bug |
| `Menu/` | 4 | 4 / 4 | 0 | **`D2 / P2`** | `MenuSelectionHandler.AllowsSubmit` inlines `InputReader.LeftMouseDown()`; `MultiInputButton.OnSubmit` inlines `Button.OnSubmit` coroutine; lost `[AddComponentMenu]` |
| `Audio/` | 13 | 13 / 13 | 0 | **`D2 / P2`** | `AudioCue` inlines `RaiseStopEvent`/`RaiseFinishEvent`; `AudioManager.OnDestroy` fixed upstream `StopMusic` leak (`D2/P0`); lost 12 `[Range]` & 3 `[RequireComponent]` |
| `Events/` | 24 | 24 / 24 | 0 | **`D1 / P2`** | All 21 event-channel SOs lost `[CreateAssetMenu(menuName=...)]`; `FadeChannelSO` inlines `Fade()`; `AudioCue*Action` split into `StateMachine/` |
| `Systems/` | 5 | 5 / 5 | 0 | **`D1 / P2`** | `SettingsSO` lost `[CreateAssetMenu]` args; `UISettingsAudioComponent` faithfully preserves upstream music/SFX swap bug |
| `RuntimeAnchors/` | 3 | 3 / 3 | 0 | **`D1 / P2`** | `TransformAnchor` lost `[CreateAssetMenu]` args; `[ReadOnly]` fields editable without `ReadOnlyDrawer` |
| `Localization/` | 3 | 1 / 1 | 2 | **`D1 / P1`** | `LocalizeSceneNameFromSO` 1:1; 2 TMPro font Editor helpers absent (both were in `Editor/` and never shipped) |
| `Factory/` | 2 | 2 / 2 | 0 | **`D0 / P0`** | `IFactory<T>` and `FactorySO<T>` exact 1:1 under `Assembly-CSharp/UOP1/Factory/` |
| `BaseClasses/` | 1 | 1 / 1 | 0 | **`D0 / P0`** | `DescriptionBaseSO` exact 1:1 (retains `[TextArea]`) |

---

## Detailed Forensic Findings (`D2+` and `P2+`)

### 1. `[D3 / P3]` `InventorySO.IngredientsAvailability` — Dropped Null Guard Causes NRE Crash on Non-Recipe Inventory Items

- **Upstream**: `Inventory/ScriptableObjects/InventorySO.cs:100-114`
- **Recovered**: `Assembly-CSharp/Inventory/InventorySO.cs:102-110`
- **Call site**: `Assembly-CSharp/UI/UIInventory.cs:243-247` (`ShowItemInformation`), `Assembly-CSharp/Inventory/ItemSO.cs:46` (`IngredientsList`)
- **Pipeline root cause**: Confirmed present in `GameAssembly.dll` and `extracted/decompiled-cs/output/cpp2il/Assembly-CSharp/InventorySO.cs:315` (`if (CS_0024_003C_003E8__locals17.ingredients != null)`). **Silently dropped during `reconstructed-cs`** (`opencode-go/deepseek-v4.1-flash#high`).

```csharp
// UPSTREAM — Inventory/ScriptableObjects/InventorySO.cs:100-108
public bool[] IngredientsAvailability(List<ItemStack> ingredients)
{
    if (ingredients == null)
        return null;
    bool[] availabilityArray = new bool[ingredients.Count];
    for (int i = 0; i < ingredients.Count; i++)
    {
        availabilityArray[i] = _items.Exists(o => o.Item == ingredients[i].Item && o.Amount >= ingredients[i].Amount);
    }
    return availabilityArray;
}

// RECOVERED — Assembly-CSharp/Inventory/InventorySO.cs:102-110
public bool[] IngredientsAvailability(List<ItemStack> ingredients)
{
    bool[] availability = new bool[ingredients.Count]; // <-- NRE when ingredients == null!
    for (int i = 0; i < ingredients.Count; i++)
    {
        availability[i] = _items.FindIndex((ItemStack ownedStack) =>
            ownedStack.Item == ingredients[i].Item && ownedStack.Amount >= ingredients[i].Amount) != -1;
    }
    return availability;
}
```

**Gameplay impact**: `UIInventory.InspectItem()` calls `ShowItemInformation(itemToInspect)` (`UIInventory.cs:221`), which unconditionally evaluates `_currentInventory.IngredientsAvailability(inspectedItem.IngredientsList)` (`UIInventory.cs:245`). Only `ItemRecipeSO` overrides `IngredientsList`; every other item (`ItemSO`, `LocalizedItemSO` — all ingredients, dishes, utensils, and customisations) returns `null` (`ItemSO.cs:46`). Selecting any non-recipe item in the Inventory UI immediately throws `NullReferenceException`, aborting `InspectItem()` before `_inspectorPanel.FillInspector(...)`, `_inspectorPanel.gameObject.SetActive(true)`, or `_actionButton.FillInventoryButton(...)` execute — **breaking item inspection, dish consumption, and equipment in a rebuilt player**.

**Fix**: Restore `if (ingredients == null) return null;` at line 104 of `InventorySO.cs`.

---

### 2. `[D3 / P3]` `SerializableScriptableObject` — Stripped `#if UNITY_EDITOR OnValidate()` Breaks GUID Assignment for New Mod Assets

- **Upstream**: `SaveSystem/SerializableScriptableObject.cs:1-19`
- **Recovered**: `Assembly-CSharp/Events/SerializableScriptableObject.cs:1-13`
- **Root cause**: `#if UNITY_EDITOR` stripped by IL2CPP build (expected).

```csharp
// UPSTREAM — SaveSystem/SerializableScriptableObject.cs:6-19
public class SerializableScriptableObject : ScriptableObject
{
    [SerializeField, HideInInspector] private string _guid;
    public string Guid => _guid;

#if UNITY_EDITOR
    void OnValidate()
    {
        var path = AssetDatabase.GetAssetPath(this);
        _guid = AssetDatabase.AssetPathToGUID(path);
    }
#endif
}

// RECOVERED — Assembly-CSharp/Events/SerializableScriptableObject.cs:5-13
public class SerializableScriptableObject : ScriptableObject
{
    [SerializeField]
    [HideInInspector]
    private string _guid;

    public string Guid => _guid;
}
```

**Authoring & runtime impact**: `ItemSO`, `QuestSO`, `QuestlineSO`, `StepSO`, and `DescriptionBaseSO` (base class of `GameSceneSO` / `LocationSO`) all inherit from `SerializableScriptableObject`. Existing recovered `.asset` files retain their serialized `_guid`, so the base game loads/saves fine. However, **any new `ItemSO`, `QuestSO`, `QuestlineSO`, `StepSO`, or `LocationSO` created by a modder in Unity Editor will have `_guid == ""`** (and `_guid` is `[HideInInspector]`, so the failure is completely invisible!). This silently corrupts `SaveSystem`:
- New locations save `_locationId = ""` (`SaveSystem.cs:48`), breaking Continue (`Addressables.LoadAssetAsync<LocationSO>("")` in `StartGame.cs:69`).
- New items save `SerializedItemStack("", amount)` (`SaveSystem.cs:81`), failing to reload from Addressables.
- New quests/steps collide on `""` in `_finishedQuestlineItemsGUIds` (`QuestManagerSO.cs:343-391`).

---

### 3. `[D3 / P3]` `EditorColdStartup` Empty Stub & `SceneLoader` Stripped Cold-Start + Dropped `OperationHandle.IsValid()`

- **Upstream**: `EditorTools/MonoBehaviours/EditorColdStartup.cs:10-63` & `SceneManagement/SceneLoader.cs:42-67,138-174`
- **Recovered**: `Assembly-CSharp/SceneManagement/EditorColdStartup.cs:4-7` & `Assembly-CSharp/SceneManagement/SceneLoader.cs:107-127`

Two distinct defects compound here:

1. **Expected IL2CPP `#if UNITY_EDITOR` stripping (`D3/P3` for Unity Editor workflow)**:
   - `EditorColdStartup` had its entire body inside `#if UNITY_EDITOR`, so the recovered class is an empty `MonoBehaviour` stub (accounting for all 6 lost `[SerializeField]` attributes across the entire audited codebase).
   - `SceneLoader` lost `_coldStartupLocation.OnLoadingRequested += LocationColdStartup`, `LocationColdStartup(...)`, and the `#if UNITY_EDITOR else { SceneManager.UnloadSceneAsync(_currentlyLoadedScene.sceneReference.editorAsset.name); }` fallback.
   - **Impact**: Opening any gameplay/location scene in Unity Editor and pressing Play no longer bootstraps `PersistentManagers` or `Gameplay` — modders must always start from `Initialization.unity`.

2. **LLM reconstructor regression in `SceneLoader.UnloadPreviousScene()` (`D2/P2` runtime safety)**:
   - Confirmed present in `GameAssembly.dll` & `extracted/decompiled-cs/output/cpp2il/Assembly-CSharp/SceneLoader.cs:78-83` (`m_Operation != 0 && m_Operation.Version == version`), **dropped during `reconstructed-cs`**.

```csharp
// UPSTREAM — SceneManagement/SceneLoader.cs:139-156
if (_currentlyLoadedScene != null) //would be null if the game was started in Initialisation
{
    if (_currentlyLoadedScene.sceneReference.OperationHandle.IsValid())
    {
        //Unload the scene through its AssetReference, i.e. through the Addressable system
        _currentlyLoadedScene.sceneReference.UnLoadScene();
    }
#if UNITY_EDITOR
    else
    {
        //Only used when, after a "cold start", the player moves to a new scene
        SceneManager.UnloadSceneAsync(_currentlyLoadedScene.sceneReference.editorAsset.name);
    }
#endif
}

// RECOVERED — Assembly-CSharp/SceneManagement/SceneLoader.cs:112-116
if (_currentlyLoadedScene != null)
{
    _currentlyLoadedScene.sceneReference.UnLoadScene(); // <-- missing OperationHandle.IsValid() guard!
}
```

*(Minor companion delta: `SceneLoader.LoadNewScene()` (`SceneLoader.cs:125`) calls `LoadSceneAsync(LoadSceneMode.Additive, activateOnLoad: true)` with default `priority: 100` instead of upstream's explicit `priority: 0` at `SceneLoader.cs:171`.)*

---

### 4. `[D2 / P2]` `DialogueTrack` Lost `[TrackClipType(typeof(DialogueClip))]` + Hard Cast

- **Upstream**: `Cutscenes/DialogueControlTrack/DialogueTrack.cs:5-22`
- **Recovered**: `Assembly-CSharp/Cutscenes/DialogueTrack.cs:7-29`
- **Root cause**: `TrackClipTypeAttribute` absent from `cpp2il` output (IL2CPP metadata stripping).

```csharp
// UPSTREAM — Cutscenes/DialogueControlTrack/DialogueTrack.cs:5-21
[TrackClipType(typeof(DialogueClip))]
public class DialogueTrack : PlayableTrack
{
    ...
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        foreach (TimelineClip clip in GetClips())
        {
            DialogueClip dialogueControlClip = clip.asset as DialogueClip;
            dialogueControlClip.PauseTimelineEvent = PauseTimelineEvent;
            dialogueControlClip.PlayDialogueEvent = PlayDialogueEvent;
        }
        return base.CreateTrackMixer(graph, go, inputCount);
    }
}

// RECOVERED — Assembly-CSharp/Cutscenes/DialogueTrack.cs:7-28
public class DialogueTrack : PlayableTrack
{
    ...
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        foreach (TimelineClip clip in GetClips())
        {
            DialogueClip dialogueClip = (DialogueClip)clip.asset;
            dialogueClip.PauseTimelineEvent = PauseTimelineEvent;
            dialogueClip.PlayDialogueEvent = PlayDialogueEvent;
        }
        return Playable.Create(graph, inputCount);
    }
}
```

**Impact**: Existing cutscenes play identically (inlining `base.CreateTrackMixer` to `Playable.Create(graph, inputCount)` matches `TrackAsset.CreateTrackMixer`). In Unity Timeline Editor, however, losing `[TrackClipType(typeof(DialogueClip))]` removes `"Add Dialogue Clip"` from the track's right-click menu and allows arbitrary `PlayableAsset` clips to be dropped on the track (which then throw `InvalidCastException` at runtime).

---

### 5. `[D2 / P2]` `ComponentPoolSO.OnDisable` Calls `Destroy` Instead of `DestroyImmediate` in Editor

- **Upstream**: `Pool/ComponentPoolSO.cs:61-72`
- **Recovered**: `Assembly-CSharp/UOP1/Pool/ComponentPoolSO.cs:58-67`
- **Root cause**: `#if UNITY_EDITOR` stripped by IL2CPP.

```csharp
// UPSTREAM — Pool/ComponentPoolSO.cs:65-71
#if UNITY_EDITOR
    DestroyImmediate(_poolRoot.gameObject);
#else
    Destroy(_poolRoot.gameObject);
#endif

// RECOVERED — Assembly-CSharp/UOP1/Pool/ComponentPoolSO.cs:64
Destroy(_poolRoot.gameObject);
```

**Impact**: Standalone player behavior is 1:1. In Unity Editor, exiting Play Mode or triggering a domain reload fires `ScriptableObject.OnDisable()` outside Play Mode, logging `"Destroy may not be called from edit mode! Use DestroyImmediate instead."` and leaking `SoundEmitterPool` GameObjects in the scene hierarchy.

---

### 6. `[D2 / P2]` IL2CPP Call-Site Inlining Bypasses C# Modding / Harmony Hook Targets

Because IL2CPP/C++ inlined small methods before decompilation, several recovered callers execute the callee body inline instead of calling the method (even though the callee method itself still exists and compiles). **BepInEx/Harmony mods patching the callee method will silently fail to trigger from these call sites**:

| Caller (Recovered) | Inlined Callee (Bypassed Hook Target) | Runtime Parity |
| --- | --- | --- |
| `QuestManagerSO.EndStep/EndQuest/EndQuestline` (`Quests/QuestManagerSO.cs:255-326`) | `StepSO.FinishStep()`, `QuestSO.FinishQuest()`, `QuestlineSO.FinishQuestline()` | 1:1 |
| `UIInventory.OnActionButtonClicked/UseItem/EquipItem/CookRecipe` (`UI/UIInventory.cs:270-330`) | `ItemEventChannelSO.RaiseEvent`, `IntEventChannelSO.RaiseEvent` | 1:1 |
| `QuestManagerSO.CheckStepValidity/EndDialogue`, `UIManager`, `UIDialogueChoiceFiller`, `CutsceneTrigger`, `DialogueBehaviour`, `StepController`, `NPCMovementSwitcher` | `*EventChannelSO.RaiseEvent(...)` (direct `OnEventRaised?.Invoke(...)`) | 1:1 |
| `AudioCue.StopAudioCue/FinishAudioCue` (`Audio/AudioCue.cs:46-88`) | `AudioCueEventChannelSO.RaiseStopEvent`, `RaiseFinishEvent` | 1:1 |
| `MenuSelectionHandler.AllowsSubmit` (`UI/MenuSelectionHandler.cs:99-109`) | `InputReader.LeftMouseDown()` (direct `Mouse.current.leftButton.isPressed`) | 1:1 |
| `SaveSystem.SaveSettings/SaveDataToDisk` (`SaveSystem/SaveSystem.cs:96,122-133`) | `Save.SaveSettings(SettingsSO)`, `Save.ToJson()` | 1:1 |
| `AudioManager.SetGroupVolume/GetGroupVolume/TimelineInterruptsMusic` (`Audio/AudioManager.cs:104-174`) | `NormalizedToMixerValue`, `MixerValueToNormalized`, `StopMusic` | 1:1 |
| `MultiInputButton.OnSubmit` (`UI/MultiInputButton.cs:53-83`) | `base.OnSubmit(eventData)` + `Button.OnFinishSubmit` coroutine re-emitted inline | 1:1 |
| `FadeChannelSO.FadeIn/FadeOut` (`Events/FadeChannelSO.cs:18-32`) | `FadeChannelSO.Fade(bool, float, Color)` | 1:1 |

---

### 7. `[D2 / P2]` `DialogueDataSO` Stripped `#if UNITY_EDITOR` Localization Auto-Sync + Missing `QuestEditorWindow`

- **Upstream**: `Dialogues/DialogueDataSO.cs:55-89,144-208`, `Quests/Editor/{QuestEditorWindow,DialoguePreview,LocalizationUtils}.cs`, `Dialogues/Editor/CustomMetadata.cs`
- **Recovered**: `Assembly-CSharp/Dialogues/{DialogueDataSO,Line,Choice,DialogueType,ChoiceActionType}.cs`

In upstream, `DialogueDataSO.OnEnable()` (wrapped in `#if UNITY_EDITOR`) invokes `SetDialogueLines(this.name)` -> `new Line("D{i}-{name}")`, which queries the `"Questline Dialogue"` `StringTableCollection` and rebuilds `_lines`, actor IDs, and choices from Localization `Comment` metadata. All of this was stripped from IL2CPP alongside the 724-line `QuestEditorWindow.cs`.

- **Runtime**: 100% intact (all dialogue lines and choices are serialized directly into the `.asset` files).
- **Editor authoring**: Modders creating new dialogues must populate `DialogueDataSO._lines` manually in the Inspector rather than auto-importing from string tables or editing in `QuestEditorWindow`.

---

### 8. `[D1 / P2]` All 45 Active `[CreateAssetMenu(...)]` Attributes Lost Named Arguments

Across the 17 audited domains, **45 of 45 active `[CreateAssetMenu(...)]` attributes** lost their `menuName`, `fileName`, and `order` parameters (becoming bare `[CreateAssetMenu]`):
- Example: `[CreateAssetMenu(fileName = "Item", menuName = "Inventory/Item")]` -> `[CreateAssetMenu]` (`ItemSO.cs:7`).
- Affected domains: `Events/` (21), `Inventory/` (6), `SceneManagement/` (5), `Audio/` (4), `Quests/` (3), `Dialogues/` (2), `Pool/` (2), `UI/` (1), `RuntimeAnchors/` (1), `Systems/` (1) *(note: `QuestManagerSO` had `[CreateAssetMenu]` commented out in upstream too)*.
- **Impact**: Unity still allows creating every SO asset, but all 45 entries flatten to the root `Assets -> Create` menu under raw C# class names instead of organized submenus (`Events/...`, `Inventory/...`, `Quests/...`, `Audio/...`).

---

### 9. `[D1 / P1]` Stripped Inspector Attributes, Editor-Only Callbacks & Missing `Editor/` Tooling

#### Lost Attributes Across 148 Matched Runtime Files
| Attribute | Lost Count | Authoring Impact |
| --- | ---: | --- |
| `[Header(...)]` | 52 | Inspector sections flattened (e.g., `UIManager` lost 7 headers, `StepController` 4) |
| `[Tooltip(...)]` | 23 | Hover help removed (`ItemSO` 6, `StepSO` 6, `AudioManager` 5) |
| `[Range(...)]` | 12 | Sliders & bounds lost (`AudioConfigurationSO` 9, `AudioManager` 3) — allows typing out-of-range values |
| `[FormerlySerializedAs]` | 5 | `UISetButtonNavigation` (2), `UISettingsGraphicsComponent` (2), `QuestManagerSO` (1) — harmless for recovered assets |
| `[RequireComponent]` | 3 | `AudioConfigApplier`, `AudioCueOnTriggerEnter`, `SoundEmitter` won't auto-add `AudioSource`/`AudioCue` |
| `[AddComponentMenu]` | 3 | `MultiInputButton`, `MultiInputSelectableElement`, `ClickToPlaceHelper` |
| `[ContextMenu]` | 1 | `NPCMovementSwitcher.SwitchMovement` lost Inspector context trigger |

#### Remaining `#if UNITY_EDITOR` Stripping (Low Impact)
- `EditorTools/MonoBehaviours/LightmapScaleSetter.cs:11-22`: `OnValidate()` stripped (component is now a data-only stub holding `_lightmapScale`).
- `EditorTools/MonoBehaviours/ClickToPlace/ClickToPlaceHelper.cs:40-42`: `Undo.RecordObject(...)` stripped (click-to-place still works, just not undoable; custom editor `ClickToPlaceHelperEditor.cs` also absent).
- `Quests/ScriptableObjects/{QuestSO,QuestlineSO,StepSO}.cs`: `GetPath()` helper stripped (only called by missing `QuestEditorWindow`).

#### Categorization of All 25 Missing `Editor/` Files (Expected IL2CPP Exclusions)
| Category | Files | Authoring Pain Assessment |
| --- | ---: | --- |
| `ReadOnlyDrawer.cs` (`EditorTools/Attributes/ReadOnlyAttribute/Editor/`) | 1 | **`P1`** — `[ReadOnly]` attribute exists on 9+ runtime fields (`GameStateSO`, `MenuSelectionHandler`, `RuntimeAnchorBase`, `PathStorageSO`, `UIInventoryTab`), but without its `PropertyDrawer`, those fields are editable in Inspector |
| Quest & Dialogue Editor (`Quests/Editor/*`, `Dialogues/Editor/CustomMetadata.cs`) | 4 | **`P2`** — No visual quest/dialogue graph window; manual Inspector editing works |
| `Localization/Editor/{LocalizeComponent_TMProFont,LocalizeTMProFontEvent}.cs` | 2 | **`P1`** — Context menu shortcut to wire TMPro font localization; note both files lived in `Editor/` and imported `UnityEditor.Localization`, so neither shipped in runtime builds |
| Level-design Editor utilities (`Pathway/*` (5), `SceneSelector/*` (5), `ReplaceObject_*/*` (5), `ScriptableObjectBrowser` (1), `CustomBaseEditor` (1), `ClickToPlaceHelperEditor` (1)) | 18 | **`P1`** — Pure Unity Editor convenience windows/gizmos/handles; zero impact on runtime or C# modding |

---

### 10. `[D2 / P0]` Beneficial Reconstructor Deltas & Faithful Upstream-Bug Preservation

- **`AudioManager.OnDestroy()` (`Assembly-CSharp/Audio/AudioManager.cs:77`) — Beneficial LLM fix (`D2/P0`)**: Upstream (`Audio/AudioManager.cs:59-70`) subscribed `_musicEventChannel.OnAudioCueStopRequested += StopMusic` in `OnEnable()` but forgot to unsubscribe it in `OnDestroy()` (confirmed absent in `cpp2il/Assembly-CSharp/AudioManager.cs`). The LLM reconstructor added the matching `-=` unsubscribe.
- **`FileManager.LoadFromFile()` (`Assembly-CSharp/SaveSystem/FileManager.cs:24-44`) — Safer exception handling (`D2/P0`)**: Upstream created a missing save file (`File.WriteAllText(fullPath, "")`) *before* entering `try`; recovered code moves it *inside* `try`, safely returning `false` on I/O or permission errors.
- **Proof of clean-room binary fidelity (upstream bugs faithfully preserved)**:
  - `UISettingsAudioComponent.Setup()` (`Assembly-CSharp/UI/UISettingsAudioComponent.cs:66-72`) reproduces upstream's swapped assignment (`_musicVolume = sfxVolume; _sfxVolume = musicVolume;`) from `Systems/Settings/UISettingsAudioComponent.cs:55-56`.
  - `AudioCueEventChannelSO.RaiseFinishEvent()` (`Assembly-CSharp/Events/AudioCueEventChannelSO.cs:40-49`) reproduces upstream's copy-paste guard checking `OnAudioCueStopRequested == null` before invoking `OnAudioCueFinishRequested` (`Events/ScriptableObjects/AudioCueEventChannelSO.cs:54-56`).
  - `UISettingItemFiller.SetNavigation()` (`Assembly-CSharp/UI/UISettingItemFiller.cs:109-116`) reproduces upstream's duplicate `if (buttonToSelectOnDown != null)` guard (`UI/Settings/UISettingItemFiller.cs:76-79`).

---

## Audit of Extra Recovered Assemblies & Folders

| Recovered Location | Files | Origin & Assessment |
| --- | ---: | --- |
| `Assembly-CSharp/UOP1/{Pool,Factory}/` | 5 | Exact match for upstream `Pool/{IPool,PoolSO,ComponentPoolSO}.cs` and `Factory/{IFactory,FactorySO}.cs` (placed by namespace). |
| `Assembly-CSharp/DG/Tweening/` | 5 | DOTween Unity integration modules (`DOTweenCYInstruction`, `DOTweenModuleAudio`, `DOTweenModuleUI`, `DOTweenModuleUnityVersion`, `DOTweenModuleUtils`) compiled into `Assembly-CSharp` alongside `Assets/Plugins/DOTween.dll`. Clean separation, no duplicate types with `DOTween.dll`. (`DOTweenCYInstruction` & `DOTweenModuleUtils` carry `Notes = 1`, no runtime errors found.) |
| `Assembly-CSharp/Properties/AssemblyInfo.cs` | 1 | Benign decompiler assembly attributes (`RuntimeCompatibility`, `AssemblyVersion("0.0.0.0")`). |
| `Assembly-CSharp/Events/BoolEvent.cs` & `Assembly-CSharp/StateMachine/AudioCue*Action.cs` | 4 | Split-out top-level types from `BoolEventChannelSO.cs` and `AudioCueEventChannelSO.cs`. Compiles cleanly; minor organizational quirk (`AudioCue*Action` delegates landed in `StateMachine/`). |
| `Assembly-CSharp/SceneManagement/{AreaLoad,MazeLoadManager,SceneLoadScript,SceneUnloadScript}.cs` | 4 | Upstream community whiteboxing scripts (`Assets/Scenes/Whiteboxing/Community/...`) compiled into `Assembly-CSharp`; unused in shipping scenes. |

---

## Recommended Priority Fix List

1. **[P3 — Fix immediately]** Restore `if (ingredients == null) return null;` in `Assembly-CSharp/Inventory/InventorySO.cs:104` to eliminate the Inventory UI `NullReferenceException` crash on non-recipe items.
2. **[P3 — Editor authoring]** Restore `#if UNITY_EDITOR void OnValidate()` GUID population in `Assembly-CSharp/Events/SerializableScriptableObject.cs` so modders can author new items, quests, steps, and locations without silent save/Addressables corruption.
3. **[P2 — Runtime/Editor]** Restore `if (_currentlyLoadedScene.sceneReference.OperationHandle.IsValid())` in `Assembly-CSharp/SceneManagement/SceneLoader.cs:114` (and optionally restore `#if UNITY_EDITOR` cold-start support in `EditorColdStartup.cs` + `SceneLoader.cs` for Play-from-any-scene workflow).
4. **[P2 — Timeline authoring]** Restore `[TrackClipType(typeof(DialogueClip))]` on `Assembly-CSharp/Cutscenes/DialogueTrack.cs:7`.
5. **[P2 — Editor lifecycle]** Restore `#if UNITY_EDITOR DestroyImmediate(_poolRoot.gameObject); #else Destroy(_poolRoot.gameObject); #endif` in `Assembly-CSharp/UOP1/Pool/ComponentPoolSO.cs:64`.
6. **[P1 — Editor UX]** Optionally add a 15-line `ReadOnlyDrawer.cs` in an `Editor/` folder and restore `[CreateAssetMenu(menuName = "...")]` paths for cleaner mod authoring.

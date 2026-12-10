using BepInEx.Logging;
using HarmonyLib;
using TMPro;
using UnityEngine.Localization.Components;

namespace Sfm.Mods.ChefsWardrobe;

internal static class WardrobePatches
{
    private const string HarmonyId = PluginInfo.Guid;

    private static Harmony? _harmony;
    private static ManualLogSource? _logger;
    private static WardrobeConfig? _config;
    private static WardrobeInventoryRegistry? _registry;
    private static WardrobeEquipmentManager? _equipmentManager;
    private static WardrobeCombatEffects? _combatEffects;

    private static UIInventory? _activeInventoryUi;
    private static ItemSO? _lastInspectedItem;

    internal static void Install(
        WardrobeConfig config,
        WardrobeInventoryRegistry registry,
        WardrobeEquipmentManager equipmentManager,
        WardrobeCombatEffects combatEffects,
        ManualLogSource logger)
    {
        if (_harmony is not null)
            return;

        _config = config;
        _registry = registry;
        _equipmentManager = equipmentManager;
        _combatEffects = combatEffects;
        _logger = logger;

        _harmony = new Harmony(HarmonyId);

        // Note: InventoryManager.EquipItemEventRaised is an empty stub in vanilla IL2CPP and is
        // COMDAT-folded (/OPT:ICF) with unrelated empty methods, so we hook UIInventory.OnActionButtonClicked
        // (unique non-empty body) instead.
        PatchMethod(
            typeof(UIInventory),
            nameof(UIInventory.OnActionButtonClicked),
            prefix: nameof(OnActionButtonClickedPrefix));

        PatchMethod(
            typeof(InventoryManager),
            nameof(InventoryManager.AddItem),
            postfix: nameof(OnInventoryManagerAddItemPostfix));

        PatchMethod(
            typeof(InventorySO),
            nameof(InventorySO.Init),
            postfix: nameof(OnInventoryInitPostfix));

        PatchMethod(
            typeof(UIInventory),
            nameof(UIInventory.FillInventory),
            prefix: nameof(OnFillInventoryPrefix));

        PatchMethod(
            typeof(UIInventory),
            nameof(UIInventory.InspectItem),
            prefix: nameof(OnInspectItemPrefix));

        PatchMethod(
            typeof(UIInspectorDescription),
            nameof(UIInspectorDescription.FillDescription),
            prefix: nameof(OnFillDescriptionPrefix));

        PatchMethod(
            typeof(UIActionButton),
            nameof(UIActionButton.FillInventoryButton),
            prefix: nameof(OnFillInventoryButtonPrefix),
            postfix: nameof(OnFillInventoryButtonPostfix));

        PatchMethod(
            typeof(SaveSystem),
            nameof(SaveSystem.SaveDataToDisk),
            prefix: nameof(OnSaveDataToDiskPrefix),
            finalizer: nameof(OnSaveDataToDiskFinalizer));

        PatchMethod(
            typeof(SaveSystem),
            nameof(SaveSystem.LoadSaveDataFromDisk),
            postfix: nameof(OnLoadSaveDataFromDiskPostfix));

        PatchMethod(
            typeof(Damageable),
            nameof(Damageable.ReceiveAnAttack),
            prefix: nameof(OnDamageableReceiveAnAttackPrefix));

        _logger.LogInfo("Installed Chef's Wardrobe Harmony hooks.");
    }

    internal static void Uninstall()
    {
        _harmony?.UnpatchSelf();
        _harmony = null;
        _activeInventoryUi = null;
        _lastInspectedItem = null;
    }

    internal static void RefreshActiveInspectorUi()
    {
        if (_activeInventoryUi == null || _lastInspectedItem == null || _registry is null || _config is null)
            return;

        if (!_registry.TryGetDefinition(_lastInspectedItem, out var def))
            return;

        if (_activeInventoryUi._inspectorPanel != null
            && _activeInventoryUi._inspectorPanel._inspectorDescription != null)
        {
            ApplyWardrobeDescription(_activeInventoryUi._inspectorPanel._inspectorDescription, def);
        }

        if (_activeInventoryUi._actionButton != null)
            ApplyWardrobeActionButtonLabel(_activeInventoryUi._actionButton, def);
    }

    private static void PatchMethod(
        Type targetType,
        string methodName,
        string? prefix = null,
        string? postfix = null,
        string? finalizer = null)
    {
        var target = AccessTools.Method(targetType, methodName);
        if (target is null)
        {
            _logger?.LogError($"Failed to locate {targetType.Name}.{methodName} for Harmony patch.");
            return;
        }

        var prefixMethod = prefix is not null
            ? new HarmonyMethod(AccessTools.Method(typeof(WardrobePatches), prefix))
            : null;
        var postfixMethod = postfix is not null
            ? new HarmonyMethod(AccessTools.Method(typeof(WardrobePatches), postfix))
            : null;
        var finalizerMethod = finalizer is not null
            ? new HarmonyMethod(AccessTools.Method(typeof(WardrobePatches), finalizer))
            : null;

        _harmony?.Patch(target, prefix: prefixMethod, postfix: postfixMethod, finalizer: finalizerMethod);
    }

    private static bool OnActionButtonClickedPrefix(UIInventory __instance)
    {
        try
        {
            if (_config is null || !_config.Enabled || _registry is null || _equipmentManager is null)
                return true;

            if (__instance == null || __instance._availableItemSlots == null)
                return true;

            var selectedIndex = __instance.selectedItemId;
            if (selectedIndex < 0 || selectedIndex >= __instance._availableItemSlots.Count)
                return true;

            var slot = __instance._availableItemSlots[selectedIndex];
            if (slot == null || slot.currentItem == null)
                return true;

            var item = slot.currentItem.Item;
            if (item == null || !_registry.TryGetDefinition(item, out var def))
                return true;

            _activeInventoryUi = __instance;
            _lastInspectedItem = item;

            var equipped = _config.ToggleEquipped(def);
            _equipmentManager.PlayEquipChime();
            RefreshActiveInspectorUi();

            _logger?.LogInfo(equipped
                ? $"Equipped '{def.DisplayName}' via Customization Tab."
                : $"Unequipped '{def.DisplayName}' via Customization Tab.");

            return false;
        }
        catch (Exception ex)
        {
            _logger?.LogError($"UIInventory.OnActionButtonClicked hook failed: {ex}");
            return true;
        }
    }

    private static void OnInventoryManagerAddItemPostfix(ItemSO item)
    {
        try
        {
            if (_config is null || !_config.Enabled || _registry is null || _equipmentManager is null)
                return;

            if (!_registry.TryGetDefinition(item, out var def))
                return;

            var newlyUnlocked = _config.MarkUnlocked(def.Id);
            _config.SetSlot(def.Slot, def.Id);
            _equipmentManager.PlayEquipChime();

            if (newlyUnlocked)
                _logger?.LogInfo($"Collected and equipped Chef's Wardrobe item '{def.DisplayName}'.");
        }
        catch (Exception ex)
        {
            _logger?.LogError($"InventoryManager.AddItem hook failed: {ex}");
        }
    }

    private static void OnInventoryInitPostfix(InventorySO __instance)
    {
        try
        {
            _registry?.SyncInventory(__instance);
        }
        catch (Exception ex)
        {
            _logger?.LogError($"InventorySO.Init hook failed: {ex}");
        }
    }

    private static void OnFillInventoryPrefix(UIInventory __instance)
    {
        try
        {
            _activeInventoryUi = __instance;
            _lastInspectedItem = null;
            _registry?.SyncInventory(__instance._currentInventory, __instance);
        }
        catch (Exception ex)
        {
            _logger?.LogError($"UIInventory.FillInventory hook failed: {ex}");
        }
    }

    private static void OnInspectItemPrefix(UIInventory __instance, ItemSO itemToInspect)
    {
        _activeInventoryUi = __instance;
        _lastInspectedItem = itemToInspect;
    }

    private static bool OnFillDescriptionPrefix(UIInspectorDescription __instance, ItemSO itemToInspect)
    {
        try
        {
            if (_registry is not null && _registry.TryGetDefinition(itemToInspect, out var def))
            {
                ApplyWardrobeDescription(__instance, def);
                return false;
            }

            if (__instance._textName != null)
                __instance._textName.enabled = true;

            if (__instance._textDescription != null)
                __instance._textDescription.enabled = true;

            return true;
        }
        catch (Exception ex)
        {
            _logger?.LogError($"UIInspectorDescription.FillDescription hook failed: {ex}");
            return true;
        }
    }

    private static void OnFillInventoryButtonPrefix(UIActionButton __instance, ItemTypeSO itemType)
    {
        try
        {
            if (__instance._buttonActionText == null || _registry is null)
                return;

            var isWardrobe = _registry.IsWardrobeItem(_lastInspectedItem) || _registry.IsWardrobeItemType(itemType);
            __instance._buttonActionText.enabled = !isWardrobe;
        }
        catch (Exception ex)
        {
            _logger?.LogError($"UIActionButton.FillInventoryButton prefix failed: {ex}");
        }
    }

    private static void OnFillInventoryButtonPostfix(UIActionButton __instance)
    {
        try
        {
            if (_registry is null || !_registry.TryGetDefinition(_lastInspectedItem, out var def))
                return;

            ApplyWardrobeActionButtonLabel(__instance, def);
        }
        catch (Exception ex)
        {
            _logger?.LogError($"UIActionButton.FillInventoryButton postfix failed: {ex}");
        }
    }

    private static void OnSaveDataToDiskPrefix(SaveSystem __instance, out List<ItemStack>? __state)
    {
        __state = null;

        try
        {
            var inventory = __instance._playerInventory;
            if (inventory == null || inventory.Items == null || _registry is null)
                return;

            var items = inventory.Items;
            for (var i = items.Count - 1; i >= 0; i--)
            {
                var stack = items[i];
                if (stack == null || stack.Item == null || !_registry.IsWardrobeItem(stack.Item))
                    continue;

                __state ??= [];
                __state.Add(stack);
                items.RemoveAt(i);
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError($"SaveSystem.SaveDataToDisk prefix failed: {ex}");
        }
    }

    private static void OnSaveDataToDiskFinalizer(SaveSystem __instance, List<ItemStack>? __state)
    {
        if (__state is null || __state.Count == 0)
            return;

        try
        {
            var inventory = __instance._playerInventory;
            if (inventory == null || inventory.Items == null)
                return;

            for (var i = __state.Count - 1; i >= 0; i--)
                inventory.Items.Add(__state[i]);
        }
        catch (Exception ex)
        {
            _logger?.LogError($"SaveSystem.SaveDataToDisk finalizer failed: {ex}");
        }
    }

    private static void OnLoadSaveDataFromDiskPostfix(SaveSystem __instance, bool __result)
    {
        if (!__result)
            return;

        try
        {
            var stacks = __instance.saveData?._itemStacks;
            if (stacks == null)
                return;

            var removed = 0;
            for (var i = stacks.Count - 1; i >= 0; i--)
            {
                var stack = stacks[i];
                if (stack != null && WardrobeCatalog.IsWardrobeGuid(stack.itemGuid))
                {
                    stacks.RemoveAt(i);
                    removed++;
                }
            }

            if (removed > 0)
                _logger?.LogWarning($"Stripped {removed} legacy Chef's Wardrobe item GUID(s) from save data before Addressables load.");
        }
        catch (Exception ex)
        {
            _logger?.LogError($"SaveSystem.LoadSaveDataFromDisk postfix failed: {ex}");
        }
    }

    private static void OnDamageableReceiveAnAttackPrefix(Damageable __instance)
    {
        try
        {
            _combatEffects?.OnTargetDamaged(__instance);
        }
        catch (Exception ex)
        {
            _logger?.LogError($"Damageable.ReceiveAnAttack hook failed: {ex}");
        }
    }

    private static void ApplyWardrobeDescription(UIInspectorDescription inspector, WardrobeItemDefinition def)
    {
        var isEquipped = _config?.IsEquipped(def) == true;
        var description = isEquipped
            ? $"{def.Description}\n\n[Equipped]"
            : def.Description;

        if (inspector._textName != null)
        {
            inspector._textName.enabled = false;
            SetLocalizedLabelText(inspector._textName, def.DisplayName);
            inspector._textName.gameObject.SetActive(true);
        }

        if (inspector._textDescription != null)
        {
            inspector._textDescription.enabled = false;
            SetLocalizedLabelText(inspector._textDescription, description);
            inspector._textDescription.gameObject.SetActive(true);
        }

        if (inspector._textHealthRestoration != null)
            inspector._textHealthRestoration.text = string.Empty;
    }

    private static void ApplyWardrobeActionButtonLabel(UIActionButton button, WardrobeItemDefinition def)
    {
        if (button._buttonActionText == null)
            return;

        button._buttonActionText.enabled = false;
        var label = _config?.IsEquipped(def) == true ? "Unequip" : "Equip";
        SetLocalizedLabelText(button._buttonActionText, label);
    }

    private static void SetLocalizedLabelText(LocalizeStringEvent localizeEvent, string value)
    {
        var tmp = localizeEvent.GetComponent<TMP_Text>() ?? localizeEvent.GetComponentInChildren<TMP_Text>(true);
        if (tmp != null)
        {
            tmp.text = value;
            return;
        }

        localizeEvent.OnUpdateString?.Invoke(value);
    }
}

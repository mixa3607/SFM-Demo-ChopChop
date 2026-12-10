using BepInEx.Logging;
using UnityEngine;
using UnityEngine.Localization;

namespace Sfm.Mods.ChefsWardrobe;

internal sealed class WardrobeInventoryRegistry
{
    private static readonly Color CustomizationCardColor = new(0.8584906f, 0.6687433f, 0.74477065f, 1f);

    private readonly WardrobeConfig _config;
    private readonly WardrobeAssets _assets;
    private readonly ManualLogSource _logger;

    private readonly Dictionary<string, ItemSO> _itemsById = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<IntPtr, WardrobeItemDefinition> _definitionsByPtr = new();

    private ItemTypeSO? _customizationItemType;
    private InventoryTabSO? _customizationTab;

    internal WardrobeInventoryRegistry(WardrobeConfig config, WardrobeAssets assets, ManualLogSource logger)
    {
        _config = config;
        _assets = assets;
        _logger = logger;
    }

    internal bool EnsureItemsCreated(UIInventory? uiInventoryHint = null)
    {
        _assets.EnsureLoaded();
        ResolveCustomizationTab(uiInventoryHint);
        ResolveCustomizationItemType();

        if (_customizationItemType == null)
            return false;

        if (_customizationTab != null && _customizationItemType._tabType != _customizationTab)
            _customizationItemType._tabType = _customizationTab;

        foreach (var def in WardrobeCatalog.All)
        {
            if (_itemsById.TryGetValue(def.Id, out var existing) && existing != null)
            {
                if (existing._itemType != _customizationItemType)
                    existing._itemType = _customizationItemType;

                if (existing._previewImage == null)
                    existing._previewImage = _assets.GetIcon(def.IconAssetName);

                continue;
            }

            var item = ScriptableObject.CreateInstance<ItemSO>();
            item.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            item.name = def.Id;
            item._guid = def.ItemGuid;
            item._itemType = _customizationItemType;
            item._previewImage = _assets.GetIcon(def.IconAssetName);
            item._healthResorationValue = 0;
            item._IsLocalized_k__BackingField = false;

            _itemsById[def.Id] = item;
            _definitionsByPtr[item.Pointer] = def;
        }

        return _itemsById.Count == WardrobeCatalog.All.Count;
    }

    internal ItemSO? GetOrCreateItem(string itemId)
    {
        EnsureItemsCreated();
        return _itemsById.TryGetValue(itemId, out var item) && item != null ? item : null;
    }

    internal void SyncInventory(InventorySO? inventory, UIInventory? uiInventoryHint = null)
    {
        if (inventory == null)
            return;

        if (!EnsureItemsCreated(uiInventoryHint))
            return;

        if (inventory.Items == null)
            return;

        foreach (var def in WardrobeCatalog.All)
        {
            if (!_itemsById.TryGetValue(def.Id, out var item) || item == null)
                continue;

            var shouldHave = _config.ShouldAppearInInventory(def.Id);
            var currentlyHas = inventory.Contains(item);

            if (shouldHave && !currentlyHas)
                inventory.Add(item);
            else if (!shouldHave && currentlyHas)
                inventory.Remove(item, inventory.Count(item));
        }
    }

    internal void SyncAllLoadedInventories()
    {
        var inventories = Resources.FindObjectsOfTypeAll<InventorySO>();
        if (inventories == null)
            return;

        foreach (var inventory in inventories)
        {
            if (inventory != null)
                SyncInventory(inventory);
        }
    }

    internal bool TryGetDefinition(ItemSO? item, out WardrobeItemDefinition definition)
    {
        if (item == null)
        {
            definition = null!;
            return false;
        }

        if (_definitionsByPtr.TryGetValue(item.Pointer, out definition!))
            return true;

        return WardrobeCatalog.TryGetByGuid(item._guid, out definition);
    }

    internal bool IsWardrobeItem(ItemSO? item) => TryGetDefinition(item, out _);

    internal bool IsWardrobeItemType(ItemTypeSO? itemType) =>
        itemType != null
        && (_customizationItemType != null && itemType == _customizationItemType
            || itemType.ActionType == ItemInventoryActionType.Equip);

    private void ResolveCustomizationTab(UIInventory? uiInventoryHint)
    {
        if (_customizationTab != null)
            return;

        if (uiInventoryHint != null && uiInventoryHint._tabTypesList != null)
        {
            var tabs = uiInventoryHint._tabTypesList;
            for (var i = 0; i < tabs.Count; i++)
            {
                var tab = tabs[i];
                if (tab != null && tab.TabType == InventoryTabType.Customization)
                {
                    _customizationTab = tab;
                    _logger.LogInfo($"Bound Chef's Wardrobe to live CustomizationTab '{tab.name}' via UIInventory.");
                    return;
                }
            }
        }

        var loadedTabs = Resources.FindObjectsOfTypeAll<InventoryTabSO>();
        if (loadedTabs == null)
            return;

        foreach (var tab in loadedTabs)
        {
            if (tab != null && tab.TabType == InventoryTabType.Customization)
            {
                _customizationTab = tab;
                _logger.LogInfo($"Bound Chef's Wardrobe to live CustomizationTab '{tab.name}'.");
                return;
            }
        }
    }

    private void ResolveCustomizationItemType()
    {
        if (_customizationItemType != null)
            return;

        var loadedTypes = Resources.FindObjectsOfTypeAll<ItemTypeSO>();
        if (loadedTypes != null)
        {
            foreach (var itemType in loadedTypes)
            {
                if (itemType == null || itemType.ActionType != ItemInventoryActionType.Equip)
                    continue;

                _customizationItemType = itemType;
                if (_customizationTab == null && itemType.TabType != null)
                    _customizationTab = itemType.TabType;

                _logger.LogInfo($"Reusing live Equip ItemTypeSO '{itemType.name}'.");
                return;
            }
        }

        var runtimeType = ScriptableObject.CreateInstance<ItemTypeSO>();
        runtimeType.hideFlags |= HideFlags.DontUnloadUnusedAsset;
        runtimeType.name = "SfmWardrobe_CharacterCustomization";
        runtimeType._actionType = ItemInventoryActionType.Equip;
        runtimeType._type = itemInventoryType.Customisation;
        runtimeType._typeColor = CustomizationCardColor;
        runtimeType._tabType = _customizationTab;
        runtimeType._actionName = new LocalizedString();

        _customizationItemType = runtimeType;
        _logger.LogInfo("Created runtime Equip ItemTypeSO for Chef's Wardrobe Customization Tab.");
    }
}

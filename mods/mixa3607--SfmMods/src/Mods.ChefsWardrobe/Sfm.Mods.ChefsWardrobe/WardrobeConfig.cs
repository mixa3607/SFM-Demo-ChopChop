using BepInEx.Configuration;
using UnityEngine;

namespace Sfm.Mods.ChefsWardrobe;

internal sealed class WardrobeConfig
{
    private readonly ConfigEntry<bool> _enabled;
    private readonly ConfigEntry<bool> _grantAllInInventory;
    private readonly ConfigEntry<bool> _spawnBeachPickups;
    private readonly ConfigEntry<KeyCode> _cycleGearKey;
    private readonly ConfigEntry<float> _sfxVolume;
    private readonly ConfigEntry<string> _equippedHat;
    private readonly ConfigEntry<string> _equippedWeapon;
    private readonly ConfigEntry<string> _unlockedItems;

    private readonly HashSet<string> _unlockedSet = new(StringComparer.OrdinalIgnoreCase);
    private bool _suppressEvents;

    internal WardrobeConfig(ConfigFile config)
    {
        _enabled = config.Bind(
            "General",
            "Enabled",
            true,
            "Enable Chef's Wardrobe equipment, customization tab items, combat effects, and Beach pickups.");

        _grantAllInInventory = config.Bind(
            "General",
            "GrantAllInInventory",
            true,
            "Automatically grant all 4 Wardrobe items in the Customization Tab on load (disable to require collecting Beach pickups).");

        _spawnBeachPickups = config.Bind(
            "General",
            "SpawnBeachPickups",
            true,
            "Spawn glowing world pickups on the Beach for any uncollected Wardrobe items.");

        _cycleGearKey = config.Bind(
            "General",
            "CycleGearKey",
            KeyCode.F7,
            "Hotkey to cycle through Chef's Wardrobe hat and weapon combinations (None to disable).");

        _sfxVolume = config.Bind(
            "General",
            "SfxVolume",
            0.85f,
            new ConfigDescription(
                "Volume multiplier for equip chimes and pan/cleaver clang audio.",
                new AcceptableValueRange<float>(0f, 1f)));

        _equippedHat = config.Bind(
            "Equipment",
            "EquippedHat",
            WardrobeCatalog.GoldenToqueId,
            new ConfigDescription(
                "Currently equipped head accessory.",
                new AcceptableValueList<string>(
                    WardrobeCatalog.NoneId,
                    WardrobeCatalog.GoldenToqueId,
                    WardrobeCatalog.FlamingPepperCrownId)));

        _equippedWeapon = config.Bind(
            "Equipment",
            "EquippedWeapon",
            WardrobeCatalog.GoldenCleaverId,
            new ConfigDescription(
                "Currently equipped weapon replacing Hamlet's walking cane.",
                new AcceptableValueList<string>(
                    WardrobeCatalog.NoneId,
                    WardrobeCatalog.GoldenCleaverId,
                    WardrobeCatalog.CastIronPanId)));

        _unlockedItems = config.Bind(
            "Progress",
            "UnlockedItems",
            string.Empty,
            "Comma-separated list of Wardrobe item IDs collected from Beach pickups.");

        ParseUnlockedItems();

        _enabled.SettingChanged += (_, _) => RaiseIfNotSuppressed(EnabledChanged);
        _grantAllInInventory.SettingChanged += (_, _) => RaiseIfNotSuppressed(InventoryPolicyChanged);
        _spawnBeachPickups.SettingChanged += (_, _) => RaiseIfNotSuppressed(PickupPolicyChanged);
        _equippedHat.SettingChanged += (_, _) => RaiseIfNotSuppressed(EquipmentChanged);
        _equippedWeapon.SettingChanged += (_, _) => RaiseIfNotSuppressed(EquipmentChanged);
        _unlockedItems.SettingChanged += (_, _) =>
        {
            ParseUnlockedItems();
            RaiseIfNotSuppressed(InventoryPolicyChanged);
        };
    }

    internal event Action? EnabledChanged;

    internal event Action? EquipmentChanged;

    internal event Action? InventoryPolicyChanged;

    internal event Action? PickupPolicyChanged;

    internal bool Enabled => _enabled.Value;

    internal bool GrantAllInInventory => _grantAllInInventory.Value;

    internal bool SpawnBeachPickups => _spawnBeachPickups.Value;

    internal KeyCode CycleGearKey => _cycleGearKey.Value;

    internal float SfxVolume => Mathf.Clamp01(_sfxVolume.Value);

    internal string EquippedHatId => WardrobeCatalog.NormalizeSlotId(_equippedHat.Value, WardrobeSlot.Hat);

    internal string EquippedWeaponId => WardrobeCatalog.NormalizeSlotId(_equippedWeapon.Value, WardrobeSlot.Weapon);

    internal bool IsEquipped(WardrobeItemDefinition definition) =>
        definition.Slot switch
        {
            WardrobeSlot.Hat => string.Equals(EquippedHatId, definition.Id, StringComparison.OrdinalIgnoreCase),
            WardrobeSlot.Weapon => string.Equals(EquippedWeaponId, definition.Id, StringComparison.OrdinalIgnoreCase),
            _ => false,
        };

    internal bool IsUnlocked(string itemId) => _unlockedSet.Contains(itemId);

    internal bool ShouldAppearInInventory(string itemId) => Enabled && (GrantAllInInventory || IsUnlocked(itemId));

    internal bool MarkUnlocked(string itemId)
    {
        if (!WardrobeCatalog.TryGetById(itemId, out var def))
            return false;

        if (!_unlockedSet.Add(def.Id))
            return false;

        WriteUnlockedItems();
        return true;
    }

    internal bool ToggleEquipped(WardrobeItemDefinition definition)
    {
        var currentlyEquipped = IsEquipped(definition);
        var nextId = currentlyEquipped ? WardrobeCatalog.NoneId : definition.Id;
        SetSlot(definition.Slot, nextId);
        return !currentlyEquipped;
    }

    internal void SetSlot(WardrobeSlot slot, string itemId)
    {
        var normalized = WardrobeCatalog.NormalizeSlotId(itemId, slot);
        _suppressEvents = true;
        try
        {
            if (slot == WardrobeSlot.Hat)
                _equippedHat.Value = normalized;
            else
                _equippedWeapon.Value = normalized;
        }
        finally
        {
            _suppressEvents = false;
        }

        EquipmentChanged?.Invoke();
    }

    internal (string HatId, string WeaponId) CycleGearCombo()
    {
        var currentHat = EquippedHatId;
        var currentWeapon = EquippedWeaponId;
        var presets = WardrobeCatalog.CyclePresets;

        var currentIndex = -1;
        for (var i = 0; i < presets.Length; i++)
        {
            if (string.Equals(presets[i].HatId, currentHat, StringComparison.OrdinalIgnoreCase)
                && string.Equals(presets[i].WeaponId, currentWeapon, StringComparison.OrdinalIgnoreCase))
            {
                currentIndex = i;
                break;
            }
        }

        var next = presets[(currentIndex + 1) % presets.Length];

        _suppressEvents = true;
        try
        {
            _equippedHat.Value = next.HatId;
            _equippedWeapon.Value = next.WeaponId;
        }
        finally
        {
            _suppressEvents = false;
        }

        EquipmentChanged?.Invoke();
        return next;
    }

    private void ParseUnlockedItems()
    {
        _unlockedSet.Clear();
        var raw = _unlockedItems.Value;
        if (string.IsNullOrWhiteSpace(raw))
            return;

        var tokens = raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var token in tokens)
        {
            if (WardrobeCatalog.TryGetById(token, out var def))
                _unlockedSet.Add(def.Id);
        }
    }

    private void WriteUnlockedItems()
    {
        var ordered = new List<string>();
        foreach (var def in WardrobeCatalog.All)
        {
            if (_unlockedSet.Contains(def.Id))
                ordered.Add(def.Id);
        }

        _suppressEvents = true;
        try
        {
            _unlockedItems.Value = string.Join(",", ordered);
        }
        finally
        {
            _suppressEvents = false;
        }
    }

    private void RaiseIfNotSuppressed(Action? callback)
    {
        if (!_suppressEvents)
            callback?.Invoke();
    }
}

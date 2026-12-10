namespace Sfm.Mods.ChefsWardrobe;

internal enum WardrobeSlot
{
    Hat,
    Weapon,
}

internal sealed class WardrobeItemDefinition
{
    internal const string GuidPrefix = "sfm_wardrobe_";

    internal WardrobeItemDefinition(
        string id,
        WardrobeSlot slot,
        string displayName,
        string description,
        string prefabAssetName,
        string iconAssetName,
        float pickupPreviewScale)
    {
        Id = id;
        ItemGuid = GuidPrefix + id;
        Slot = slot;
        DisplayName = displayName;
        Description = description;
        PrefabAssetName = prefabAssetName;
        IconAssetName = iconAssetName;
        PickupPreviewScale = pickupPreviewScale;
    }

    internal string Id { get; }

    internal string ItemGuid { get; }

    internal WardrobeSlot Slot { get; }

    internal string DisplayName { get; }

    internal string Description { get; }

    internal string PrefabAssetName { get; }

    internal string IconAssetName { get; }

    internal float PickupPreviewScale { get; }
}

internal static class WardrobeCatalog
{
    internal const string NoneId = "none";
    internal const string GoldenToqueId = "hat_golden_toque";
    internal const string FlamingPepperCrownId = "hat_flaming_pepper_crown";
    internal const string GoldenCleaverId = "weapon_golden_cleaver";
    internal const string CastIronPanId = "weapon_cast_iron_pan";

    internal static readonly IReadOnlyList<WardrobeItemDefinition> All =
    [
        new WardrobeItemDefinition(
            GoldenToqueId,
            WardrobeSlot.Hat,
            "Golden Michelin Toque",
            "Towering gilded chef toque forged for three-star culinary legends.",
            "Hat_GoldenToque",
            "Icon_GoldenToque",
            0.9f),
        new WardrobeItemDefinition(
            FlamingPepperCrownId,
            WardrobeSlot.Hat,
            "Flaming Pepper Crown",
            "Spicy royal circlet crowned with living kitchen flames.",
            "Hat_FlamingPepperCrown",
            "Icon_FlamingPepperCrown",
            0.9f),
        new WardrobeItemDefinition(
            GoldenCleaverId,
            WardrobeSlot.Weapon,
            "Golden Master Cleaver",
            "A gleaming broad cleaver that slices critters with golden sparks.",
            "Weapon_GoldenCleaver",
            "Icon_GoldenCleaver",
            0.75f),
        new WardrobeItemDefinition(
            CastIronPanId,
            WardrobeSlot.Weapon,
            "Cast-Iron Frying Pan",
            "Heavy seasoned skillet. Delivers an unmistakable metallic CLANG!",
            "Weapon_CastIronPan",
            "Icon_CastIronPan",
            0.75f),
    ];

    internal static readonly (string HatId, string WeaponId)[] CyclePresets =
    [
        (GoldenToqueId, GoldenCleaverId),
        (FlamingPepperCrownId, CastIronPanId),
        (GoldenToqueId, CastIronPanId),
        (FlamingPepperCrownId, GoldenCleaverId),
        (NoneId, NoneId),
    ];

    private static readonly Dictionary<string, WardrobeItemDefinition> ById = CreateByIdLookup();
    private static readonly Dictionary<string, WardrobeItemDefinition> ByGuid = CreateByGuidLookup();

    internal static bool TryGetById(string? id, out WardrobeItemDefinition definition)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            definition = null!;
            return false;
        }

        return ById.TryGetValue(id.Trim(), out definition!);
    }

    internal static bool TryGetByGuid(string? guid, out WardrobeItemDefinition definition)
    {
        if (string.IsNullOrWhiteSpace(guid))
        {
            definition = null!;
            return false;
        }

        return ByGuid.TryGetValue(guid.Trim(), out definition!);
    }

    internal static bool IsWardrobeGuid(string? guid) =>
        !string.IsNullOrEmpty(guid)
        && guid.StartsWith(WardrobeItemDefinition.GuidPrefix, StringComparison.OrdinalIgnoreCase);

    internal static string NormalizeSlotId(string? rawId, WardrobeSlot slot)
    {
        if (string.IsNullOrWhiteSpace(rawId))
            return NoneId;

        var trimmed = rawId.Trim();
        if (string.Equals(trimmed, NoneId, StringComparison.OrdinalIgnoreCase))
            return NoneId;

        return TryGetById(trimmed, out var def) && def.Slot == slot ? def.Id : NoneId;
    }

    private static Dictionary<string, WardrobeItemDefinition> CreateByIdLookup()
    {
        var map = new Dictionary<string, WardrobeItemDefinition>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in All)
            map[item.Id] = item;

        return map;
    }

    private static Dictionary<string, WardrobeItemDefinition> CreateByGuidLookup()
    {
        var map = new Dictionary<string, WardrobeItemDefinition>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in All)
            map[item.ItemGuid] = item;

        return map;
    }
}

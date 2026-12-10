using System.Reflection;
using BepInEx.Logging;
using Sfm.Mods.Shared;
using UnityEngine;

namespace Sfm.Mods.ChefsWardrobe;

internal sealed class WardrobeAssets
{
    private const string VfxClangBurstName = "Vfx_ChefClangBurst";
    private const string PickupGlowName = "Pickup_WardrobeGlow";
    private const string SfxPanClangName = "Sfx_PanClang";
    private const string SfxEquipChimeName = "Sfx_EquipChime";

    private readonly ManualLogSource _logger;
    private readonly Dictionary<string, GameObject> _prefabs = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Sprite> _icons = new(StringComparer.OrdinalIgnoreCase);

    private bool _loadAttempted;

    internal WardrobeAssets(ManualLogSource logger)
    {
        _logger = logger;
    }

    internal GameObject? VfxClangBurst { get; private set; }

    internal GameObject? PickupWardrobeGlow { get; private set; }

    internal AudioClip? SfxPanClang { get; private set; }

    internal AudioClip? SfxEquipChime { get; private set; }

    internal bool EnsureLoaded()
    {
        if (_loadAttempted)
            return _prefabs.Count > 0 || _icons.Count > 0 || SfxPanClang != null || SfxEquipChime != null;

        _loadAttempted = true;

        var bundlePath = ModAssetBundleLoader.ResolvePluginAssetPath(
            Assembly.GetExecutingAssembly().Location,
            Path.Combine("assets", "chefs_wardrobe.bundle"));

        var bundle = ModAssetBundleLoader.LoadBundle(bundlePath, _logger);
        if (bundle == null)
            return false;

        foreach (var item in WardrobeCatalog.All)
        {
            var prefab = ModAssetBundleLoader.LoadAsset<GameObject>(bundle, item.PrefabAssetName, _logger);
            if (prefab != null)
                _prefabs[item.PrefabAssetName] = prefab;

            var icon = ModAssetBundleLoader.LoadAsset<Sprite>(bundle, item.IconAssetName, _logger);
            if (icon != null)
                _icons[item.IconAssetName] = icon;
        }

        VfxClangBurst = ModAssetBundleLoader.LoadAsset<GameObject>(bundle, VfxClangBurstName, _logger);
        PickupWardrobeGlow = ModAssetBundleLoader.LoadAsset<GameObject>(bundle, PickupGlowName, _logger);
        SfxPanClang = ModAssetBundleLoader.LoadAsset<AudioClip>(bundle, SfxPanClangName, _logger);
        SfxEquipChime = ModAssetBundleLoader.LoadAsset<AudioClip>(bundle, SfxEquipChimeName, _logger);

        _logger.LogInfo(
            $"Loaded Chef's Wardrobe assets: {_prefabs.Count}/{WardrobeCatalog.All.Count} prefabs, " +
            $"{_icons.Count}/{WardrobeCatalog.All.Count} icons, " +
            $"vfx={(VfxClangBurst != null ? "ok" : "missing")}, " +
            $"glow={(PickupWardrobeGlow != null ? "ok" : "missing")}, " +
            $"sfx={(SfxPanClang != null && SfxEquipChime != null ? "ok" : "partial")}.");

        return true;
    }

    internal GameObject? GetPrefab(string assetName)
    {
        EnsureLoaded();
        return _prefabs.TryGetValue(assetName, out var prefab) && prefab != null ? prefab : null;
    }

    internal Sprite? GetIcon(string assetName)
    {
        EnsureLoaded();
        return _icons.TryGetValue(assetName, out var sprite) && sprite != null ? sprite : null;
    }
}

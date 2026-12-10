using BepInEx.Logging;
using Sfm.Mods.Shared;
using UnityEngine;

namespace Sfm.Mods.ChefsWardrobe;

internal sealed class WardrobeEquipmentManager
{
    private const string HeadBoneName = "HeadTopEnd";
    private const string WeaponBoneName = "WalkingCane";

    private readonly WardrobeConfig _config;
    private readonly WardrobeAssets _assets;
    private readonly ManualLogSource _logger;

    private Protagonist? _boundPlayer;
    private GameObject? _hatInstance;
    private string _attachedHatId = WardrobeCatalog.NoneId;
    private GameObject? _weaponInstance;
    private string _attachedWeaponId = WardrobeCatalog.NoneId;
    private MeshRenderer? _vanillaCaneRenderer;

    internal WardrobeEquipmentManager(WardrobeConfig config, WardrobeAssets assets, ManualLogSource logger)
    {
        _config = config;
        _assets = assets;
        _logger = logger;
    }

    internal bool HasEquippedWeapon =>
        _config.Enabled
        && !string.Equals(_config.EquippedWeaponId, WardrobeCatalog.NoneId, StringComparison.OrdinalIgnoreCase);

    internal void OnPlayerSpawned(Protagonist player)
    {
        if (player == null)
            return;

        ResetPlayerBindings();
        _boundPlayer = player;
        RefreshEquipment(player);
    }

    internal void RefreshEquipment(Protagonist? playerOverride = null)
    {
        var player = playerOverride != null ? playerOverride : _boundPlayer;
        if (player == null)
            player = PlayerSpawnTracker.FindActivePlayer();

        if (player == null)
            return;

        if (_boundPlayer != player)
        {
            ResetPlayerBindings();
            _boundPlayer = player;
        }

        if (!_config.Enabled)
        {
            RemoveHat();
            RemoveWeapon();
            SetVanillaCaneVisible(player, true);
            return;
        }

        _assets.EnsureLoaded();
        ApplyHat(player, _config.EquippedHatId);
        ApplyWeapon(player, _config.EquippedWeaponId);
    }

    internal void PlayEquipChime(Protagonist? playerOverride = null)
    {
        if (!_config.Enabled || _config.SfxVolume <= 0f)
            return;

        _assets.EnsureLoaded();
        var clip = _assets.SfxEquipChime;
        if (clip == null)
            return;

        var player = playerOverride != null ? playerOverride : PlayerSpawnTracker.FindActivePlayer();
        var position = player != null
            ? player.transform.position
            : Camera.main != null
                ? Camera.main.transform.position
                : Vector3.zero;

        AudioSource.PlayClipAtPoint(clip, position, _config.SfxVolume);
    }

    internal void Cleanup()
    {
        var player = _boundPlayer != null ? _boundPlayer : PlayerSpawnTracker.FindActivePlayer();
        RemoveHat();
        RemoveWeapon();
        if (player != null)
            SetVanillaCaneVisible(player, true);

        _boundPlayer = null;
        _vanillaCaneRenderer = null;
    }

    private void ApplyHat(Protagonist player, string desiredHatId)
    {
        if (_hatInstance != null
            && string.Equals(_attachedHatId, desiredHatId, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        RemoveHat();

        if (string.Equals(desiredHatId, WardrobeCatalog.NoneId, StringComparison.OrdinalIgnoreCase))
            return;

        if (!WardrobeCatalog.TryGetById(desiredHatId, out var def) || def.Slot != WardrobeSlot.Hat)
            return;

        var prefab = _assets.GetPrefab(def.PrefabAssetName);
        if (prefab == null)
            return;

        var headBone = PlayerSpawnTracker.FindDeepChild(player.transform, HeadBoneName);
        if (headBone == null)
        {
            _logger.LogWarning($"Could not find '{HeadBoneName}' on player '{player.name}'.");
            return;
        }

        var instance = UnityEngine.Object.Instantiate(prefab, headBone, false);
        instance.name = $"SfmWardrobe_{def.PrefabAssetName}";
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localRotation = Quaternion.identity;
        instance.transform.localScale = Vector3.one;

        DisableColliders(instance);
        SetLayerRecursively(instance, headBone.gameObject.layer);
        ShaderRebinder.RebindGameObject(instance, player.gameObject, _logger);

        _hatInstance = instance;
        _attachedHatId = def.Id;
        _logger.LogInfo($"Equipped hat '{def.DisplayName}' on {HeadBoneName}.");
    }

    private void ApplyWeapon(Protagonist player, string desiredWeaponId)
    {
        if (_weaponInstance != null
            && string.Equals(_attachedWeaponId, desiredWeaponId, StringComparison.OrdinalIgnoreCase))
        {
            SetVanillaCaneVisible(player, false);
            return;
        }

        RemoveWeapon();

        if (string.Equals(desiredWeaponId, WardrobeCatalog.NoneId, StringComparison.OrdinalIgnoreCase))
        {
            SetVanillaCaneVisible(player, true);
            return;
        }

        if (!WardrobeCatalog.TryGetById(desiredWeaponId, out var def) || def.Slot != WardrobeSlot.Weapon)
        {
            SetVanillaCaneVisible(player, true);
            return;
        }

        var prefab = _assets.GetPrefab(def.PrefabAssetName);
        if (prefab == null)
        {
            SetVanillaCaneVisible(player, true);
            return;
        }

        var weaponBone = PlayerSpawnTracker.FindDeepChild(player.transform, WeaponBoneName);
        if (weaponBone == null)
        {
            _logger.LogWarning($"Could not find '{WeaponBoneName}' on player '{player.name}'.");
            return;
        }

        _vanillaCaneRenderer = weaponBone.GetComponent<MeshRenderer>();
        if (_vanillaCaneRenderer != null)
            _vanillaCaneRenderer.enabled = false;

        var instance = UnityEngine.Object.Instantiate(prefab, weaponBone, false);
        instance.name = $"SfmWardrobe_{def.PrefabAssetName}";
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localRotation = Quaternion.identity;
        instance.transform.localScale = Vector3.one;

        DisableColliders(instance);
        SetLayerRecursively(instance, weaponBone.gameObject.layer);
        ShaderRebinder.RebindGameObject(instance, player.gameObject, _logger);

        _weaponInstance = instance;
        _attachedWeaponId = def.Id;
        _logger.LogInfo($"Equipped weapon '{def.DisplayName}' on {WeaponBoneName}.");
    }

    private void SetVanillaCaneVisible(Protagonist player, bool visible)
    {
        if (_vanillaCaneRenderer == null)
        {
            var weaponBone = PlayerSpawnTracker.FindDeepChild(player.transform, WeaponBoneName);
            if (weaponBone != null)
                _vanillaCaneRenderer = weaponBone.GetComponent<MeshRenderer>();
        }

        if (_vanillaCaneRenderer != null)
            _vanillaCaneRenderer.enabled = visible;
    }

    private void RemoveHat()
    {
        if (_hatInstance != null)
        {
            UnityEngine.Object.Destroy(_hatInstance);
            _hatInstance = null;
        }

        _attachedHatId = WardrobeCatalog.NoneId;
    }

    private void RemoveWeapon()
    {
        if (_weaponInstance != null)
        {
            UnityEngine.Object.Destroy(_weaponInstance);
            _weaponInstance = null;
        }

        _attachedWeaponId = WardrobeCatalog.NoneId;
    }

    private void ResetPlayerBindings()
    {
        RemoveHat();
        RemoveWeapon();
        _vanillaCaneRenderer = null;
    }

    internal static void DisableColliders(GameObject root)
    {
        var colliders = root.GetComponentsInChildren<Collider>(true);
        if (colliders == null)
            return;

        foreach (var collider in colliders)
        {
            if (collider != null)
                collider.enabled = false;
        }
    }

    private static void SetLayerRecursively(GameObject root, int layer)
    {
        root.layer = layer;
        var transform = root.transform;
        var count = transform.childCount;
        for (var i = 0; i < count; i++)
            SetLayerRecursively(transform.GetChild(i).gameObject, layer);
    }
}

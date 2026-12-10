using BepInEx.Logging;
using Sfm.Mods.Shared;
using UnityEngine;

namespace Sfm.Mods.ChefsWardrobe;

internal sealed class WardrobeCombatEffects
{
    private const float VfxLifetimeSeconds = 1.5f;
    private const float MaxPlayerAttackDistance = 6.5f;

    private readonly WardrobeConfig _config;
    private readonly WardrobeAssets _assets;
    private readonly WardrobeEquipmentManager _equipmentManager;
    private readonly ManualLogSource _logger;

    internal WardrobeCombatEffects(
        WardrobeConfig config,
        WardrobeAssets assets,
        WardrobeEquipmentManager equipmentManager,
        ManualLogSource logger)
    {
        _config = config;
        _assets = assets;
        _equipmentManager = equipmentManager;
        _logger = logger;
    }

    internal void OnTargetDamaged(Damageable target)
    {
        if (target == null || target.IsDead || !_equipmentManager.HasEquippedWeapon)
            return;

        if (target.gameObject.CompareTag("Player") || target.GetComponent<Protagonist>() != null)
            return;

        var player = PlayerSpawnTracker.FindActivePlayer();
        if (player == null)
            return;

        var hitPosition = target.transform.position + (Vector3.up * 0.75f);
        if (Vector3.Distance(player.transform.position, target.transform.position) > MaxPlayerAttackDistance)
            return;

        _assets.EnsureLoaded();

        var vfxPrefab = _assets.VfxClangBurst;
        if (vfxPrefab != null)
        {
            var vfxInstance = UnityEngine.Object.Instantiate(vfxPrefab, hitPosition, Quaternion.identity);
            ShaderRebinder.RebindGameObject(vfxInstance, player.gameObject, _logger);
            UnityEngine.Object.Destroy(vfxInstance, VfxLifetimeSeconds);
        }

        var sfx = _assets.SfxPanClang;
        if (sfx != null && _config.SfxVolume > 0f)
            AudioSource.PlayClipAtPoint(sfx, hitPosition, _config.SfxVolume);
    }
}

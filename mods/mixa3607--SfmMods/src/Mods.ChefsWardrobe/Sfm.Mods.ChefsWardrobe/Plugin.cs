using BepInEx;
using BepInEx.Unity.IL2CPP;
using Sfm.Mods.Shared;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Sfm.Mods.ChefsWardrobe;

/// <summary>
///     Adds Chef's Wardrobe 3D hats and weapons, resurrects the Customization inventory tab,
///     spawns Beach world pickups, and triggers combat clang VFX/SFX.
/// </summary>
[BepInPlugin(PluginInfo.Guid, PluginInfo.Name, PluginInfo.Version)]
public sealed class Plugin : BasePlugin
{
    private WardrobeConfig _config = null!;
    private WardrobeAssets _assets = null!;
    private WardrobeEquipmentManager _equipmentManager = null!;
    private WardrobeInventoryRegistry _inventoryRegistry = null!;
    private WardrobePickupSpawner _pickupSpawner = null!;
    private WardrobeCombatEffects _combatEffects = null!;

    private UnityAction<Scene, LoadSceneMode>? _sceneLoadedHandler;
    private UnityAction<Scene>? _sceneUnloadedHandler;

    /// <inheritdoc />
    public override void Load()
    {
        PlayerSpawnTracker.EnsureInitialized(Log);

        _config = new WardrobeConfig(Config);
        _assets = new WardrobeAssets(Log);
        _equipmentManager = new WardrobeEquipmentManager(_config, _assets, Log);
        _inventoryRegistry = new WardrobeInventoryRegistry(_config, _assets, Log);
        _pickupSpawner = new WardrobePickupSpawner(_config, _assets, _inventoryRegistry, Log);
        _combatEffects = new WardrobeCombatEffects(_config, _assets, _equipmentManager, Log);

        _config.EnabledChanged += OnEnabledChanged;
        _config.EquipmentChanged += OnEquipmentChanged;
        _config.InventoryPolicyChanged += OnInventoryPolicyChanged;
        _config.PickupPolicyChanged += OnPickupPolicyChanged;

        PlayerSpawnTracker.PlayerSpawned += OnPlayerSpawned;

        _sceneLoadedHandler = (UnityAction<Scene, LoadSceneMode>)OnSceneLoaded;
        _sceneUnloadedHandler = (UnityAction<Scene>)OnSceneUnloaded;
        SceneManager.add_sceneLoaded(_sceneLoadedHandler);
        SceneManager.add_sceneUnloaded(_sceneUnloadedHandler);

        WardrobePatches.Install(_config, _inventoryRegistry, _equipmentManager, _combatEffects, Log);

        WardrobeBehaviour.Owner = this;
        AddComponent<WardrobeBehaviour>();

        Log.LogInfo(
            $"{PluginInfo.Name} {PluginInfo.Version} loaded; " +
            $"Enabled={_config.Enabled}, Hat={_config.EquippedHatId}, Weapon={_config.EquippedWeaponId}, " +
            $"CycleKey={_config.CycleGearKey}");
    }

    private void OnUpdate()
    {
        _pickupSpawner.Tick(Time.time, Time.deltaTime);

        if (!_config.Enabled)
            return;

        if (_config.CycleGearKey != KeyCode.None && UnityInput.Current.GetKeyDown(_config.CycleGearKey))
        {
            var next = _config.CycleGearCombo();
            _equipmentManager.PlayEquipChime();
            Log.LogInfo($"Cycled Chef's Wardrobe gear -> Hat={next.HatId}, Weapon={next.WeaponId}");
        }
    }

    private void OnShutdown()
    {
        PlayerSpawnTracker.PlayerSpawned -= OnPlayerSpawned;

        if (_sceneLoadedHandler != null)
            SceneManager.remove_sceneLoaded(_sceneLoadedHandler);

        if (_sceneUnloadedHandler != null)
            SceneManager.remove_sceneUnloaded(_sceneUnloadedHandler);

        _config.EnabledChanged -= OnEnabledChanged;
        _config.EquipmentChanged -= OnEquipmentChanged;
        _config.InventoryPolicyChanged -= OnInventoryPolicyChanged;
        _config.PickupPolicyChanged -= OnPickupPolicyChanged;

        _pickupSpawner.ClearSpawnedPickups();
        _equipmentManager.Cleanup();
        WardrobePatches.Uninstall();
    }

    private void OnPlayerSpawned(Protagonist player)
    {
        _inventoryRegistry.SyncAllLoadedInventories();
        _equipmentManager.OnPlayerSpawned(player);
        _pickupSpawner.OnPlayerSpawned(player);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        _ = mode;
        _inventoryRegistry.SyncAllLoadedInventories();
        _pickupSpawner.OnSceneLoaded(scene);
    }

    private void OnSceneUnloaded(Scene scene)
    {
        _pickupSpawner.OnSceneUnloaded(scene);
    }

    private void OnEnabledChanged()
    {
        _inventoryRegistry.SyncAllLoadedInventories();
        _equipmentManager.RefreshEquipment();
        _pickupSpawner.RefreshForCurrentScene();
        WardrobePatches.RefreshActiveInspectorUi();
    }

    private void OnEquipmentChanged()
    {
        _equipmentManager.RefreshEquipment();
        WardrobePatches.RefreshActiveInspectorUi();
    }

    private void OnInventoryPolicyChanged()
    {
        _inventoryRegistry.SyncAllLoadedInventories();
    }

    private void OnPickupPolicyChanged()
    {
        _pickupSpawner.RefreshForCurrentScene();
    }

    private sealed class WardrobeBehaviour : MonoBehaviour
    {
        internal static Plugin Owner = null!;

        private void Update() => Owner.OnUpdate();

        private void OnDestroy() => Owner.OnShutdown();
    }
}

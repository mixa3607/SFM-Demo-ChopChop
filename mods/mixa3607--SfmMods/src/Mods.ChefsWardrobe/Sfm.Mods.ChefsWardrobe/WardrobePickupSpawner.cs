using BepInEx.Logging;
using Sfm.Mods.Shared;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sfm.Mods.ChefsWardrobe;

internal sealed class WardrobePickupSpawner
{
    private const string BeachSceneName = "Beach";
    private const string CookingPotObjectName = "PotOverFire";
    private const string PickableTag = "Pickable";
    private const float SpawnRadius = 2.8f;
    private const float VisualBaseHeight = 0.85f;
    private const float BobAmplitude = 0.12f;
    private const float BobSpeed = 2.2f;
    private const float SpinDegreesPerSecond = 55f;

    private static readonly float[] ArcAnglesDegrees = [-60f, -20f, 20f, 60f,];

    private readonly WardrobeConfig _config;
    private readonly WardrobeAssets _assets;
    private readonly WardrobeInventoryRegistry _registry;
    private readonly ManualLogSource _logger;

    private readonly List<SpawnedPickup> _spawnedPickups = [];
    private bool _spawnedForCurrentBeach;

    internal WardrobePickupSpawner(
        WardrobeConfig config,
        WardrobeAssets assets,
        WardrobeInventoryRegistry registry,
        ManualLogSource logger)
    {
        _config = config;
        _assets = assets;
        _registry = registry;
        _logger = logger;
    }

    internal void OnSceneLoaded(Scene scene)
    {
        if (!string.Equals(scene.name, BeachSceneName, StringComparison.OrdinalIgnoreCase))
            return;

        _spawnedForCurrentBeach = false;
        ClearSpawnedPickups();
        TrySpawnInBeach(PlayerSpawnTracker.FindActivePlayer());
    }

    internal void OnSceneUnloaded(Scene scene)
    {
        if (!string.Equals(scene.name, BeachSceneName, StringComparison.OrdinalIgnoreCase))
            return;

        _spawnedForCurrentBeach = false;
        ClearSpawnedPickups();
    }

    internal void OnPlayerSpawned(Protagonist player)
    {
        if (!IsBeachLoaded())
            return;

        TrySpawnInBeach(player);
    }

    internal void RefreshForCurrentScene()
    {
        if (!IsBeachLoaded())
            return;

        if (!_config.Enabled || !_config.SpawnBeachPickups)
        {
            ClearSpawnedPickups();
            _spawnedForCurrentBeach = false;
            return;
        }

        if (!_spawnedForCurrentBeach)
            TrySpawnInBeach(PlayerSpawnTracker.FindActivePlayer());
    }

    internal void Tick(float elapsedTime, float deltaTime)
    {
        for (var i = _spawnedPickups.Count - 1; i >= 0; i--)
        {
            var entry = _spawnedPickups[i];
            if (entry.Root == null || entry.VisualPivot == null)
            {
                _spawnedPickups.RemoveAt(i);
                continue;
            }

            var bobOffset = Mathf.Sin((elapsedTime * BobSpeed) + entry.PhaseOffset) * BobAmplitude;
            entry.VisualPivot.localPosition = new Vector3(0f, VisualBaseHeight + bobOffset, 0f);
            entry.VisualPivot.Rotate(0f, SpinDegreesPerSecond * deltaTime, 0f, Space.Self);
        }
    }

    internal void ClearSpawnedPickups()
    {
        foreach (var entry in _spawnedPickups)
        {
            if (entry.Root != null)
                UnityEngine.Object.Destroy(entry.Root);
        }

        _spawnedPickups.Clear();
    }

    private void TrySpawnInBeach(Protagonist? player)
    {
        if (_spawnedForCurrentBeach || !_config.Enabled || !_config.SpawnBeachPickups)
            return;

        _assets.EnsureLoaded();
        _registry.EnsureItemsCreated();

        var anchor = ResolveBeachAnchor(player);
        if (anchor is null)
            return;

        var donorRoot = player != null ? player.gameObject : null;
        var anchorPos = anchor.Value.Position;
        var anchorForward = anchor.Value.Forward;

        var spawnedCount = 0;
        for (var i = 0; i < WardrobeCatalog.All.Count; i++)
        {
            var def = WardrobeCatalog.All[i];
            if (_config.IsUnlocked(def.Id))
                continue;

            var itemSo = _registry.GetOrCreateItem(def.Id);
            if (itemSo == null)
                continue;

            var angle = ArcAnglesDegrees[i % ArcAnglesDegrees.Length];
            var direction = Quaternion.Euler(0f, angle, 0f) * anchorForward;
            var worldPos = SnapToGround(anchorPos + (direction * SpawnRadius));

            var pickup = CreatePickupObject(def, itemSo, worldPos, donorRoot, i * 1.1f);
            _spawnedPickups.Add(pickup);
            spawnedCount++;
        }

        _spawnedForCurrentBeach = true;
        if (spawnedCount > 0)
            _logger.LogInfo($"Spawned {spawnedCount} Chef's Wardrobe world pickup(s) in {BeachSceneName} near {anchor.Value.Label}.");
    }

    private SpawnedPickup CreatePickupObject(
        WardrobeItemDefinition def,
        ItemSO itemSo,
        Vector3 worldPosition,
        GameObject? donorRoot,
        float phaseOffset)
    {
        var root = new GameObject($"Collectable_Wardrobe_{def.Id}")
        {
            tag = PickableTag,
            layer = 0,
        };
        root.transform.position = worldPosition;

        var beachScene = SceneManager.GetSceneByName(BeachSceneName);
        if (beachScene.IsValid() && beachScene.isLoaded)
            SceneManager.MoveGameObjectToScene(root, beachScene);

        var collider = root.AddComponent<SphereCollider>();
        collider.isTrigger = true;
        collider.radius = 0.65f;
        collider.center = new Vector3(0f, 0.75f, 0f);

        var collectable = root.AddComponent<CollectableItem>();
        collectable.SetItem(itemSo);
        collectable._itemGO = null;

        var glowPrefab = _assets.PickupWardrobeGlow;
        if (glowPrefab != null)
        {
            var glowInstance = UnityEngine.Object.Instantiate(glowPrefab, root.transform, false);
            glowInstance.name = "PickupGlow";
            glowInstance.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            glowInstance.transform.localRotation = Quaternion.identity;
            WardrobeEquipmentManager.DisableColliders(glowInstance);
            ShaderRebinder.RebindGameObject(glowInstance, donorRoot, _logger);
        }

        var pivotObject = new GameObject("VisualPivot");
        pivotObject.transform.SetParent(root.transform, false);
        pivotObject.transform.localPosition = new Vector3(0f, VisualBaseHeight, 0f);

        var modelPrefab = _assets.GetPrefab(def.PrefabAssetName);
        if (modelPrefab != null)
        {
            var preview = UnityEngine.Object.Instantiate(modelPrefab, pivotObject.transform, false);
            preview.name = def.PrefabAssetName;
            preview.transform.localPosition = Vector3.zero;
            preview.transform.localRotation = Quaternion.identity;
            preview.transform.localScale = Vector3.one * def.PickupPreviewScale;
            WardrobeEquipmentManager.DisableColliders(preview);
            ShaderRebinder.RebindGameObject(preview, donorRoot, _logger);
        }

        return new SpawnedPickup(root, pivotObject.transform, phaseOffset);
    }

    private static (Vector3 Position, Vector3 Forward, string Label)? ResolveBeachAnchor(Protagonist? player)
    {
        var pot = GameObject.Find(CookingPotObjectName);
        if (pot != null)
        {
            var forward = pot.transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.01f)
                forward = Vector3.forward;

            return (pot.transform.position, forward.normalized, CookingPotObjectName);
        }

        if (player != null)
        {
            var forward = player.transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.01f)
                forward = Vector3.forward;

            return (player.transform.position, forward.normalized, "Player");
        }

        return null;
    }

    private static Vector3 SnapToGround(Vector3 candidate)
    {
        var rayOrigin = candidate + (Vector3.up * 4f);
        if (Physics.Raycast(rayOrigin, Vector3.down, out var hit, 12f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return hit.point;

        return candidate;
    }

    private static bool IsBeachLoaded()
    {
        var scene = SceneManager.GetSceneByName(BeachSceneName);
        return scene.IsValid() && scene.isLoaded;
    }

    private sealed class SpawnedPickup
    {
        internal SpawnedPickup(GameObject root, Transform visualPivot, float phaseOffset)
        {
            Root = root;
            VisualPivot = visualPivot;
            PhaseOffset = phaseOffset;
        }

        internal GameObject Root { get; }

        internal Transform VisualPivot { get; }

        internal float PhaseOffset { get; }
    }
}

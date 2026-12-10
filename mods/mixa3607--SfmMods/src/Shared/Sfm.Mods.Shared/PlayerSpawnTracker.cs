using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Sfm.Mods.Shared;

/// <summary>
///     Tracks player spawn events via <see cref="SpawnSystem" /> and provides hierarchy lookup helpers for Chop Chop mods.
/// </summary>
public static class PlayerSpawnTracker
{
    private const string HarmonyId = "mixa3607.sfm.shared.playerspawn";
    private static readonly object SyncRoot = new();
    private static Harmony? _harmony;
    private static ManualLogSource? _logger;
    private static Protagonist? _currentPlayer;

    /// <summary>
    ///     Raised whenever <see cref="SpawnSystem" /> instantiates a new <see cref="Protagonist" /> in a scene.
    /// </summary>
    public static event Action<Protagonist>? PlayerSpawned;

    /// <summary>
    ///     Gets the most recently spawned live <see cref="Protagonist" />, if still valid.
    /// </summary>
    public static Protagonist? CurrentPlayer => _currentPlayer != null ? _currentPlayer : null;

    /// <summary>
    ///     Installs the shared <see cref="SpawnSystem" /> Harmony hook if it is not already active.
    /// </summary>
    /// <param name="logger">Optional logger used for hook diagnostics and subscriber errors.</param>
    public static void EnsureInitialized(ManualLogSource? logger = null)
    {
        lock (SyncRoot)
        {
            _logger ??= logger;
            if (_harmony is not null)
                return;

            _harmony = new Harmony(HarmonyId);
            var targetMethod = AccessTools.Method(typeof(SpawnSystem), "SpawnPlayer");
            var postfix = AccessTools.Method(typeof(PlayerSpawnTracker), nameof(OnSpawnPlayerPostfix));
            if (targetMethod is null || postfix is null)
            {
                _logger?.LogError("Failed to locate SpawnSystem.SpawnPlayer for PlayerSpawnTracker hook.");
                return;
            }

            _harmony.Patch(targetMethod, postfix: new HarmonyMethod(postfix));
            _logger?.LogInfo("PlayerSpawnTracker hooked SpawnSystem.SpawnPlayer.");
        }
    }

    /// <summary>
    ///     Returns the cached active <see cref="Protagonist" /> or scans the scene if needed.
    /// </summary>
    /// <returns>The active <see cref="Protagonist" />, or <see langword="null" /> if none is present.</returns>
    public static Protagonist? FindActivePlayer()
    {
        if (_currentPlayer != null)
            return _currentPlayer;

        _currentPlayer = UnityEngine.Object.FindObjectOfType<Protagonist>();
        return _currentPlayer != null ? _currentPlayer : null;
    }

    /// <summary>
    ///     Depth-first lookup for a child <see cref="Transform" /> with an exact name match.
    /// </summary>
    /// <param name="root">Root transform to search.</param>
    /// <param name="childName">Exact child GameObject name.</param>
    /// <returns>The matching <see cref="Transform" />, or <see langword="null" /> if not found.</returns>
    public static Transform? FindDeepChild(Transform root, string childName)
    {
        if (string.Equals(root.name, childName, StringComparison.Ordinal))
            return root;

        var count = root.childCount;
        for (var i = 0; i < count; i++)
        {
            var found = FindDeepChild(root.GetChild(i), childName);
            if (found != null)
                return found;
        }

        return null;
    }

    private static void OnSpawnPlayerPostfix(SpawnSystem __instance)
    {
        try
        {
            Protagonist? protagonist = null;
            var anchor = __instance._playerTransformAnchor;
            if (anchor != null && anchor.isSet && anchor.Value != null)
                protagonist = anchor.Value.GetComponent<Protagonist>();

            if (protagonist == null)
                protagonist = UnityEngine.Object.FindObjectOfType<Protagonist>();

            if (protagonist == null)
                return;

            _currentPlayer = protagonist;
            NotifySubscribers(protagonist);
        }
        catch (Exception ex)
        {
            _logger?.LogError($"PlayerSpawnTracker postfix failed: {ex}");
        }
    }

    private static void NotifySubscribers(Protagonist protagonist)
    {
        var handlers = PlayerSpawned;
        if (handlers is null)
            return;

        foreach (var entry in handlers.GetInvocationList())
        {
            try
            {
                ((Action<Protagonist>)entry).Invoke(protagonist);
            }
            catch (Exception ex)
            {
                _logger?.LogError($"PlayerSpawned subscriber threw an exception: {ex}");
            }
        }
    }
}

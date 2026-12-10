using BepInEx;
using BepInEx.Unity.IL2CPP;
using Sfm.Mods.Shared;
using UnityEngine;

namespace Sfm.Mods.ChefFu;

/// <summary>
///     Code-only gameplay mod adding parkour movement upgrades, combat feel enhancements, combo HUD, and a live StateMachine inspector to Chop Chop.
/// </summary>
[BepInPlugin(PluginInfo.Guid, PluginInfo.Name, PluginInfo.Version)]
public sealed class Plugin : BasePlugin
{
    private ChefFuConfig _config = null!;
    private ParkourController _parkour = null!;
    private CombatController _combat = null!;
    private ChefFuHud _hud = null!;

    /// <inheritdoc />
    public override void Load()
    {
        _config = new ChefFuConfig(Config);
        _parkour = new ParkourController(_config, Log);
        _combat = new CombatController(_config, Log);
        _hud = new ChefFuHud(_config, _parkour, _combat);

        _config.EnabledChanged += OnEnabledChanged;
        _config.MovementTuningChanged += OnMovementTuningChanged;
        _config.CombatTuningChanged += OnCombatTuningChanged;

        PlayerSpawnTracker.EnsureInitialized(Log);
        PlayerSpawnTracker.PlayerSpawned += OnPlayerSpawned;

        ChefFuPatches.Install(_parkour, _combat, Log);

        ChefFuBehaviour.Owner = this;
        AddComponent<ChefFuBehaviour>();

        Log.LogInfo($"{PluginInfo.Name} {PluginInfo.Version} loaded; "
            + $"Enabled={_config.Enabled}, Speed=x{_config.MoveSpeedMultiplier:0.00}, "
            + $"Jump=x{_config.JumpForceMultiplier:0.00}, AirJumps={_config.ExtraAirJumps}, "
            + $"DashKey={_config.DashKey}, DMG=x{_config.DamageMultiplier}, HudKey={_config.StateMachineHudKey}");
    }

    private void OnStart()
    {
        _parkour.ApplyAllMultipliers();
    }

    private void OnUpdate()
    {
        if (_config.StateMachineHudKey != KeyCode.None
            && UnityInput.Current.GetKeyDown(_config.StateMachineHudKey))
        {
            _config.ToggleStateMachineHud();
        }

        var player = PlayerSpawnTracker.FindActivePlayer();
        var deltaTime = Time.deltaTime;
        var unscaledDeltaTime = Time.unscaledDeltaTime;

        _parkour.Tick(player, deltaTime);
        _combat.Tick(deltaTime, unscaledDeltaTime);
        _hud.Tick(player, unscaledDeltaTime);
    }

    private void OnDrawGui()
    {
        var player = PlayerSpawnTracker.FindActivePlayer();
        _hud.Draw(player);
    }

    private void OnShutdown()
    {
        PlayerSpawnTracker.PlayerSpawned -= OnPlayerSpawned;
        _config.EnabledChanged -= OnEnabledChanged;
        _config.MovementTuningChanged -= OnMovementTuningChanged;
        _config.CombatTuningChanged -= OnCombatTuningChanged;
        _config.Dispose();

        _parkour.OnShutdown();
        _combat.OnShutdown();
        _hud.ClearCache();
        ChefFuPatches.Uninstall();
    }

    private void OnPlayerSpawned(Protagonist player)
    {
        _parkour.OnPlayerSpawned(player);
        _hud.ClearCache();
    }

    private void OnEnabledChanged()
    {
        _parkour.OnConfigChanged();
        _combat.OnConfigChanged();
    }

    private void OnMovementTuningChanged()
    {
        _parkour.OnConfigChanged();
    }

    private void OnCombatTuningChanged()
    {
        _combat.OnConfigChanged();
    }

    private sealed class ChefFuBehaviour : MonoBehaviour
    {
        internal static Plugin Owner = null!;

        private void Start() => Owner.OnStart();
        private void Update() => Owner.OnUpdate();
        private void OnGUI() => Owner.OnDrawGui();
        private void OnDestroy() => Owner.OnShutdown();
    }
}

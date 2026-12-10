using BepInEx.Configuration;
using UnityEngine;

namespace Sfm.Mods.ChefFu;

internal sealed class ChefFuConfig
{
    private readonly ConfigEntry<bool> _enabled;

    private readonly ConfigEntry<float> _moveSpeedMultiplier;
    private readonly ConfigEntry<float> _jumpForceMultiplier;
    private readonly ConfigEntry<int> _extraAirJumps;
    private readonly ConfigEntry<bool> _attackWhileMoving;
    private readonly ConfigEntry<bool> _dashEnabled;
    private readonly ConfigEntry<KeyCode> _dashKey;
    private readonly ConfigEntry<float> _dashSpeed;
    private readonly ConfigEntry<float> _dashDuration;
    private readonly ConfigEntry<float> _dashCooldown;

    private readonly ConfigEntry<int> _damageMultiplier;
    private readonly ConfigEntry<bool> _godMode;
    private readonly ConfigEntry<int> _hitstopMs;
    private readonly ConfigEntry<float> _cameraShakeForce;
    private readonly ConfigEntry<bool> _showComboHud;

    private readonly ConfigEntry<bool> _showStateMachineHud;
    private readonly ConfigEntry<KeyCode> _stateMachineHudKey;
    private readonly ConfigEntry<bool> _showNpcStates;

    internal event Action? EnabledChanged;
    internal event Action? MovementTuningChanged;
    internal event Action? CombatTuningChanged;

    internal bool Enabled => _enabled.Value;

    internal float MoveSpeedMultiplier => _moveSpeedMultiplier.Value;
    internal float JumpForceMultiplier => _jumpForceMultiplier.Value;
    internal int ExtraAirJumps => _extraAirJumps.Value;
    internal bool AttackWhileMoving => _attackWhileMoving.Value;
    internal bool DashEnabled => _dashEnabled.Value;
    internal KeyCode DashKey => _dashKey.Value;
    internal float DashSpeed => _dashSpeed.Value;
    internal float DashDuration => _dashDuration.Value;
    internal float DashCooldown => _dashCooldown.Value;

    internal int DamageMultiplier => _damageMultiplier.Value;
    internal bool GodMode => _godMode.Value;
    internal int HitstopMs => _hitstopMs.Value;
    internal float CameraShakeForce => _cameraShakeForce.Value;
    internal bool ShowComboHud => _showComboHud.Value;

    internal bool ShowStateMachineHud
    {
        get => _showStateMachineHud.Value;
        set => _showStateMachineHud.Value = value;
    }

    internal KeyCode StateMachineHudKey => _stateMachineHudKey.Value;
    internal bool ShowNpcStates => _showNpcStates.Value;

    internal ChefFuConfig(ConfigFile config)
    {
        _enabled = config.Bind("General", "Enabled", true,
            "Master toggle for all Chef-Fu parkour and combat gameplay modifications.");

        _moveSpeedMultiplier = config.Bind("Parkour", "MoveSpeedMultiplier", 1.35f,
            new ConfigDescription("Multiplier applied to ground and aerial movement speeds.",
                new AcceptableValueRange<float>(0.5f, 4.0f)));
        _jumpForceMultiplier = config.Bind("Parkour", "JumpForceMultiplier", 1.2f,
            new ConfigDescription("Multiplier applied to jump liftoff force.",
                new AcceptableValueRange<float>(0.5f, 3.0f)));
        _extraAirJumps = config.Bind("Parkour", "ExtraAirJumps", 2,
            new ConfigDescription("Number of mid-air extra jumps allowed before landing.",
                new AcceptableValueRange<int>(0, 5)));
        _attackWhileMoving = config.Bind("Parkour", "AttackWhileMoving", true,
            "Removes the 0.05 movement speed cap while attacking.");
        _dashEnabled = config.Bind("Parkour", "DashEnabled", true,
            "Enables directional forward dash on ground and in mid-air.");
        _dashKey = config.Bind("Parkour", "DashKey", KeyCode.LeftShift,
            "Hotkey to trigger forward dash (None to disable).");
        _dashSpeed = config.Bind("Parkour", "DashSpeed", 18f,
            new ConfigDescription("Horizontal speed during a dash burst.",
                new AcceptableValueRange<float>(4f, 40f)));
        _dashDuration = config.Bind("Parkour", "DashDuration", 0.18f,
            new ConfigDescription("Duration of each dash burst in seconds.",
                new AcceptableValueRange<float>(0.05f, 1.0f)));
        _dashCooldown = config.Bind("Parkour", "DashCooldown", 0.65f,
            new ConfigDescription("Cooldown between dashes in seconds.",
                new AcceptableValueRange<float>(0.05f, 5.0f)));

        _damageMultiplier = config.Bind("Combat", "DamageMultiplier", 2,
            new ConfigDescription("Multiplier applied to Hamlet's outgoing melee damage against enemies.",
                new AcceptableValueRange<int>(1, 20)));
        _godMode = config.Bind("Combat", "GodMode", false,
            "Prevents Hamlet from taking damage from enemy attacks.");
        _hitstopMs = config.Bind("Combat", "HitstopMs", 45,
            new ConfigDescription("Brief hit-freeze duration in milliseconds on player melee hits (0 to disable).",
                new AcceptableValueRange<int>(0, 200)));
        _cameraShakeForce = config.Bind("Combat", "CameraShakeForce", 0.35f,
            new ConfigDescription("Cinemachine impulse force triggered on player melee hits (0 to disable).",
                new AcceptableValueRange<float>(0f, 2f)));
        _showComboHud = config.Bind("Combat", "ShowComboHud", true,
            "Displays the combo rank banner and floating world-projected damage numbers.");

        _showStateMachineHud = config.Bind("StateMachineHud", "ShowStateMachineHud", false,
            "Displays the live StateMachine & physics inspector panel in the bottom-left corner.");
        _stateMachineHudKey = config.Bind("StateMachineHud", "StateMachineHudKey", KeyCode.F8,
            "Hotkey to toggle the StateMachine HUD (None to disable).");
        _showNpcStates = config.Bind("StateMachineHud", "ShowNpcStates", true,
            "Draws floating state tags above nearby critters and NPCs when the StateMachine HUD is visible.");

        _enabled.SettingChanged += OnEnabledSettingChanged;
        _moveSpeedMultiplier.SettingChanged += OnMovementSettingChanged;
        _jumpForceMultiplier.SettingChanged += OnMovementSettingChanged;
        _extraAirJumps.SettingChanged += OnMovementSettingChanged;
        _dashEnabled.SettingChanged += OnMovementSettingChanged;
        _hitstopMs.SettingChanged += OnCombatSettingChanged;
        _showComboHud.SettingChanged += OnCombatSettingChanged;
    }

    internal void ToggleStateMachineHud()
    {
        ShowStateMachineHud = !ShowStateMachineHud;
    }

    internal void Dispose()
    {
        _enabled.SettingChanged -= OnEnabledSettingChanged;
        _moveSpeedMultiplier.SettingChanged -= OnMovementSettingChanged;
        _jumpForceMultiplier.SettingChanged -= OnMovementSettingChanged;
        _extraAirJumps.SettingChanged -= OnMovementSettingChanged;
        _dashEnabled.SettingChanged -= OnMovementSettingChanged;
        _hitstopMs.SettingChanged -= OnCombatSettingChanged;
        _showComboHud.SettingChanged -= OnCombatSettingChanged;
    }

    private void OnEnabledSettingChanged(object? sender, EventArgs e)
    {
        EnabledChanged?.Invoke();
    }

    private void OnMovementSettingChanged(object? sender, EventArgs e)
    {
        MovementTuningChanged?.Invoke();
    }

    private void OnCombatSettingChanged(object? sender, EventArgs e)
    {
        CombatTuningChanged?.Invoke();
    }
}

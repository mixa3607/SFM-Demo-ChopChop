using BepInEx;
using BepInEx.Logging;
using Il2CppInterop.Runtime;
using UnityEngine;
using StateMachineComponent = UOP1.StateMachine.StateMachine;

namespace Sfm.Mods.ChefFu;

internal sealed class ParkourController
{
    private const float FallbackJumpForce = 6f;
    private const float AirJumpForceBoost = 1.12f;
    private const float AirJumpMinDuration = 0.10f;
    private const float AirJumpMaxDuration = 0.24f;
    private const float GroundJumpDebounceSeconds = 0.08f;
    private const float GravityMultiplier = 5f;
    private const float GravityComebackMultiplier = 0.03f;
    private const float GravityDivider = 0.6f;

    private readonly ChefFuConfig _config;
    private readonly ManualLogSource _log;

    private readonly Dictionary<int, (HorizontalMoveActionSO Asset, float Vanilla)> _horizontalMoveDefaults = [];
    private readonly Dictionary<int, (AerialMovementActionSO Asset, float Vanilla)> _aerialMoveDefaults = [];
    private readonly Dictionary<int, (AscendActionSO Asset, float Vanilla)> _ascendDefaults = [];

    private int _remainingAirJumps;
    private bool _airJumpActive;
    private float _airJumpElapsed;
    private float _airJumpVelocity;
    private float _airJumpGravityMultiplier;
    private float _lastGroundJumpUnscaledTime = -10f;

    private bool _dashActive;
    private float _dashRemaining;
    private float _dashCooldownRemaining;
    private Vector3 _dashDirection = Vector3.forward;

    internal int RemainingAirJumps => _remainingAirJumps;
    internal int MaxAirJumps => _config.Enabled ? _config.ExtraAirJumps : 0;
    internal bool IsDashing => _dashActive;
    internal float DashCooldownRemaining => _dashCooldownRemaining;
    internal float DashCooldownTotal => Mathf.Max(0.05f, _config.DashCooldown);

    internal float DashReadyFraction => _dashCooldownRemaining <= 0f
        ? 1f
        : Mathf.Clamp01(1f - (_dashCooldownRemaining / DashCooldownTotal));

    internal ParkourController(ChefFuConfig config, ManualLogSource log)
    {
        _config = config;
        _log = log;
        _remainingAirJumps = config.ExtraAirJumps;
    }

    internal void OnPlayerSpawned(Protagonist player)
    {
        _remainingAirJumps = _config.ExtraAirJumps;
        _airJumpActive = false;
        _dashActive = false;
        _dashRemaining = 0f;
        _dashCooldownRemaining = 0f;

        if (player != null)
            ApplyAllMultipliers();
    }

    internal void OnConfigChanged()
    {
        if (!_config.Enabled)
        {
            CancelTransientParkour();
            RestoreAllVanilla();
            return;
        }

        if (!_config.DashEnabled)
        {
            _dashActive = false;
            _dashRemaining = 0f;
        }

        if (_remainingAirJumps > _config.ExtraAirJumps)
            _remainingAirJumps = _config.ExtraAirJumps;

        ApplyAllMultipliers();
    }

    internal void OnShutdown()
    {
        CancelTransientParkour();
        RestoreAllVanilla();
    }

    internal void RegisterHorizontalMoveSO(HorizontalMoveActionSO? so)
    {
        if (so == null)
            return;

        var id = so.GetInstanceID();
        if (!_horizontalMoveDefaults.TryGetValue(id, out var entry))
        {
            entry = (so, so.speed);
            _horizontalMoveDefaults[id] = entry;
        }

        so.speed = _config.Enabled ? entry.Vanilla * _config.MoveSpeedMultiplier : entry.Vanilla;
    }

    internal void RegisterAerialMoveSO(AerialMovementActionSO? so)
    {
        if (so == null)
            return;

        var id = so.GetInstanceID();
        if (!_aerialMoveDefaults.TryGetValue(id, out var entry))
        {
            entry = (so, so._speed);
            _aerialMoveDefaults[id] = entry;
        }

        so._speed = _config.Enabled ? entry.Vanilla * _config.MoveSpeedMultiplier : entry.Vanilla;
    }

    internal void RegisterAscendSO(AscendActionSO? so)
    {
        if (so == null)
            return;

        var id = so.GetInstanceID();
        if (!_ascendDefaults.TryGetValue(id, out var entry))
        {
            entry = (so, so.initialJumpForce);
            _ascendDefaults[id] = entry;
        }

        so.initialJumpForce = _config.Enabled ? entry.Vanilla * _config.JumpForceMultiplier : entry.Vanilla;
    }

    internal void ApplyAllMultipliers()
    {
        DiscoverLoadedAssets();

        var enabled = _config.Enabled;
        var speedMult = _config.MoveSpeedMultiplier;
        var jumpMult = _config.JumpForceMultiplier;

        ApplyMap(_horizontalMoveDefaults, (so, vanilla) => so.speed = enabled ? vanilla * speedMult : vanilla);
        ApplyMap(_aerialMoveDefaults, (so, vanilla) => so._speed = enabled ? vanilla * speedMult : vanilla);
        ApplyMap(_ascendDefaults, (so, vanilla) => so.initialJumpForce = enabled ? vanilla * jumpMult : vanilla);
    }

    internal void RestoreAllVanilla()
    {
        ApplyMap(_horizontalMoveDefaults, (so, vanilla) => so.speed = vanilla);
        ApplyMap(_aerialMoveDefaults, (so, vanilla) => so._speed = vanilla);
        ApplyMap(_ascendDefaults, (so, vanilla) => so.initialJumpForce = vanilla);
    }

    internal void Tick(Protagonist? player, float deltaTime)
    {
        if (_dashCooldownRemaining > 0f)
            _dashCooldownRemaining = Mathf.Max(0f, _dashCooldownRemaining - deltaTime);

        if (!_config.Enabled || player == null || !player.isActiveAndEnabled)
        {
            CancelTransientParkour();
            return;
        }

        var cc = player.GetComponent<CharacterController>();
        if (cc != null && cc.isGrounded)
        {
            if (!_airJumpActive || _airJumpElapsed > GroundJumpDebounceSeconds)
            {
                _remainingAirJumps = _config.ExtraAirJumps;
                _airJumpActive = false;
            }
        }

        if (_dashActive)
        {
            _dashRemaining -= deltaTime;
            if (_dashRemaining <= 0f || !_config.DashEnabled || IsActionBlocked(player))
            {
                _dashActive = false;
                _dashRemaining = 0f;
            }
        }

        if (_config.DashEnabled
            && _config.DashKey != KeyCode.None
            && Time.timeScale > 0.001f
            && !_dashActive
            && _dashCooldownRemaining <= 0f
            && !IsActionBlocked(player)
            && UnityInput.Current.GetKeyDown(_config.DashKey))
        {
            StartDash(player);
        }
    }

    internal bool OnRecalculateMovementPrefix(Protagonist protagonist)
    {
        if (!_config.Enabled || !_config.AttackWhileMoving || !protagonist.attackInput)
            return false;

        protagonist.attackInput = false;
        return true;
    }

    internal static void OnRecalculateMovementPostfix(Protagonist protagonist, bool suppressedAttackCap)
    {
        if (suppressedAttackCap)
            protagonist.attackInput = true;
    }

    internal void OnJumpInitiated(Protagonist protagonist)
    {
        if (!_config.Enabled || Time.timeScale <= 0.001f || protagonist == null)
            return;

        var cc = protagonist.GetComponent<CharacterController>();
        if (cc == null)
            return;

        if (cc.isGrounded)
        {
            _lastGroundJumpUnscaledTime = Time.unscaledTime;
            return;
        }

        if (_config.ExtraAirJumps <= 0
            || _remainingAirJumps <= 0
            || (Time.unscaledTime - _lastGroundJumpUnscaledTime) < GroundJumpDebounceSeconds
            || IsActionBlocked(protagonist))
        {
            return;
        }

        _remainingAirJumps--;
        _dashActive = false;
        _dashRemaining = 0f;

        _airJumpActive = true;
        _airJumpElapsed = 0f;
        _airJumpGravityMultiplier = 0f;
        _airJumpVelocity = GetCurrentAscendForce() * AirJumpForceBoost;

        var movement = protagonist.movementVector;
        protagonist.movementVector = new Vector3(movement.x, _airJumpVelocity, movement.z);
        SyncVerticalActionVelocity(protagonist, _airJumpVelocity);

        PlayAirJumpFeedback(protagonist);
    }

    internal void OnApplyMovementVectorPrefix(ApplyMovementVectorAction action)
    {
        if (!_config.Enabled)
            return;

        var protagonist = action._protagonistScript;
        if (protagonist == null)
            return;

        if (_dashActive)
        {
            protagonist.movementVector = _dashDirection * _config.DashSpeed;
            SyncVerticalActionVelocity(protagonist, 0f);
            return;
        }

        if (!_airJumpActive)
            return;

        var dt = Time.deltaTime;
        _airJumpElapsed += dt;
        _airJumpGravityMultiplier = (_airJumpGravityMultiplier + GravityComebackMultiplier)
            * GravityDivider;
        _airJumpVelocity += dt * (Physics.gravity.y * GravityMultiplier * _airJumpGravityMultiplier);

        var movement = protagonist.movementVector;
        protagonist.movementVector = new Vector3(movement.x, _airJumpVelocity, movement.z);
        SyncVerticalActionVelocity(protagonist, _airJumpVelocity);

        var cc = action._characterController;
        var hitCeiling = cc != null && (cc.collisionFlags & CollisionFlags.Above) != 0;
        var releasedEarly = _airJumpElapsed >= AirJumpMinDuration && !protagonist.jumpInput;
        if (hitCeiling || releasedEarly || _airJumpElapsed >= AirJumpMaxDuration || _airJumpVelocity <= 0f)
            _airJumpActive = false;
    }

    private void StartDash(Protagonist player)
    {
        var input = player.movementInput;
        var flatInput = new Vector3(input.x, 0f, input.z);
        if (flatInput.sqrMagnitude > 0.01f)
        {
            _dashDirection = flatInput.normalized;
        }
        else
        {
            var forward = player.transform.forward;
            var flatForward = new Vector3(forward.x, 0f, forward.z);
            _dashDirection = flatForward.sqrMagnitude > 0.0001f ? flatForward.normalized : Vector3.forward;
        }

        _dashActive = true;
        _dashRemaining = Mathf.Max(0.05f, _config.DashDuration);
        _dashCooldownRemaining = Mathf.Max(0.05f, _config.DashCooldown);
        _airJumpActive = false;

        player.transform.rotation = Quaternion.LookRotation(_dashDirection, Vector3.up);
        player.movementVector = _dashDirection * _config.DashSpeed;
        SyncVerticalActionVelocity(player, 0f);

        PlayDashFeedback(player);
    }

    private void PlayAirJumpFeedback(Protagonist player)
    {
        try
        {
            var effects = player.GetComponent<PlayerEffectController>();
            if (effects != null && effects._jumpParticles != null)
                effects.PlayJumpParticles();
        }
        catch (Exception ex)
        {
            _log.LogDebug($"Air jump particles skipped: {ex.Message}");
        }

        try
        {
            var audio = player.GetComponent<ProtagonistAudio>();
            if (audio != null)
                audio.PlayJumpLiftoff();
        }
        catch (Exception ex)
        {
            _log.LogDebug($"Air jump audio skipped: {ex.Message}");
        }
    }

    private void PlayDashFeedback(Protagonist player)
    {
        try
        {
            var effects = player.GetComponent<PlayerEffectController>();
            if (effects != null && effects._slashEffect != null)
                effects.PlaySlashEffect();
        }
        catch (Exception ex)
        {
            _log.LogDebug($"Dash slash particles skipped: {ex.Message}");
        }
    }

    private float GetCurrentAscendForce()
    {
        foreach (var entry in _ascendDefaults.Values)
        {
            if (entry.Asset != null)
                return Mathf.Max(1f, entry.Asset.initialJumpForce);
        }

        return FallbackJumpForce * _config.JumpForceMultiplier;
    }

    private static void SyncVerticalActionVelocity(Protagonist player, float verticalVelocity)
    {
        var stateMachine = player.GetComponent<StateMachineComponent>();
        var currentState = stateMachine != null ? stateMachine._currentState : null;
        var actions = currentState?._actions;
        if (actions is null)
            return;

        for (var i = 0; i < actions.Length; i++)
        {
            var action = actions[i];
            if (action is null)
                continue;

            var descend = action.TryCast<DescendAction>();
            if (descend is not null)
            {
                descend._verticalMovement = verticalVelocity;
                continue;
            }

            var ascend = action.TryCast<AscendAction>();
            if (ascend is not null)
            {
                ascend._verticalMovement = verticalVelocity;
                ascend._gravityContributionMultiplier = 0f;
            }
        }
    }

    private static bool IsActionBlocked(Protagonist player)
    {
        var damageable = player.GetComponent<Damageable>();
        if (damageable != null && damageable.IsDead)
            return true;

        var stateMachine = player.GetComponent<StateMachineComponent>();
        var stateName = stateMachine != null ? stateMachine._currentState?._originSO?.name : null;
        if (string.IsNullOrEmpty(stateName))
            return false;

        return string.Equals(stateName, "Dying", StringComparison.OrdinalIgnoreCase)
            || string.Equals(stateName, "Killed", StringComparison.OrdinalIgnoreCase)
            || string.Equals(stateName, "Talk", StringComparison.OrdinalIgnoreCase)
            || string.Equals(stateName, "Listen", StringComparison.OrdinalIgnoreCase)
            || string.Equals(stateName, "PickUp", StringComparison.OrdinalIgnoreCase);
    }

    private void DiscoverLoadedAssets()
    {
        foreach (var obj in Resources.FindObjectsOfTypeAll(Il2CppType.Of<HorizontalMoveActionSO>()))
            RegisterHorizontalMoveSO(obj.TryCast<HorizontalMoveActionSO>());

        foreach (var obj in Resources.FindObjectsOfTypeAll(Il2CppType.Of<AerialMovementActionSO>()))
            RegisterAerialMoveSO(obj.TryCast<AerialMovementActionSO>());

        foreach (var obj in Resources.FindObjectsOfTypeAll(Il2CppType.Of<AscendActionSO>()))
            RegisterAscendSO(obj.TryCast<AscendActionSO>());
    }

    private static void ApplyMap<T>(Dictionary<int, (T Asset, float Vanilla)> map, Action<T, float> apply)
        where T : UnityEngine.Object
    {
        List<int>? staleIds = null;
        foreach (var pair in map)
        {
            if (pair.Value.Asset == null)
            {
                staleIds ??= [];
                staleIds.Add(pair.Key);
                continue;
            }

            apply(pair.Value.Asset, pair.Value.Vanilla);
        }

        if (staleIds is null)
            return;

        foreach (var id in staleIds)
            map.Remove(id);
    }

    private void CancelTransientParkour()
    {
        _airJumpActive = false;
        _dashActive = false;
        _dashRemaining = 0f;
    }
}

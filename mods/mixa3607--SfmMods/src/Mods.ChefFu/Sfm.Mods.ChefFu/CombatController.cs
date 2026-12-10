using BepInEx.Logging;
using Sfm.Mods.Shared;
using UnityEngine;

namespace Sfm.Mods.ChefFu;

internal sealed class FloatingDamagePopup
{
    internal Vector3 WorldPosition;
    internal int Damage;
    internal float Elapsed;
    internal float Lifetime;
    internal float HorizontalDrift;
    internal bool Emphasized;
}

internal sealed class CombatController
{
    internal const float ComboDecaySeconds = 4.0f;

    private const float HitstopTimeScale = 0.05f;
    private const float PopupLifetimeSeconds = 0.95f;
    private const float PopupRiseSpeed = 1.4f;
    private const int MaxPopups = 32;

    private readonly ChefFuConfig _config;
    private readonly ManualLogSource _log;
    private readonly List<FloatingDamagePopup> _popups = [];

    private int _playerAttackDepth;
    private int _killDepth;
    private int _popupSequence;

    private int _comboCount;
    private float _comboTimer;
    private float _comboPopTimer;

    private bool _hitstopActive;
    private float _hitstopRemainingUnscaled;
    private float _savedTimeScale = 1f;

    private CameraManager? _cachedCameraManager;

    internal int ComboCount => _comboCount;
    internal float ComboRemainingSeconds => _comboTimer;
    internal float ComboRemainingFraction => Mathf.Clamp01(_comboTimer / ComboDecaySeconds);
    internal float ComboPopTimer => _comboPopTimer;
    internal IReadOnlyList<FloatingDamagePopup> DamagePopups => _popups;

    internal CombatController(ChefFuConfig config, ManualLogSource log)
    {
        _config = config;
        _log = log;
    }

    internal void OnConfigChanged()
    {
        if (!_config.Enabled || _config.HitstopMs <= 0)
            RestoreHitstopIfActive();

        if (!_config.Enabled)
        {
            _comboCount = 0;
            _comboTimer = 0f;
            _comboPopTimer = 0f;
            _popups.Clear();
        }
    }

    internal void OnShutdown()
    {
        RestoreHitstopIfActive();
        _popups.Clear();
        _comboCount = 0;
        _comboTimer = 0f;
        _comboPopTimer = 0f;
    }

    internal void Tick(float deltaTime, float unscaledDeltaTime)
    {
        TickHitstop(unscaledDeltaTime);

        var dt = Mathf.Clamp(deltaTime, 0f, 0.1f);
        var udt = Mathf.Clamp(unscaledDeltaTime, 0f, 0.1f);

        if (_comboPopTimer > 0f)
            _comboPopTimer = Mathf.Max(0f, _comboPopTimer - udt);

        if (_comboCount > 0)
        {
            _comboTimer -= dt;
            if (_comboTimer <= 0f)
            {
                _comboCount = 0;
                _comboTimer = 0f;
            }
        }

        for (var i = _popups.Count - 1; i >= 0; i--)
        {
            var popup = _popups[i];
            popup.Elapsed += udt;
            popup.WorldPosition += new Vector3(popup.HorizontalDrift * udt, PopupRiseSpeed * udt, 0f);
            if (popup.Elapsed >= popup.Lifetime)
                _popups.RemoveAt(i);
        }
    }

    internal bool OnAttackTriggerEnterPrefix(Attack attack)
    {
        if (!IsPlayerAttack(attack))
            return false;

        _playerAttackDepth++;
        return true;
    }

    internal void OnAttackTriggerEnterFinalizer(bool trackedPlayerAttack)
    {
        if (trackedPlayerAttack && _playerAttackDepth > 0)
            _playerAttackDepth--;
    }

    internal void OnKillPrefix()
    {
        _killDepth++;
    }

    internal void OnKillFinalizer()
    {
        if (_killDepth > 0)
            _killDepth--;
    }

    internal bool OnReceiveAnAttackPrefix(Damageable target, ref int damage)
    {
        if (!_config.Enabled || target == null)
            return true;

        var isPlayerTarget = IsPlayerDamageable(target);
        if (isPlayerTarget)
            return !(_config.GodMode && _killDepth == 0);

        if (target.IsDead || _playerAttackDepth <= 0)
            return true;

        var multiplier = Math.Max(1, _config.DamageMultiplier);
        if (multiplier > 1 && damage > 0)
            damage = Math.Max(1, damage * multiplier);

        RegisterPlayerMeleeHit(target, damage);
        return true;
    }

    internal Camera? ResolveGameplayCamera()
    {
        var main = Camera.main;
        if (main != null)
            return main;

        if (_cachedCameraManager == null)
            _cachedCameraManager = UnityEngine.Object.FindObjectOfType<CameraManager>();

        return _cachedCameraManager != null && _cachedCameraManager.mainCamera != null
            ? _cachedCameraManager.mainCamera
            : null;
    }

    internal static (string Rank, string Subtitle, Color Accent) GetComboRank(int comboCount)
    {
        if (comboCount >= 18)
            return ("MICHELIN STAR!", "Culinary Perfection", new Color(1.00f, 0.84f, 0.22f, 1f));
        if (comboCount >= 12)
            return ("S", "Sizzling!", new Color(0.98f, 0.32f, 0.30f, 1f));
        if (comboCount >= 8)
            return ("A", "Al Dente", new Color(0.98f, 0.56f, 0.20f, 1f));
        if (comboCount >= 5)
            return ("B", "Braised", new Color(0.95f, 0.78f, 0.26f, 1f));
        if (comboCount >= 3)
            return ("C", "Chopped", new Color(0.36f, 0.84f, 0.48f, 1f));

        return ("D", "Diced", new Color(0.46f, 0.74f, 0.96f, 1f));
    }

    private void RegisterPlayerMeleeHit(Damageable target, int finalDamage)
    {
        _comboCount++;
        _comboTimer = ComboDecaySeconds;
        _comboPopTimer = 0.24f;

        if (_config.ShowComboHud)
            SpawnDamagePopup(target, finalDamage);

        TriggerHitstop();
        TriggerCameraShake();
    }

    private void SpawnDamagePopup(Damageable target, int finalDamage)
    {
        if (_popups.Count >= MaxPopups)
            _popups.RemoveAt(0);

        _popupSequence++;
        var horizontalOffset = ((_popupSequence % 5) - 2) * 0.22f;
        var worldPos = target.transform.position + new Vector3(horizontalOffset, 1.45f, 0f);

        _popups.Add(new FloatingDamagePopup
        {
            WorldPosition = worldPos,
            Damage = finalDamage,
            Elapsed = 0f,
            Lifetime = PopupLifetimeSeconds,
            HorizontalDrift = horizontalOffset * 0.6f,
            Emphasized = finalDamage >= 4 || _comboCount >= 5,
        });
    }

    private void TriggerHitstop()
    {
        var hitstopMs = _config.HitstopMs;
        if (hitstopMs <= 0)
            return;

        var durationSeconds = hitstopMs / 1000f;
        if (_hitstopActive)
        {
            _hitstopRemainingUnscaled = Mathf.Max(_hitstopRemainingUnscaled, durationSeconds);
            return;
        }

        var currentScale = Time.timeScale;
        if (currentScale <= 0.001f)
            return;

        _savedTimeScale = currentScale;
        _hitstopRemainingUnscaled = durationSeconds;
        _hitstopActive = true;
        Time.timeScale = HitstopTimeScale;
    }

    private void TickHitstop(float unscaledDeltaTime)
    {
        if (!_hitstopActive)
            return;

        // If the game paused during hitstop (Time.timeScale == 0), yield immediately without overriding pause.
        if (Time.timeScale <= 0.001f)
        {
            _hitstopActive = false;
            _hitstopRemainingUnscaled = 0f;
            return;
        }

        _hitstopRemainingUnscaled -= Mathf.Clamp(unscaledDeltaTime, 0f, 0.1f);
        if (_hitstopRemainingUnscaled <= 0f)
            RestoreHitstopIfActive();
    }

    private void RestoreHitstopIfActive()
    {
        if (!_hitstopActive)
            return;

        _hitstopActive = false;
        _hitstopRemainingUnscaled = 0f;

        if (Mathf.Abs(Time.timeScale - HitstopTimeScale) < 0.02f)
            Time.timeScale = _savedTimeScale > 0.001f ? _savedTimeScale : 1f;
    }

    private void TriggerCameraShake()
    {
        var force = _config.CameraShakeForce;
        if (force <= 0.001f)
            return;

        try
        {
            if (_cachedCameraManager == null)
                _cachedCameraManager = UnityEngine.Object.FindObjectOfType<CameraManager>();

            var impulseSource = _cachedCameraManager != null ? _cachedCameraManager.impulseSource : null;
            if (impulseSource != null)
                impulseSource.GenerateImpulse(force);
        }
        catch (Exception ex)
        {
            _log.LogDebug($"Camera shake skipped: {ex.Message}");
        }
    }

    private static bool IsPlayerAttack(Attack attack)
    {
        if (attack == null)
            return false;

        if (attack.GetComponentInParent<Protagonist>() != null)
            return true;

        var activePlayer = PlayerSpawnTracker.CurrentPlayer;
        if (activePlayer != null && attack.transform.IsChildOf(activePlayer.transform))
            return true;

        return attack.CompareTag("Player");
    }

    private static bool IsPlayerDamageable(Damageable target)
    {
        if (target == null)
            return false;

        if (target.GetComponent<Protagonist>() != null)
            return true;

        var activePlayer = PlayerSpawnTracker.CurrentPlayer;
        return activePlayer != null && target.gameObject == activePlayer.gameObject;
    }
}

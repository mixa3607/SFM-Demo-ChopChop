using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using StateMachineComponent = UOP1.StateMachine.StateMachine;

namespace Sfm.Mods.ChefFu;

internal static class ChefFuPatches
{
    private static ParkourController? _parkour;
    private static CombatController? _combat;
    private static ManualLogSource? _log;
    private static Harmony? _harmony;

    internal static void Install(ParkourController parkour, CombatController combat, ManualLogSource log)
    {
        _parkour = parkour;
        _combat = combat;
        _log = log;

        _harmony = new Harmony(PluginInfo.Guid);

        Patch(typeof(HorizontalMoveAction), nameof(HorizontalMoveAction.Awake), [typeof(StateMachineComponent),],
            postfix: nameof(HorizontalMoveAwakePostfix));
        Patch(typeof(AerialMovementAction), nameof(AerialMovementAction.Awake), [typeof(StateMachineComponent),],
            postfix: nameof(AerialMovementAwakePostfix));
        Patch(typeof(AscendAction), nameof(AscendAction.Awake), [typeof(StateMachineComponent),],
            postfix: nameof(AscendAwakePostfix));

        Patch(typeof(Protagonist), "RecalculateMovement", [],
            prefix: nameof(RecalculateMovementPrefix),
            finalizer: nameof(RecalculateMovementFinalizer));
        Patch(typeof(Protagonist), "OnJumpInitiated", [],
            postfix: nameof(OnJumpInitiatedPostfix));
        Patch(typeof(ApplyMovementVectorAction), nameof(ApplyMovementVectorAction.OnUpdate), [],
            prefix: nameof(ApplyMovementVectorPrefix));

        Patch(typeof(Attack), "OnTriggerEnter", [typeof(Collider),],
            prefix: nameof(AttackOnTriggerEnterPrefix),
            finalizer: nameof(AttackOnTriggerEnterFinalizer));
        Patch(typeof(Damageable), nameof(Damageable.ReceiveAnAttack), [typeof(int),],
            prefix: nameof(DamageableReceiveAnAttackPrefix));
        Patch(typeof(Damageable), nameof(Damageable.Kill), [],
            prefix: nameof(DamageableKillPrefix),
            finalizer: nameof(DamageableKillFinalizer));
    }

    internal static void Uninstall()
    {
        _harmony?.UnpatchSelf();
        _harmony = null;
        _parkour = null;
        _combat = null;
    }

    private static void Patch(
        Type targetType,
        string methodName,
        Type[]? parameters,
        string? prefix = null,
        string? postfix = null,
        string? finalizer = null)
    {
        var target = AccessTools.Method(targetType, methodName, parameters);
        if (target is null)
        {
            _log?.LogError($"Chef-Fu failed to locate Harmony target {targetType.Name}.{methodName}.");
            return;
        }

        _harmony!.Patch(
            target,
            prefix: prefix is not null ? new HarmonyMethod(typeof(ChefFuPatches), prefix) : null,
            postfix: postfix is not null ? new HarmonyMethod(typeof(ChefFuPatches), postfix) : null,
            finalizer: finalizer is not null ? new HarmonyMethod(typeof(ChefFuPatches), finalizer) : null);

        _log?.LogInfo($"Chef-Fu hooked {targetType.Name}.{methodName}.");
    }

    private static void HorizontalMoveAwakePostfix(HorizontalMoveAction __instance)
    {
        try
        {
            _parkour?.RegisterHorizontalMoveSO(__instance._originSO);
        }
        catch (Exception ex)
        {
            _log?.LogError($"HorizontalMoveAwakePostfix failed: {ex}");
        }
    }

    private static void AerialMovementAwakePostfix(AerialMovementAction __instance)
    {
        try
        {
            _parkour?.RegisterAerialMoveSO(__instance.OriginSO);
        }
        catch (Exception ex)
        {
            _log?.LogError($"AerialMovementAwakePostfix failed: {ex}");
        }
    }

    private static void AscendAwakePostfix(AscendAction __instance)
    {
        try
        {
            _parkour?.RegisterAscendSO(__instance._originSO);
        }
        catch (Exception ex)
        {
            _log?.LogError($"AscendAwakePostfix failed: {ex}");
        }
    }

    private static void RecalculateMovementPrefix(Protagonist __instance, out bool __state)
    {
        __state = false;
        try
        {
            if (_parkour is not null)
                __state = _parkour.OnRecalculateMovementPrefix(__instance);
        }
        catch (Exception ex)
        {
            _log?.LogError($"RecalculateMovementPrefix failed: {ex}");
        }
    }

    private static void RecalculateMovementFinalizer(Protagonist __instance, bool __state)
    {
        try
        {
            ParkourController.OnRecalculateMovementPostfix(__instance, __state);
        }
        catch (Exception ex)
        {
            _log?.LogError($"RecalculateMovementFinalizer failed: {ex}");
        }
    }

    private static void OnJumpInitiatedPostfix(Protagonist __instance)
    {
        try
        {
            _parkour?.OnJumpInitiated(__instance);
        }
        catch (Exception ex)
        {
            _log?.LogError($"OnJumpInitiatedPostfix failed: {ex}");
        }
    }

    private static void ApplyMovementVectorPrefix(ApplyMovementVectorAction __instance)
    {
        try
        {
            _parkour?.OnApplyMovementVectorPrefix(__instance);
        }
        catch (Exception ex)
        {
            _log?.LogError($"ApplyMovementVectorPrefix failed: {ex}");
        }
    }

    private static void AttackOnTriggerEnterPrefix(Attack __instance, out bool __state)
    {
        __state = false;
        try
        {
            if (_combat is not null)
                __state = _combat.OnAttackTriggerEnterPrefix(__instance);
        }
        catch (Exception ex)
        {
            _log?.LogError($"AttackOnTriggerEnterPrefix failed: {ex}");
        }
    }

    private static void AttackOnTriggerEnterFinalizer(bool __state)
    {
        try
        {
            _combat?.OnAttackTriggerEnterFinalizer(__state);
        }
        catch (Exception ex)
        {
            _log?.LogError($"AttackOnTriggerEnterFinalizer failed: {ex}");
        }
    }

    private static bool DamageableReceiveAnAttackPrefix(Damageable __instance, ref int __0)
    {
        try
        {
            return _combat is null || _combat.OnReceiveAnAttackPrefix(__instance, ref __0);
        }
        catch (Exception ex)
        {
            _log?.LogError($"DamageableReceiveAnAttackPrefix failed: {ex}");
            return true;
        }
    }

    private static void DamageableKillPrefix()
    {
        _combat?.OnKillPrefix();
    }

    private static void DamageableKillFinalizer()
    {
        _combat?.OnKillFinalizer();
    }
}

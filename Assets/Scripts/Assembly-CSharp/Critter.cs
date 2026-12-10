using UnityEngine;

/// <summary>Tracks whether the player is inside this critter's alert/attack trigger zones and holds the currently targeted Damageable for the state machine.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class Critter : MonoBehaviour
{
	/// <summary>Set by the alert trigger volume; true while the player is within detection range.</summary>
	[HideInInspector]
	public bool isPlayerInAlertZone;

	/// <summary>Set by the attack trigger volume; true while the player is within striking range.</summary>
	[HideInInspector]
	public bool isPlayerInAttackZone;

	/// <summary>Damageable acquired from the alert trigger; consumed by IsTargetDeadCondition and cleared when it dies.</summary>
	[ReadOnly]
	public Damageable currentTarget;

	/// <summary>Wired to the alert trigger's enter/exit callbacks; acquires the entering player's Damageable and subscribes to its OnDie event.</summary>
	public void OnAlertTriggerChange(bool entered, GameObject who)
	{
		isPlayerInAlertZone = entered;
		if (entered && who.TryGetComponent<Damageable>(out var damageable))
		{
			currentTarget = damageable;
			currentTarget.OnDie += OnTargetDead;
		}
		else
		{
			currentTarget = null;
		}
	}

	/// <summary>Wired to the attack trigger's enter/exit callbacks; only records whether the player is in attack range.</summary>
	public void OnAttackTriggerChange(bool entered, GameObject who)
	{
		isPlayerInAttackZone = entered;
	}

	/// <summary>Handles the current target's OnDie event by clearing the target and both zone flags.</summary>
	private void OnTargetDead()
	{
		currentTarget = null;
		isPlayerInAlertZone = false;
		isPlayerInAttackZone = false;
	}
}

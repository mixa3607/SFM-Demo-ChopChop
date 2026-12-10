using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class Critter : MonoBehaviour
{
	[HideInInspector]
	public bool isPlayerInAlertZone;

	[HideInInspector]
	public bool isPlayerInAttackZone;

	[ReadOnly]
	public Damageable currentTarget;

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

	public void OnAttackTriggerChange(bool entered, GameObject who)
	{
		isPlayerInAttackZone = entered;
	}

	private void OnTargetDead()
	{
		currentTarget = null;
		isPlayerInAlertZone = false;
		isPlayerInAttackZone = false;
	}
}

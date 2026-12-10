using UnityEngine;

/// <summary>Trigger-based hitbox that damages a non-allied Damageable on entry, using AttackConfigSO for its strength; it is disabled until a state machine toggles it via IsAttackReloadedCondition.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class Attack : MonoBehaviour
{
	[SerializeField]
	private AttackConfigSO _attackConfigSO;

	public AttackConfigSO AttackConfig => _attackConfigSO;

	/// <summary>Starts disabled so attacks only trigger during an explicitly activated state.</summary>
	private void Awake()
	{
		gameObject.SetActive(value: false);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag(base.gameObject.tag))
		{
			return;
		}
		if (other.gameObject.TryGetComponent<Damageable>(out var component) && !component.GetHit)
		{
			component.ReceiveAnAttack(_attackConfigSO.AttackStrength);
		}
	}
}

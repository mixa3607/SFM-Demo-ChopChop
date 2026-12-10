using UnityEngine;

/// <summary>ScriptableObject tuning asset supplying attack damage and reload timing, read by the Attack component when its trigger hits a Damageable.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class AttackConfigSO : ScriptableObject
{
	/// <summary>Damage value passed to Damageable.ReceiveAnAttack when an Attack trigger lands.</summary>
	[SerializeField]
	private int _attackStrength;

	/// <summary>Seconds an attack must wait before it can be triggered again.</summary>
	[SerializeField]
	private float _attackReloadDuration;

	public int AttackStrength => _attackStrength;

	public float AttackReloadDuration => _attackReloadDuration;
}

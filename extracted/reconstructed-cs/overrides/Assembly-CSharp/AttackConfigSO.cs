using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class AttackConfigSO : ScriptableObject
{
	[SerializeField]
	private int _attackStrength;

	[SerializeField]
	private float _attackReloadDuration;

	public int AttackStrength => _attackStrength;

	public float AttackReloadDuration => _attackReloadDuration;
}

using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class HealthConfigSO : ScriptableObject
{
	[SerializeField]
	private int _initialHealth;

	public int InitialHealth => _initialHealth;
}

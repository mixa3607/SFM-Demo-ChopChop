using UnityEngine;

/// <summary>ScriptableObject supplying the starting and full health value that Damageable and UIHealthBarManager use to initialize and reset health.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class HealthConfigSO : ScriptableObject
{
	/// <summary>Health value used as both max and current health on spawn, reset after death, and revive.</summary>
	[SerializeField]
	private int _initialHealth;

	public int InitialHealth => _initialHealth;
}

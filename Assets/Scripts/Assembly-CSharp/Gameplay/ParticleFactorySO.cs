using UOP1.Factory;
using UnityEngine;

/// <summary>ScriptableObject factory that spawns standalone ParticleSystem instances for ParticlePoolSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class ParticleFactorySO : FactorySO<ParticleSystem>
{
	/// <summary>Creates a new GameObject named "ParticleSystem" and attaches a ParticleSystem component to it.</summary>
	public override ParticleSystem Create()
	{
		GameObject gameObject = new GameObject("ParticleSystem");
		return gameObject.AddComponent<ParticleSystem>();
	}
}

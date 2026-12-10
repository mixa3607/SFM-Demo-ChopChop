using UOP1.Factory;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class ParticleFactorySO : FactorySO<ParticleSystem>
{
	public override ParticleSystem Create()
	{
		GameObject gameObject = new GameObject("ParticleSystem");
		return gameObject.AddComponent<ParticleSystem>();
	}
}

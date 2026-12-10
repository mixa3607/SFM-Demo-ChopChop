using UOP1.Factory;
using UOP1.Pool;
using UnityEngine;

/// <summary>ScriptableObject pool of ParticleSystem instances whose members are produced by the assigned ParticleFactorySO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class ParticlePoolSO : ComponentPoolSO<ParticleSystem>
{
	/// <summary>Factory used to create pooled ParticleSystem instances; must be a ParticleFactorySO.</summary>
	[SerializeField]
	private ParticleFactorySO _factory;

	public override IFactory<ParticleSystem> Factory
	{
		get
		{
			return _factory;
		}
		set
		{
			ParticleFactorySO factory = ((value == null || !(value is ParticleFactorySO particleFactorySO)) ? null : particleFactorySO);
			_factory = factory;
		}
	}
}

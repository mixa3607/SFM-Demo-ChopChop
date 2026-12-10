using UOP1.Factory;
using UOP1.Pool;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class ParticlePoolSO : ComponentPoolSO<ParticleSystem>
{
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

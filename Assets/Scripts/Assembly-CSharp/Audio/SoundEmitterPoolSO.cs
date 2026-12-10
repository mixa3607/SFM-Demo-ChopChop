using UOP1.Factory;
using UOP1.Pool;
using UnityEngine;

/// <summary>ScriptableObject pool of SoundEmitter components, prewarmed and parented by AudioManager and backed by a SoundEmitterFactorySO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class SoundEmitterPoolSO : ComponentPoolSO<SoundEmitter>
{
	/// <summary>Serialized factory whose Create method instantiates the SoundEmitter prefab used to grow the pool.</summary>
	[SerializeField]
	private SoundEmitterFactorySO _factory;

	public override IFactory<SoundEmitter> Factory
	{
		get
		{
			return _factory;
		}
		set
		{
			_factory = value as SoundEmitterFactorySO;
		}
	}
}

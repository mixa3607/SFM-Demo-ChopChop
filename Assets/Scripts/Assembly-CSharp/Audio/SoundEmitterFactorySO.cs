using UOP1.Factory;
using UnityEngine;

/// <summary>ScriptableObject factory that creates SoundEmitter instances for SoundEmitterPoolSO by instantiating the configured prefab.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class SoundEmitterFactorySO : FactorySO<SoundEmitter>
{
	/// <summary>SoundEmitter prefab cloned by Create for each pooled emitter.</summary>
	public SoundEmitter prefab;

	public override SoundEmitter Create()
	{
		return Object.Instantiate(prefab);
	}
}

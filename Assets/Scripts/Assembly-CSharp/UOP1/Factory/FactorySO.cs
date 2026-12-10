using UnityEngine;

namespace UOP1.Factory
{
	/// <summary>Abstract ScriptableObject factory asset that produces instances of T for consumers such as ParticleFactorySO and SoundEmitterFactorySO.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
	public abstract class FactorySO<T> : ScriptableObject, IFactory<T>
	{
		/// <summary>Produces a new instance of T; concrete factory assets override this with their instantiation logic.</summary>
		public abstract T Create();
	}
	
}
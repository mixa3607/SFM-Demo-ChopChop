using UnityEngine;

namespace UOP1.Factory;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
public abstract class FactorySO<T> : ScriptableObject, IFactory<T>
{
	public abstract T Create();
}

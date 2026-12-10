using System.Collections;
using UnityEngine;

/// <summary>Plays a one-shot dissolve effect by ramping the renderer's `_Dissolve` shader property from 0 to 1 while emitting dust particles.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class DissolveHelper : MonoBehaviour
{
	/// <summary>Particle effect prefab instantiated as a child of this transform when the dissolve begins.</summary>
	[SerializeField]
	private ParticleSystem _dissolveParticlesPrefab;

	/// <summary>Duration in seconds of the dissolve ramp; also copied into the spawned particle system's main module.</summary>
	[SerializeField]
	private float _dissolveDuration = 1f;

	private MeshRenderer _renderer;

	private ParticleSystem _particules;

	private MaterialPropertyBlock _materialPropertyBlock;

	/// <summary>Lazily creates the material property block, spawns the particle system, and starts the dissolve coroutine.</summary>
	public void TriggerDissolve()
	{
		if (_materialPropertyBlock == null)
		{
			_materialPropertyBlock = new MaterialPropertyBlock();
		}
		InitParticleSystem();
		StartCoroutine(DissolveCoroutine());
	}

	/// <summary>Sets the renderer's `_Dissolve` shader property back to 0 so the object renders fully visible.</summary>
	private void ResetDissolve()
	{
		_materialPropertyBlock.SetFloat("_Dissolve", 0f);
		_renderer.SetPropertyBlock(_materialPropertyBlock);
	}

	/// <summary>Instantiates the dissolve particles under this transform and binds them to this object's mesh renderer.</summary>
	private void InitParticleSystem()
	{
		_particules = Object.Instantiate(_dissolveParticlesPrefab, transform);
		_renderer = GetComponent<MeshRenderer>();
		ParticleSystem.ShapeModule shape = _particules.shape;
		shape.meshRenderer = _renderer;
		shape.enabled = true;
		ParticleSystem.MainModule main = _particules.main;
		main.duration = _dissolveDuration;
	}

	/// <summary>Advances the `_Dissolve` property from 0 to 1 over `_dissolveDuration`, then destroys the spawned particles.</summary>
	public IEnumerator DissolveCoroutine()
	{
		float normalizedDeltaTime = 0f;
		_particules.Play(true);
		while (normalizedDeltaTime < _dissolveDuration)
		{
			normalizedDeltaTime += Time.deltaTime;
			_materialPropertyBlock.SetFloat("_Dissolve", normalizedDeltaTime / _dissolveDuration);
			_renderer.SetPropertyBlock(_materialPropertyBlock);
			yield return null;
		}
		Object.Destroy(_particules.gameObject);
	}
}

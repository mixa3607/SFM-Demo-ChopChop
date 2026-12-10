using System.Collections;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class DissolveHelper : MonoBehaviour
{
	[SerializeField]
	private ParticleSystem _dissolveParticlesPrefab;

	[SerializeField]
	private float _dissolveDuration = 1f;

	private MeshRenderer _renderer;

	private ParticleSystem _particules;

	private MaterialPropertyBlock _materialPropertyBlock;

	public void TriggerDissolve()
	{
		if (_materialPropertyBlock == null)
		{
			_materialPropertyBlock = new MaterialPropertyBlock();
		}
		InitParticleSystem();
		StartCoroutine(DissolveCoroutine());
	}

	private void ResetDissolve()
	{
		_materialPropertyBlock.SetFloat("_Dissolve", 0f);
		_renderer.SetPropertyBlock(_materialPropertyBlock);
	}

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

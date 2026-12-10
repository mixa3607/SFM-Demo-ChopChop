using System.Collections;
using UnityEngine;

/// <summary>Manual smoke-test MonoBehaviour that spawns a runtime ParticlePoolSO/ParticleFactorySO, prewarms and re-parents the pool to exercise pooling lifecycle.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class LocalPoolTester : MonoBehaviour
{
	/// <summary>Number of particles prewarmed into the test pool before requests are served.</summary>
	[SerializeField]
	private int _initialPoolSize = 5;

	private ParticlePoolSO _pool;

	private ParticleFactorySO _factory;

	private void Awake()
	{
		Object.DontDestroyOnLoad(gameObject);
	}

	/// <summary>Builds the pool/factory, prewarms it, plays two particles, then toggles the pool parent to verify re-parenting keeps pooled instances alive.</summary>
	private IEnumerator Start()
	{
		_factory = ScriptableObject.CreateInstance<ParticleFactorySO>();
		_pool = ScriptableObject.CreateInstance<ParticlePoolSO>();
		_pool.name = gameObject.name;
		_pool.Factory = _factory;
		_pool.SetParent(transform);
		_pool.Prewarm(_initialPoolSize);
		foreach (ParticleSystem particle in _pool.Request(2))
		{
			StartCoroutine(DoParticleBehaviour(particle));
		}
		yield return new WaitForSeconds(2f);
		_pool.SetParent(null);
		yield return new WaitForSeconds(2f);
		_pool.SetParent(transform);
	}

	/// <summary>Scatters, plays, and stops a pooled particle, then returns it to the pool once all live particles have died.</summary>
	private IEnumerator DoParticleBehaviour(ParticleSystem particle)
	{
		particle.transform.position = Random.insideUnitSphere * 5f;
		particle.Play(withChildren: true);
		yield return new WaitForSeconds(particle.main.duration);
		particle.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
		yield return new WaitUntil(() => particle.particleCount == 0);
		_pool.Return(particle);
	}
}

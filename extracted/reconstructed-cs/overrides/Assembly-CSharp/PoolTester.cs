using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class PoolTester : MonoBehaviour
{
	[SerializeField]
	private ParticlePoolSO _pool;

	private void Start()
	{
		foreach (ParticleSystem particle in (List<ParticleSystem>)_pool.Request(10))
		{
			StartCoroutine(DoParticleBehaviour(particle));
		}
	}

	private IEnumerator DoParticleBehaviour(ParticleSystem particle)
	{
		Transform transform = particle.transform;
		transform.position = Random.insideUnitSphere * 5f;
		particle.Play(true);
		yield return new WaitForSeconds(particle.main.duration);
		particle.Stop(true, ParticleSystemStopBehavior.StopEmitting);
		yield return new WaitUntil(() => particle.particleCount == 0);
		_pool.Return(particle);
	}
}

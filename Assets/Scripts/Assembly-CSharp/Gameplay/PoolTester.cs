using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Demo behaviour that requests ten ParticleSystems from a ParticlePoolSO at startup and returns each one after its effect finishes.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class PoolTester : MonoBehaviour
{
	/// <summary>Particle pool the tester draws from; particles are returned once their particle count reaches zero.</summary>
	[SerializeField]
	private ParticlePoolSO _pool;

	private void Start()
	{
		foreach (ParticleSystem particle in (List<ParticleSystem>)_pool.Request(10))
		{
			StartCoroutine(DoParticleBehaviour(particle));
		}
	}

	/// <summary>Places the particle at a random point within radius 5, plays it, waits for its main duration and full emission stop, then returns it to the pool.</summary>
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

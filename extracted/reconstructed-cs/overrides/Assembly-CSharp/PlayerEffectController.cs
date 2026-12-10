using System.Collections;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class PlayerEffectController : MonoBehaviour
{
	[SerializeField]
	private ParticleSystem _walkingParticles;

	[SerializeField]
	private ParticleSystem _landParticles;

	[SerializeField]
	private ParticleSystem _jumpParticles;

	[SerializeField]
	private ParticleSystem _slashEffect;

	[SerializeField]
	private ParticleSystem _reverseSlashEffect;

	private void Start()
	{
		_slashEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
		_reverseSlashEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
	}

	public void EnableWalkParticles()
	{
		_walkingParticles.Play(true);
	}

	public void DisableWalkParticles()
	{
		_walkingParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
	}

	public void PlayJumpParticles()
	{
		_jumpParticles.Play(true);
	}

	public void PlayLandParticles()
	{
		_landParticles.Play(true);
	}

	public void PlaySlashEffect()
	{
		_slashEffect.Play(true);
	}

	public void PlayReverseSlashEffect()
	{
		_reverseSlashEffect.Play(true);
	}

	public void PlayLandParticles(float intensity)
	{
		intensity = Mathf.Clamp01(intensity);
		ParticleSystem.MainModule main = _landParticles.main;
		ParticleSystem.MinMaxCurve originalStartSize = main.startSize;
		ParticleSystem.MinMaxCurve scaledStartSize = main.startSize;
		scaledStartSize.constantMax = Mathf.Lerp(scaledStartSize.constantMin, scaledStartSize.constantMax, intensity);
		main.startSize = scaledStartSize;
		_landParticles.Play(true);
		StartCoroutine(ResetMinMaxCurve(_landParticles, originalStartSize));
	}

	private IEnumerator ResetMinMaxCurve(ParticleSystem ps, ParticleSystem.MinMaxCurve curve)
	{
		while (ps.isEmitting)
		{
			yield return null;
		}
		ParticleSystem.MainModule main = ps.main;
		main.startSize = curve;
	}
}

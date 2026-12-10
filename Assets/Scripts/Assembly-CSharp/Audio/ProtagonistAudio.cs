using UnityEngine;

/// <summary>Protagonist SFX facade that routes each cue through CharacterAudio.PlayAudio, which forwards it to the shared SFX event channel unless the current game state is Cutscene.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class ProtagonistAudio : CharacterAudio
{
	[SerializeField]
	private AudioCueSO _caneSwing;

	[SerializeField]
	private AudioCueSO _liftoff;

	[SerializeField]
	private AudioCueSO _land;

	[SerializeField]
	private AudioCueSO _objectPickup;

	[SerializeField]
	private AudioCueSO _footsteps;

	[SerializeField]
	private AudioCueSO _getHit;

	[SerializeField]
	private AudioCueSO _die;

	[SerializeField]
	private AudioCueSO _talk;

	public void PlayFootstep()
	{
		PlayAudio(_footsteps, _audioConfig, base.transform.position);
	}

	public void PlayJumpLiftoff()
	{
		PlayAudio(_liftoff, _audioConfig, base.transform.position);
	}

	public void PlayJumpLand()
	{
		PlayAudio(_land, _audioConfig, base.transform.position);
	}

	public void PlayCaneSwing()
	{
		PlayAudio(_caneSwing, _audioConfig, base.transform.position);
	}

	public void PlayObjectPickup()
	{
		PlayAudio(_objectPickup, _audioConfig, base.transform.position);
	}

	public void PlayGetHit()
	{
		PlayAudio(_getHit, _audioConfig, base.transform.position);
	}

	public void PlayDie()
	{
		PlayAudio(_die, _audioConfig, base.transform.position);
	}

	public void PlayTalk()
	{
		PlayAudio(_talk, _audioConfig, base.transform.position);
	}
}

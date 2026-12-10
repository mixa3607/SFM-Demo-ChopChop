using UnityEngine;

/// <summary>Critter-specific audio cue player that raises idle/move/attack/hit/death play events on the shared SFX channel, suppressed while the game state is Cutscene.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class CritterAudio : CharacterAudio
{
	[SerializeField]
	private AudioCueSO idleSound;

	[SerializeField]
	private AudioCueSO moveSound;

	[SerializeField]
	private AudioCueSO attackSound;

	[SerializeField]
	private AudioCueSO gettingHitSound;

	[SerializeField]
	private AudioCueSO deathSound;

	public void PlayIdleSound()
	{
		Vector3 positionInSpace = transform.position;
		if (_gameState.CurrentGameState != GameState.Cutscene)
		{
			_sfxEventChannel.RaisePlayEvent(idleSound, _audioConfig, positionInSpace);
		}
	}

	public void PlayMoveSound()
	{
		Vector3 positionInSpace = transform.position;
		if (_gameState.CurrentGameState != GameState.Cutscene)
		{
			_sfxEventChannel.RaisePlayEvent(moveSound, _audioConfig, positionInSpace);
		}
	}

	public void PlayAttackSound()
	{
		Vector3 positionInSpace = transform.position;
		if (_gameState.CurrentGameState != GameState.Cutscene)
		{
			_sfxEventChannel.RaisePlayEvent(attackSound, _audioConfig, positionInSpace);
		}
	}

	public void PlayGettingHitSound()
	{
		Vector3 positionInSpace = transform.position;
		if (_gameState.CurrentGameState != GameState.Cutscene)
		{
			_sfxEventChannel.RaisePlayEvent(gettingHitSound, _audioConfig, positionInSpace);
		}
	}

	public void PlayDeathSound()
	{
		Vector3 positionInSpace = transform.position;
		if (_gameState.CurrentGameState != GameState.Cutscene)
		{
			_sfxEventChannel.RaisePlayEvent(deathSound, _audioConfig, positionInSpace);
		}
	}
}

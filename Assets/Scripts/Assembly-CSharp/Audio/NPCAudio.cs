using UnityEngine;

/// <summary>NPC audio cue player that routes serialized cues through the inherited SFX event channel, suppressing them while the game is in the Cutscene state.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class NPCAudio : CharacterAudio
{
	[SerializeField]
	private AudioCueSO singShort;

	[SerializeField]
	private AudioCueSO singLong;

	[SerializeField]
	private AudioCueSO talk;

	[SerializeField]
	private AudioCueSO footstep;

	public void PlayFootstep()
	{
		AudioCueSO audioCue = footstep;
		AudioConfigurationSO audioConfig = _audioConfig;
		Vector3 positionInSpace = base.transform.position;
		GameStateSO gameState = _gameState;
		if (gameState.CurrentGameState != GameState.Cutscene)
		{
			AudioCueEventChannelSO sfxEventChannel = _sfxEventChannel;
			AudioCueKey audioCueKey = sfxEventChannel.RaisePlayEvent(audioCue, audioConfig, positionInSpace);
		}
	}

	public void PlayTalk()
	{
		AudioCueSO audioCue = talk;
		AudioConfigurationSO audioConfig = _audioConfig;
		Vector3 positionInSpace = base.transform.position;
		GameStateSO gameState = _gameState;
		if (gameState.CurrentGameState != GameState.Cutscene)
		{
			AudioCueEventChannelSO sfxEventChannel = _sfxEventChannel;
			AudioCueKey audioCueKey = sfxEventChannel.RaisePlayEvent(audioCue, audioConfig, positionInSpace);
		}
	}

	public void PlaySingShort()
	{
		AudioCueSO audioCue = singShort;
		AudioConfigurationSO audioConfig = _audioConfig;
		Vector3 positionInSpace = base.transform.position;
		GameStateSO gameState = _gameState;
		if (gameState.CurrentGameState != GameState.Cutscene)
		{
			AudioCueEventChannelSO sfxEventChannel = _sfxEventChannel;
			AudioCueKey audioCueKey = sfxEventChannel.RaisePlayEvent(audioCue, audioConfig, positionInSpace);
		}
	}

	public void PlaySingLong()
	{
		AudioCueSO audioCue = singLong;
		AudioConfigurationSO audioConfig = _audioConfig;
		Vector3 positionInSpace = base.transform.position;
		GameStateSO gameState = _gameState;
		if (gameState.CurrentGameState != GameState.Cutscene)
		{
			AudioCueEventChannelSO sfxEventChannel = _sfxEventChannel;
			AudioCueKey audioCueKey = sfxEventChannel.RaisePlayEvent(audioCue, audioConfig, positionInSpace);
		}
	}
}

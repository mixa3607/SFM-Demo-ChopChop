using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class CharacterAudio : MonoBehaviour
{
	[SerializeField]
	protected AudioCueEventChannelSO _sfxEventChannel;

	[SerializeField]
	protected AudioConfigurationSO _audioConfig;

	[SerializeField]
	protected GameStateSO _gameState;

	protected void PlayAudio(AudioCueSO audioCue, AudioConfigurationSO audioConfiguration, Vector3 positionInSpace = default(Vector3))
	{
		if (_gameState.CurrentGameState != GameState.Cutscene)
		{
			_sfxEventChannel.RaisePlayEvent(audioCue, audioConfiguration, positionInSpace);
		}
	}
}

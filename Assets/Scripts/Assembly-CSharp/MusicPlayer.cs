using UnityEngine;

/// <summary>Requests playback of the current scene's music track (and a pause-menu cue) through the AudioCueEventChannelSO when the scene is ready or the pause menu toggles.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class MusicPlayer : MonoBehaviour
{
	[SerializeField]
	private VoidEventChannelSO _onSceneReady;

	[SerializeField]
	private AudioCueEventChannelSO _playMusicOn;

	[SerializeField]
	private GameSceneSO _thisSceneSO;

	[SerializeField]
	private AudioConfigurationSO _audioConfig;

	/// <summary>Cue raised while the pause menu is open, replacing the scene music track.</summary>
	[SerializeField]
	private AudioCueSO _pauseMusic;

	[SerializeField]
	private BoolEventChannelSO _onPauseOpened;

	private void OnEnable()
	{
		_onPauseOpened.OnEventRaised += PlayPauseMusic;
		_onSceneReady.OnEventRaised += PlayMusic;
	}

	private void OnDisable()
	{
		_onSceneReady.OnEventRaised -= PlayMusic;
		_onPauseOpened.OnEventRaised -= PlayPauseMusic;
	}

	private void PlayMusic()
	{
		_playMusicOn.RaisePlayEvent(_thisSceneSO.musicTrack, _audioConfig, Vector3.zero);
	}

	/// <summary>Plays the pause cue when the pause menu opens and resumes the scene's music track when it closes.</summary>
	private void PlayPauseMusic(bool open)
	{
		if (!open)
		{
			_playMusicOn.RaisePlayEvent(_thisSceneSO.musicTrack, _audioConfig, Vector3.zero);
		}
		else
		{
			_playMusicOn.RaisePlayEvent(_pauseMusic, _audioConfig, Vector3.zero);
		}
	}
}

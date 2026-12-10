using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class AudioManager : MonoBehaviour
{
	[SerializeField]
	private SoundEmitterPoolSO _pool;

	[SerializeField]
	private int _initialSize = 10;

	[SerializeField]
	private AudioCueEventChannelSO _SFXEventChannel;

	[SerializeField]
	private AudioCueEventChannelSO _musicEventChannel;

	[SerializeField]
	private FloatEventChannelSO _SFXVolumeEventChannel;

	[SerializeField]
	private FloatEventChannelSO _musicVolumeEventChannel;

	[SerializeField]
	private FloatEventChannelSO _masterVolumeEventChannel;

	[SerializeField]
	private AudioMixer audioMixer;

	[SerializeField]
	private float _masterVolume = 1f;

	[SerializeField]
	private float _musicVolume = 1f;

	[SerializeField]
	private float _sfxVolume = 1f;

	private SoundEmitterVault _soundEmitterVault;

	private SoundEmitter _musicSoundEmitter;

	private void Awake()
	{
		_soundEmitterVault = new SoundEmitterVault();
		_pool.Prewarm(_initialSize);
		_pool.SetParent(transform);
	}

	private void OnEnable()
	{
		_SFXEventChannel.OnAudioCuePlayRequested += PlayAudioCue;
		_SFXEventChannel.OnAudioCueStopRequested += StopAudioCue;
		_SFXEventChannel.OnAudioCueFinishRequested += FinishAudioCue;

		_musicEventChannel.OnAudioCuePlayRequested += PlayMusicTrack;
		_musicEventChannel.OnAudioCueStopRequested += StopMusic;

		_masterVolumeEventChannel.OnEventRaised += ChangeMasterVolume;
		_musicVolumeEventChannel.OnEventRaised += ChangeMusicVolume;
		_SFXVolumeEventChannel.OnEventRaised += ChangeSFXVolume;
	}

	private void OnDestroy()
	{
		_SFXEventChannel.OnAudioCuePlayRequested -= PlayAudioCue;
		_SFXEventChannel.OnAudioCueStopRequested -= StopAudioCue;
		_SFXEventChannel.OnAudioCueFinishRequested -= FinishAudioCue;

		_musicEventChannel.OnAudioCuePlayRequested -= PlayMusicTrack;
		_musicEventChannel.OnAudioCueStopRequested -= StopMusic;

		_musicVolumeEventChannel.OnEventRaised -= ChangeMusicVolume;
		_SFXVolumeEventChannel.OnEventRaised -= ChangeSFXVolume;
		_masterVolumeEventChannel.OnEventRaised -= ChangeMasterVolume;
	}

	private void OnValidate()
	{
		if (Application.isPlaying)
		{
			SetGroupVolume("MasterVolume", _masterVolume);
			SetGroupVolume("MusicVolume", _musicVolume);
			SetGroupVolume("SFXVolume", _sfxVolume);
		}
	}

	private void ChangeMasterVolume(float newVolume)
	{
		_masterVolume = newVolume;
		SetGroupVolume("MasterVolume", newVolume);
	}

	private void ChangeMusicVolume(float newVolume)
	{
		_musicVolume = newVolume;
		SetGroupVolume("MusicVolume", newVolume);
	}

	private void ChangeSFXVolume(float newVolume)
	{
		_sfxVolume = newVolume;
		SetGroupVolume("SFXVolume", newVolume);
	}

	public void SetGroupVolume(string parameterName, float normalizedVolume)
	{
		if (!audioMixer.SetFloat(parameterName, (normalizedVolume - 1f) * 80f))
		{
			Debug.LogError("The AudioMixer parameter was not found");
		}
	}

	public float GetGroupVolume(string parameterName)
	{
		if (!audioMixer.GetFloat(parameterName, out var value))
		{
			Debug.LogError("The AudioMixer parameter was not found");
			return 0f;
		}
		return (value / 80f) + 1f;
	}

	private float MixerValueToNormalized(float mixerValue)
	{
		return (mixerValue / 80f) + 1f;
	}

	private float NormalizedToMixerValue(float normalizedValue)
	{
		return (normalizedValue - 1f) * 80f;
	}

	private AudioCueKey PlayMusicTrack(AudioCueSO audioCue, AudioConfigurationSO audioConfiguration, Vector3 positionInSpace)
	{
		float startTime = 0f;
		if (_musicSoundEmitter != null && _musicSoundEmitter.IsPlaying())
		{
			AudioClip clipToPlay = audioCue.GetClips()[0];
			if (_musicSoundEmitter.GetClip() != clipToPlay)
			{
				startTime = _musicSoundEmitter.FadeMusicOut(2f);
			}
			else
			{
				return AudioCueKey.Invalid;
			}
		}

		_musicSoundEmitter = _pool.Request();
		_musicSoundEmitter.FadeMusicIn(audioCue.GetClips()[0], audioConfiguration, 1f, startTime);
		_musicSoundEmitter.OnSoundFinishedPlaying += StopMusicEmitter;

		return AudioCueKey.Invalid;
	}

	private bool StopMusic(AudioCueKey key)
	{
		if (_musicSoundEmitter != null && _musicSoundEmitter.IsPlaying())
		{
			_musicSoundEmitter.Stop();
			return true;
		}
		return false;
	}

	public void TimelineInterruptsMusic()
	{
		if (_musicSoundEmitter != null && _musicSoundEmitter.IsPlaying())
		{
			_musicSoundEmitter.Stop();
		}
	}

	public AudioCueKey PlayAudioCue(AudioCueSO audioCue, AudioConfigurationSO settings, Vector3 position = default(Vector3))
	{
		AudioClip[] clips = audioCue.GetClips();
		SoundEmitter[] emitters = new SoundEmitter[clips.Length];

		for (int i = 0; i < clips.Length; i++)
		{
			emitters[i] = _pool.Request();
			if (emitters[i] != null)
			{
				emitters[i].PlayAudioClip(clips[i], settings, audioCue.looping, position);
				if (!audioCue.looping)
				{
					emitters[i].OnSoundFinishedPlaying += OnSoundEmitterFinishedPlaying;
				}
			}
		}

		return _soundEmitterVault.Add(audioCue, emitters);
	}

	public bool FinishAudioCue(AudioCueKey audioCueKey)
	{
		bool found = _soundEmitterVault.Get(audioCueKey, out SoundEmitter[] emitters);
		if (!found)
		{
			Debug.LogWarning("Finishing an AudioCue was requested, but the AudioCue was not found.");
		}
		else
		{
			foreach (SoundEmitter emitter in emitters)
			{
				emitter.Finish();
				emitter.OnSoundFinishedPlaying += OnSoundEmitterFinishedPlaying;
			}
		}
		return found;
	}

	public bool StopAudioCue(AudioCueKey audioCueKey)
	{
		bool found = _soundEmitterVault.Get(audioCueKey, out SoundEmitter[] emitters);
		if (found)
		{
			foreach (SoundEmitter emitter in emitters)
			{
				StopAndCleanEmitter(emitter);
			}
			_soundEmitterVault.Remove(audioCueKey);
		}
		return found;
	}

	private void OnSoundEmitterFinishedPlaying(SoundEmitter soundEmitter)
	{
		StopAndCleanEmitter(soundEmitter);
	}

	private void StopAndCleanEmitter(SoundEmitter soundEmitter)
	{
		if (!soundEmitter.IsLooping())
		{
			soundEmitter.OnSoundFinishedPlaying -= OnSoundEmitterFinishedPlaying;
		}
		soundEmitter.Stop();
		_pool.Return(soundEmitter);
	}

	private void StopMusicEmitter(SoundEmitter soundEmitter)
	{
		soundEmitter.OnSoundFinishedPlaying -= StopMusicEmitter;
		_pool.Return(soundEmitter);
	}
}

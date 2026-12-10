using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Pooled AudioSource wrapper that plays one clip at a time and raises OnSoundFinishedPlaying when non-looping playback ends or a fade-out completes.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class SoundEmitter : MonoBehaviour
{
	private AudioSource _audioSource;

	public event UnityAction<SoundEmitter> OnSoundFinishedPlaying;

	private void Awake()
	{
		_audioSource = GetComponent<AudioSource>();
		_audioSource.playOnAwake = false;
	}

	/// <summary>Starts the clip at the given world position using the configuration's mixer settings; non-looping playback schedules a finished callback after the clip length.</summary>
	public void PlayAudioClip(AudioClip clip, AudioConfigurationSO settings, bool hasToLoop, Vector3 position = default(Vector3))
	{
		_audioSource.clip = clip;
		settings.ApplyTo(_audioSource);
		_audioSource.transform.position = position;
		_audioSource.loop = hasToLoop;
		_audioSource.time = 0f;
		_audioSource.Play();
		if (!hasToLoop)
		{
			StartCoroutine(FinishedPlaying(clip.length));
		}
	}

	/// <summary>Starts looping playback silently, seeks to startTime when the clip is long enough, then fades up to the configuration's volume over duration.</summary>
	public void FadeMusicIn(AudioClip musicClip, AudioConfigurationSO settings, float duration, float startTime = 0f)
	{
		PlayAudioClip(musicClip, settings, hasToLoop: true, Vector3.zero);
		_audioSource.volume = 0f;
		AudioClip clip = _audioSource.clip;
		if (clip.length >= startTime)
		{
			_audioSource.time = startTime;
		}
		_audioSource.DOFade(settings.Volume, duration);
	}

	/// <summary>Fades to silence over duration and raises OnSoundFinishedPlaying on completion; returns the current playback time so it can be handed to the next track.</summary>
	public float FadeMusicOut(float duration)
	{
		_audioSource.DOFade(0f, duration).onComplete += OnFadeOutComplete;
		return _audioSource.time;
	}

	private void OnFadeOutComplete()
	{
		OnSoundFinishedPlaying(this);
	}

	public AudioClip GetClip()
	{
		return _audioSource.clip;
	}

	public void Resume()
	{
		_audioSource.Play();
	}

	public void Pause()
	{
		_audioSource.Pause();
	}

	public void Stop()
	{
		_audioSource.Stop();
	}

	/// <summary>For looping emitters, disables looping and schedules a finished callback after the remaining portion of the clip.</summary>
	public void Finish()
	{
		if (_audioSource.loop)
		{
			_audioSource.loop = false;
			AudioClip clip = _audioSource.clip;
			float remainingTime = clip.length - _audioSource.time;
			StartCoroutine(FinishedPlaying(remainingTime));
		}
	}

	public bool IsPlaying()
	{
		return _audioSource.isPlaying;
	}

	public bool IsLooping()
	{
		return _audioSource.loop;
	}

	private IEnumerator FinishedPlaying(float clipLength)
	{
		yield return new WaitForSeconds(clipLength);
		OnSoundFinishedPlaying(this);
	}

	private void NotifyBeingDone()
	{
		OnSoundFinishedPlaying(this);
	}
}

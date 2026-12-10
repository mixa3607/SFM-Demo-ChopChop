using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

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

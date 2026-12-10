using System.Collections;
using UnityEngine;

/// <summary>Scene component that plays, stops, and finishes a configured AudioCueSO through an AudioCueEventChannelSO, tracking the returned AudioCueKey.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class AudioCue : MonoBehaviour
{
	[SerializeField]
	private AudioCueSO _audioCue;

	/// <summary>When true, plays the cue one second after Start; cleared on disable to prevent delayed playback.</summary>
	[SerializeField]
	private bool _playOnStart;

	[SerializeField]
	private AudioCueEventChannelSO _audioCueEventChannel;

	[SerializeField]
	private AudioConfigurationSO _audioConfiguration;

	/// <summary>Key returned by the play event and required to later stop or finish this cue instance; Invalid when no cue is active.</summary>
	private AudioCueKey controlKey = AudioCueKey.Invalid;

	private void Start()
	{
		if (_playOnStart)
		{
			StartCoroutine(PlayDelayed());
		}
	}

	private void OnDisable()
	{
		_playOnStart = false;
		StopAudioCue();
	}

	/// <summary>Waits one second, then plays the cue if playback was not disabled in the meantime.</summary>
	private IEnumerator PlayDelayed()
	{
		yield return new WaitForSeconds(1f);
		if (_playOnStart)
		{
			PlayAudioCue();
		}
	}

	/// <summary>Raises the play event at this transform's position and stores the returned key for later stop/finish calls.</summary>
	public void PlayAudioCue()
	{
		controlKey = _audioCueEventChannel.RaisePlayEvent(_audioCue, _audioConfiguration, base.transform.position);
	}

	/// <summary>Requests a stop for the current key, warning if no listener is subscribed, and resets the key when the request is not accepted.</summary>
	public void StopAudioCue()
	{
		if (!(controlKey != AudioCueKey.Invalid))
		{
			return;
		}
		if (_audioCueEventChannel.OnAudioCueStopRequested == null)
		{
			Debug.LogWarning("An AudioCue stop event was requested, but nobody picked it up. Check why there is no AudioManager already loaded, and make sure it's listening on this AudioCue Event channel.");
		}
		else if (_audioCueEventChannel.OnAudioCueStopRequested(controlKey))
		{
			return;
		}
		controlKey = AudioCueKey.Invalid;
	}

	/// <summary>Requests a finish for the current key so the cue can complete naturally, resetting the key when not accepted.</summary>
	public void FinishAudioCue()
	{
		if (!(controlKey != AudioCueKey.Invalid))
		{
			return;
		}
		if (_audioCueEventChannel.OnAudioCueStopRequested == null)
		{
			Debug.LogWarning("An AudioCue finish event was requested, but nobody picked it up. Check why there is no AudioManager already loaded, and make sure it's listening on this AudioCue Event channel.");
		}
		else if (_audioCueEventChannel.OnAudioCueFinishRequested(controlKey))
		{
			return;
		}
		controlKey = AudioCueKey.Invalid;
	}
}

using System.Collections;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class AudioCue : MonoBehaviour
{
	[SerializeField]
	private AudioCueSO _audioCue;

	[SerializeField]
	private bool _playOnStart;

	[SerializeField]
	private AudioCueEventChannelSO _audioCueEventChannel;

	[SerializeField]
	private AudioConfigurationSO _audioConfiguration;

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

	private IEnumerator PlayDelayed()
	{
		yield return new WaitForSeconds(1f);
		if (_playOnStart)
		{
			PlayAudioCue();
		}
	}

	public void PlayAudioCue()
	{
		controlKey = _audioCueEventChannel.RaisePlayEvent(_audioCue, _audioConfiguration, base.transform.position);
	}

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

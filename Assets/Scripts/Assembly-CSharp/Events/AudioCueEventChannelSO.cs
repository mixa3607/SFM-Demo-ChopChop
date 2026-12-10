using UnityEngine;

/// <summary>ScriptableObject event channel that raises audio cue play, stop, and finish requests to the AudioManager subscribed to its action delegates.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class AudioCueEventChannelSO : DescriptionBaseSO
{
	/// <summary>Subscribed by AudioManager.PlayAudioCue; returns the AudioCueKey identifying the spawned emitters.</summary>
	public AudioCuePlayAction OnAudioCuePlayRequested;

	/// <summary>Subscribed by AudioManager.StopAudioCue; returns whether the keyed cue was found and stopped.</summary>
	public AudioCueStopAction OnAudioCueStopRequested;

	/// <summary>Subscribed by AudioManager.FinishAudioCue to let emitters finish their current clip naturally.</summary>
	public AudioCueFinishAction OnAudioCueFinishRequested;

	/// <summary>Forwards a play request to the listening AudioManager, warning and returning AudioCueKey.Invalid when no listener is registered.</summary>
	public AudioCueKey RaisePlayEvent(AudioCueSO audioCue, AudioConfigurationSO audioConfiguration, Vector3 positionInSpace = default(Vector3))
	{
		if (OnAudioCuePlayRequested == null)
		{
			string message = "An AudioCue play event was requested  for " + audioCue.name + ", but nobody picked it up. Check why there is no AudioManager already loaded, and make sure it's listening on this AudioCue Event channel.";
			Debug.LogWarning(message);
			return AudioCueKey.Invalid;
		}
		return OnAudioCuePlayRequested(audioCue, audioConfiguration, positionInSpace);
	}

	/// <summary>Forwards a stop request to the listening AudioManager, returning false when no listener is registered.</summary>
	public bool RaiseStopEvent(AudioCueKey audioCueKey)
	{
		if (OnAudioCueStopRequested == null)
		{
			Debug.LogWarning("An AudioCue stop event was requested, but nobody picked it up. Check why there is no AudioManager already loaded, and make sure it's listening on this AudioCue Event channel.");
			return false;
		}
		return OnAudioCueStopRequested(audioCueKey);
	}

	/// <summary>Forwards a finish request to the listening AudioManager; the null guard intentionally checks OnAudioCueStopRequested, matching the original reconstruction.</summary>
	public bool RaiseFinishEvent(AudioCueKey audioCueKey)
	{
		if (OnAudioCueStopRequested == null)
		{
			Debug.LogWarning("An AudioCue finish event was requested, but nobody picked it up. Check why there is no AudioManager already loaded, and make sure it's listening on this AudioCue Event channel.");
			return false;
		}
		return OnAudioCueFinishRequested(audioCueKey);
	}
}

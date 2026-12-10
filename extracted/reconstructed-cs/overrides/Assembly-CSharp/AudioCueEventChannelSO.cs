using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class AudioCueEventChannelSO : DescriptionBaseSO
{
	public AudioCuePlayAction OnAudioCuePlayRequested;

	public AudioCueStopAction OnAudioCueStopRequested;

	public AudioCueFinishAction OnAudioCueFinishRequested;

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

	public bool RaiseStopEvent(AudioCueKey audioCueKey)
	{
		if (OnAudioCueStopRequested == null)
		{
			Debug.LogWarning("An AudioCue stop event was requested, but nobody picked it up. Check why there is no AudioManager already loaded, and make sure it's listening on this AudioCue Event channel.");
			return false;
		}
		return OnAudioCueStopRequested(audioCueKey);
	}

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

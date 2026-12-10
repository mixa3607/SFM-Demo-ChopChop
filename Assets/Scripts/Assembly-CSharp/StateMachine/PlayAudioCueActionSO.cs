using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>State action asset that, on state enter, raises a play request for its audio cue through the bound audio cue event channel at the state machine's position.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class PlayAudioCueActionSO : StateActionSO<PlayAudioCueAction>
{
	public AudioCueSO audioCue;

	public AudioCueEventChannelSO audioCueEventChannel;

	public AudioConfigurationSO audioConfiguration;
}

using UOP1.StateMachine;
using UnityEngine;

/// <summary>State action that raises a play request on the channel configured in its PlayAudioCueActionSO whenever the owning state is entered.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class PlayAudioCueAction : StateAction
{
	/// <summary>Cached transform of the owning state machine, used as the spatial origin for the audio cue.</summary>
	private Transform _stateMachineTransform;

	private PlayAudioCueActionSO _originSO => (PlayAudioCueActionSO)base.OriginSO;

	public override void Awake(StateMachine stateMachine)
	{
		_stateMachineTransform = stateMachine.transform;
	}

	public override void OnUpdate()
	{
	}

	/// <summary>Forwards the configured cue, configuration, and state machine position to the audio cue event channel's play event.</summary>
	public override void OnStateEnter()
	{
		PlayAudioCueActionSO originSO = _originSO;
		AudioCueEventChannelSO audioCueEventChannel = originSO.audioCueEventChannel;
		AudioCueSO audioCue = originSO.audioCue;
		AudioConfigurationSO audioConfiguration = originSO.audioConfiguration;

		Vector3 positionInSpace = _stateMachineTransform.position;

		audioCueEventChannel.RaisePlayEvent(audioCue, audioConfiguration, positionInSpace);
	}
}

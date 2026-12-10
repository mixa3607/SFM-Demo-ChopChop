using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class PlayAudioCueAction : StateAction
{
	private Transform _stateMachineTransform;

	private PlayAudioCueActionSO _originSO => (PlayAudioCueActionSO)base.OriginSO;

	public override void Awake(StateMachine stateMachine)
	{
		_stateMachineTransform = stateMachine.transform;
	}

	public override void OnUpdate()
	{
	}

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

using UOP1.StateMachine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class HasReceivedEventCondition : Condition
{
	private bool _eventTriggered;

	private HasReceivedEventSO _originSO => (HasReceivedEventSO)base.OriginSO;

	public override void Awake(StateMachine stateMachine)
	{
		_eventTriggered = false;
		_originSO.voidEvent.OnEventRaised += EventReceived;
	}

	protected override bool Statement()
	{
		return _eventTriggered;
	}

	private void EventReceived()
	{
		_eventTriggered = true;
	}

	public override void OnStateExit()
	{
		_eventTriggered = false;
	}
}

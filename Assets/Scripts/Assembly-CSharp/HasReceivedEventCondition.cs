using UOP1.StateMachine;
using UnityEngine.Events;

/// <summary>State-machine condition that becomes true once the VoidEventChannelSO configured on its HasReceivedEventSO fires, and resets when the state exits.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class HasReceivedEventCondition : Condition
{
	/// <summary>Latched flag set when the channel event fires; cleared in Awake and again on state exit.</summary>
	private bool _eventTriggered;

	private HasReceivedEventSO _originSO => (HasReceivedEventSO)base.OriginSO;

	/// <summary>Resets the latch and subscribes EventReceived to the shared void event channel of the origin SO.</summary>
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

	/// <summary>Clears the latch so the condition does not stay satisfied on the next state entry.</summary>
	public override void OnStateExit()
	{
		_eventTriggered = false;
	}
}

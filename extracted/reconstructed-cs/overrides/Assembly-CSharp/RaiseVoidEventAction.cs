using System;
using UOP1.StateMachine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class RaiseVoidEventAction : StateAction
{
	private VoidEventChannelSO _voidEvent;

	public override void Awake(StateMachine stateMachine)
	{
		if (OriginSO is RaiseVoidEventActionSO raiseVoidEventActionSO)
		{
			_voidEvent = raiseVoidEventActionSO.voidEvent;
			return;
		}
		throw new InvalidCastException();
	}

	public override void OnUpdate()
	{
	}

	public override void OnStateEnter()
	{
		VoidEventChannelSO voidEvent = _voidEvent;
		if (voidEvent.OnEventRaised != null)
		{
			voidEvent.OnEventRaised();
		}
	}

	public override void OnStateExit()
	{
	}
}

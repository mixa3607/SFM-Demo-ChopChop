using System;
using UOP1.StateMachine;

/// <summary>State action that invokes the void event channel configured on its originating RaiseVoidEventActionSO whenever the state is entered.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class RaiseVoidEventAction : StateAction
{
	private VoidEventChannelSO _voidEvent;

	/// <summary>Caches the void event channel from the owning RaiseVoidEventActionSO, throwing if the origin is the wrong SO type.</summary>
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

	/// <summary>Fires the cached void event's OnEventRaised callback on state entry when subscribers are registered.</summary>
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

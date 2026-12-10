using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject state action that raises a configured VoidEventChannelSO when the owning state is entered.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class RaiseVoidEventActionSO : StateActionSO
{
	/// <summary>Event channel whose OnEventRaised delegate is invoked on state enter by RaiseVoidEventAction.</summary>
	public VoidEventChannelSO voidEvent;

	protected override StateAction CreateAction()
	{
		return new RaiseVoidEventAction();
	}
}

using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject factory that creates StopMovement state actions, selecting which state-machine phase zeroes the protagonist's movement.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class StopMovementActionSO : StateActionSO
{
	/// <summary>State-machine phase (update, enter, or exit) at which the created StopMovement action clears the protagonist's movement.</summary>
	[SerializeField]
	private StateAction.SpecificMoment _moment;

	public StateAction.SpecificMoment Moment => _moment;

	protected override StateAction CreateAction()
	{
		return new StopMovement();
	}
}

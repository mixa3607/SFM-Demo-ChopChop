using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class StopMovementActionSO : StateActionSO
{
	[SerializeField]
	private StateAction.SpecificMoment _moment;

	public StateAction.SpecificMoment Moment => _moment;

	protected override StateAction CreateAction()
	{
		return new StopMovement();
	}
}

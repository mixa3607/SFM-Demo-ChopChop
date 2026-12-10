using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>Creates an IsActuallyMovingCondition from the inspector-configured speed threshold.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class IsActuallyMovingConditionSO : StateConditionSO
{
	/// <summary>Minimum CharacterController speed in units/second (default 0.02) above which the condition reports movement.</summary>
	[SerializeField]
	private float _treshold = 0.02f;

	protected override Condition CreateCondition()
	{
		return new IsActuallyMovingCondition(_treshold);
	}
}

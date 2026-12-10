using UOP1.StateMachine;
using UnityEngine;

/// <summary>State-machine condition that is true when the state machine's CharacterController moves faster than a squared threshold; instantiated by IsActuallyMovingConditionSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class IsActuallyMovingCondition : Condition
{
	/// <summary>Speed threshold (default 0.02 from IsActuallyMovingConditionSO) compared against the controller velocity's magnitude.</summary>
	private float _treshold;

	private CharacterController _characterController;

	public override void Awake(StateMachine stateMachine)
	{
		_characterController = stateMachine.GetComponent<CharacterController>();
	}

	public IsActuallyMovingCondition(float treshold)
	{
		_treshold = treshold;
	}

	protected override bool Statement()
	{
		Vector3 velocity = _characterController.velocity;
		return velocity.sqrMagnitude > _treshold * _treshold;
	}
}

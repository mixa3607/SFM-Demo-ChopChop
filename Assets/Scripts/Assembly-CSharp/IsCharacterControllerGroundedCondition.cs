using UOP1.StateMachine;
using UnityEngine;

/// <summary>State condition that evaluates true while the owning state machine's CharacterController reports isGrounded.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class IsCharacterControllerGroundedCondition : Condition
{
	private CharacterController _characterController;

	public override void Awake(StateMachine stateMachine)
	{
		CharacterController component = stateMachine.GetComponent<CharacterController>();
		_characterController = component;
	}

	protected override bool Statement()
	{
		return _characterController.isGrounded;
	}
}

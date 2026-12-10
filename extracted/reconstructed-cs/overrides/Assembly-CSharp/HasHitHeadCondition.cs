using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class HasHitHeadCondition : Condition
{
	private Protagonist _protagonistScript;

	private CharacterController _characterController;

	private Transform _transform;

	public override void Awake(StateMachine stateMachine)
	{
		_transform = stateMachine.GetComponent<Transform>();
		_protagonistScript = stateMachine.GetComponent<Protagonist>();
		_characterController = stateMachine.GetComponent<CharacterController>();
	}

	protected override bool Statement()
	{
		if (_protagonistScript.movementVector.y > 0f
			&& (int)_characterController.collisionFlags == 2)
		{
			_protagonistScript.jumpInput = false;
			_protagonistScript.movementVector.y = 0f;
			return true;
		}
		return false;
	}
}

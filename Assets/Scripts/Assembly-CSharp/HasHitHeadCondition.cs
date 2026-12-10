using UOP1.StateMachine;
using UnityEngine;

/// <summary>State machine condition that fires when the protagonist is moving upward but the CharacterController reports a ceiling collision, cancelling the jump.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class HasHitHeadCondition : Condition
{
	private Protagonist _protagonistScript;

	/// <summary>Used to read collisionFlags and detect an overhead (Above) hit.</summary>
	private CharacterController _characterController;

	/// <summary>Cached state-machine transform, resolved during Awake alongside the other components.</summary>
	private Transform _transform;

	public override void Awake(StateMachine stateMachine)
	{
		_transform = stateMachine.GetComponent<Transform>();
		_protagonistScript = stateMachine.GetComponent<Protagonist>();
		_characterController = stateMachine.GetComponent<CharacterController>();
	}

	/// <summary>Returns true and zeroes upward velocity when rising into a ceiling (collisionFlags == 2, i.e. CollisionFlags.Above); otherwise returns false.</summary>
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

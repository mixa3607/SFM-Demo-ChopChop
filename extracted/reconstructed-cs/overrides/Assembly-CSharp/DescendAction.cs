using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class DescendAction : StateAction
{
	private Protagonist _protagonistScript;

	private float _verticalMovement;

	public override void Awake(StateMachine stateMachine)
	{
		_protagonistScript = stateMachine.GetComponent<Protagonist>();
	}

	public override void OnStateEnter()
	{
		_verticalMovement = _protagonistScript.movementVector.y;
		_protagonistScript.jumpInput = false;
	}

	public override void OnUpdate()
	{
		Vector3 gravity = Physics.gravity;
		float newVerticalMovement = _verticalMovement + Time.deltaTime * (gravity.y * Protagonist.GRAVITY_MULTIPLIER);
		newVerticalMovement = Mathf.Clamp(newVerticalMovement, Protagonist.MAX_FALL_SPEED, Protagonist.MAX_RISE_SPEED);
		_verticalMovement = newVerticalMovement;
		_protagonistScript.movementVector.y = newVerticalMovement;
	}
}

using UOP1.StateMachine;
using UnityEngine;

/// <summary>State action that integrates gravity into the protagonist's vertical movement while descending, clamping to the fall/rise speed limits.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class DescendAction : StateAction
{
	private Protagonist _protagonistScript;

	/// <summary>Persisted vertical velocity carried across updates for the current descend state.</summary>
	private float _verticalMovement;

	public override void Awake(StateMachine stateMachine)
	{
		_protagonistScript = stateMachine.GetComponent<Protagonist>();
	}

	/// <summary>Captures the protagonist's current vertical velocity and clears jump input so descent is not interrupted.</summary>
	public override void OnStateEnter()
	{
		_verticalMovement = _protagonistScript.movementVector.y;
		_protagonistScript.jumpInput = false;
	}

	/// <summary>Applies gravity scaled by GRAVITY_MULTIPLIER each frame and writes the clamped velocity back to the movement vector.</summary>
	public override void OnUpdate()
	{
		Vector3 gravity = Physics.gravity;
		float newVerticalMovement = _verticalMovement + Time.deltaTime * (gravity.y * Protagonist.GRAVITY_MULTIPLIER);
		newVerticalMovement = Mathf.Clamp(newVerticalMovement, Protagonist.MAX_FALL_SPEED, Protagonist.MAX_RISE_SPEED);
		_verticalMovement = newVerticalMovement;
		_protagonistScript.movementVector.y = newVerticalMovement;
	}
}

using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class ApplyMovementVectorAction : StateAction
{
	private Protagonist _protagonistScript;

	private CharacterController _characterController;

	public override void Awake(StateMachine stateMachine)
	{
		_protagonistScript = stateMachine.GetComponent<Protagonist>();
		_characterController = stateMachine.GetComponent<CharacterController>();
	}

	public override void OnUpdate()
	{
		Vector3 movementVector = _protagonistScript.movementVector;
		_characterController.Move(movementVector * Time.deltaTime);
		_protagonistScript.movementVector = _characterController.velocity;
	}
}

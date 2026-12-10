using UOP1.StateMachine;

/// <summary>State action that pins the Protagonist's vertical velocity to the SO's constant verticalPull (default -5) every update while grounded, overriding gravity/air motion.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class GroundGravityAction : StateAction
{
	private Protagonist _protagonistScript;

	private new GroundGravityActionSO _originSO => (GroundGravityActionSO)OriginSO;

	public override void Awake(StateMachine stateMachine)
	{
		_protagonistScript = stateMachine.GetComponent<Protagonist>();
	}

	/// <summary>Stamps a fixed downward Y velocity onto movementVector so jumping/falling physics is suppressed during this state.</summary>
	public override void OnUpdate()
	{
		_protagonistScript.movementVector.y = _originSO.verticalPull;
	}
}

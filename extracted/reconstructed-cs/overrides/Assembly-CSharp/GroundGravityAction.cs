using UOP1.StateMachine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class GroundGravityAction : StateAction
{
	private Protagonist _protagonistScript;

	private new GroundGravityActionSO _originSO => (GroundGravityActionSO)OriginSO;

	public override void Awake(StateMachine stateMachine)
	{
		_protagonistScript = stateMachine.GetComponent<Protagonist>();
	}

	public override void OnUpdate()
	{
		_protagonistScript.movementVector.y = _originSO.verticalPull;
	}
}

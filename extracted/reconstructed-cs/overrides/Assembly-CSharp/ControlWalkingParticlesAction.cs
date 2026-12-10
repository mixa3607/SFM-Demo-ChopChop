using UOP1.StateMachine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class ControlWalkingParticlesAction : StateAction
{
	private PlayerEffectController _dustController;

	public override void Awake(StateMachine stateMachine)
	{
		_dustController = stateMachine.GetComponent<PlayerEffectController>();
	}

	public override void OnStateEnter()
	{
		_dustController.EnableWalkParticles();
	}

	public override void OnStateExit()
	{
		_dustController.DisableWalkParticles();
	}

	public override void OnUpdate()
	{
	}
}

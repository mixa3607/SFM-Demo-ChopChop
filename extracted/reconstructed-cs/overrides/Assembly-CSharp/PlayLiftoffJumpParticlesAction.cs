using UOP1.StateMachine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class PlayLiftoffJumpParticlesAction : StateAction
{
	private PlayerEffectController _dustController;

	public override void Awake(StateMachine stateMachine)
	{
		PlayerEffectController component = stateMachine.GetComponent<PlayerEffectController>();
		_dustController = component;
	}

	public override void OnStateEnter()
	{
		_dustController.PlayLandParticles(1f);
	}

	public override void OnUpdate()
	{
	}
}

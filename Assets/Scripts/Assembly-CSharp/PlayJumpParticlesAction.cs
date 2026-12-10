using UOP1.StateMachine;

/// <summary>State action instantiated by PlayJumpParticlesActionSO that triggers PlayerEffectController.PlayJumpParticles when its state is entered.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class PlayJumpParticlesAction : StateAction
{
	private PlayerEffectController _dustController;

	public override void Awake(StateMachine stateMachine)
	{
		PlayerEffectController component = stateMachine.GetComponent<PlayerEffectController>();
		_dustController = component;
	}

	public override void OnStateEnter()
	{
		PlayerEffectController dustController = _dustController;
		dustController.PlayJumpParticles();
	}

	public override void OnUpdate()
	{
	}
}

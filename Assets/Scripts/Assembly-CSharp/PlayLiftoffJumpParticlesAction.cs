using UOP1.StateMachine;

/// <summary>State action that obtains the player's PlayerEffectController on Awake and fires its particle effect when the liftoff jump state is entered.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class PlayLiftoffJumpParticlesAction : StateAction
{
	private PlayerEffectController _dustController;

	/// <summary>Caches the PlayerEffectController from the state machine's GameObject for later particle playback.</summary>
	public override void Awake(StateMachine stateMachine)
	{
		PlayerEffectController component = stateMachine.GetComponent<PlayerEffectController>();
		_dustController = component;
	}

	/// <summary>Triggers the controller's land particle burst at full intensity when this state is entered.</summary>
	public override void OnStateEnter()
	{
		_dustController.PlayLandParticles(1f);
	}

	public override void OnUpdate()
	{
	}
}

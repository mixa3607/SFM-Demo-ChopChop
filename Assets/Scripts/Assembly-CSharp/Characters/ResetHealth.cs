using UOP1.StateMachine;

/// <summary>State action that revives the owning state machine's Damageable when the state exits, restoring it to full health.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class ResetHealth : StateAction
{
	private Damageable _damageableEntity;

	public override void Awake(StateMachine stateMachine)
	{
		_damageableEntity = stateMachine.GetComponent<Damageable>();
	}

	public override void OnUpdate()
	{
	}

	/// <summary>Revives the cached Damageable, resetting its health and clearing its dead flag without firing death events.</summary>
	public override void OnStateExit()
	{
		_damageableEntity.Revive();
	}
}

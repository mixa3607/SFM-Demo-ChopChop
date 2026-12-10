using UOP1.StateMachine;

/// <summary>State action that clears the Damageable.GetHit flag when the get-hit state exits, so the entity can register future hits.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class ResetGetHitState : StateAction
{
	private Damageable _damageableEntity;

	public override void Awake(StateMachine stateMachine)
	{
		Damageable component = stateMachine.GetComponent<Damageable>();
		_damageableEntity = component;
	}

	public override void OnUpdate()
	{
	}

	/// <summary>Resets Damageable.GetHit, which ReceiveAnAttack sets on each hit, completing the get-hit reaction cycle.</summary>
	public override void OnStateExit()
	{
		_damageableEntity.GetHit = false;
	}
}

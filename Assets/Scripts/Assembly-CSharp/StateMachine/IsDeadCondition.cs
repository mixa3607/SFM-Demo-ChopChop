using UOP1.StateMachine;

/// <summary>State-machine condition that evaluates true while the state machine's Damageable reports IsDead, driving the death state transition.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class IsDeadCondition : Condition
{
	private Damageable _damageableScript;

	public override void Awake(StateMachine stateMachine)
	{
		_damageableScript = stateMachine.GetComponent<Damageable>();
	}

	protected override bool Statement()
	{
		return _damageableScript.IsDead;
	}
}

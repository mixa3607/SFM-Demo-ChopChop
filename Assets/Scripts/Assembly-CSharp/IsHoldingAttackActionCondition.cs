using UOP1.StateMachine;

/// <summary>State-machine condition that is satisfied while the protagonist holds the attack input.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class IsHoldingAttackActionCondition : Condition
{
	/// <summary>Protagonist resolved from the state machine, whose attackInput gates this condition.</summary>
	private Protagonist _protagonistScript;

	public override void Awake(StateMachine stateMachine)
	{
		Protagonist component = stateMachine.GetComponent<Protagonist>();
		_protagonistScript = component;
	}

	protected override bool Statement()
	{
		Protagonist protagonistScript = _protagonistScript;
		return protagonistScript.attackInput;
	}
}

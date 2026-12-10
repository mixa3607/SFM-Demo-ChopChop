using UOP1.StateMachine;

/// <summary>State machine condition that always evaluates to false, backing the AlwaysFalseConditionSO ScriptableObject.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class AlwaysFalseCondition : Condition
{
	protected override bool Statement()
	{
		return false;
	}
}

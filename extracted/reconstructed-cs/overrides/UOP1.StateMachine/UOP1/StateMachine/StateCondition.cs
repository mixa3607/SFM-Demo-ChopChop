namespace UOP1.StateMachine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-23-43-957Z-b4b1f9c3", Notes = 0)]
public readonly struct StateCondition
{
	internal readonly StateMachine _stateMachine;

	internal readonly Condition _condition;

	internal readonly bool _expectedResult;

	public StateCondition(StateMachine stateMachine, Condition condition, bool expectedResult)
	{
		_stateMachine = stateMachine;
		_condition = condition;
		_expectedResult = expectedResult;
	}

	public bool IsMet()
	{
		return _condition.GetStatement() == _expectedResult;
	}
}

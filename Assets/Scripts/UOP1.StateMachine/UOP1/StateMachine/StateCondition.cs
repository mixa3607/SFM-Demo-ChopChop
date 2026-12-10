namespace UOP1.StateMachine
{
	/// <summary>Pairs a Condition instance with the boolean result it must produce for its owning StateTransition to fire.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-23-43-957Z-b4b1f9c3", Notes = 0)]
	public readonly struct StateCondition
	{
		/// <summary>State machine that owns the evaluated condition instance.</summary>
		internal readonly StateMachine _stateMachine;
	
		internal readonly Condition _condition;
	
		/// <summary>Boolean the condition's cached statement must equal for this condition to be satisfied.</summary>
		internal readonly bool _expectedResult;
	
		public StateCondition(StateMachine stateMachine, Condition condition, bool expectedResult)
		{
			_stateMachine = stateMachine;
			_condition = condition;
			_expectedResult = expectedResult;
		}
	
		/// <summary>Returns whether the condition's cached statement matches the expected result, without re-evaluating it.</summary>
		public bool IsMet()
		{
			return _condition.GetStatement() == _expectedResult;
		}
	}
	
}
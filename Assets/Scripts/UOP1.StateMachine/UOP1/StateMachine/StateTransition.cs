namespace UOP1.StateMachine
{
	/// <summary>Owns one state's outgoing transition: its condition groups and the target State to enter when a group evaluates true.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-23-43-957Z-b4b1f9c3", Notes = 0)]
	public class StateTransition : IStateComponent
	{
		private State _targetState;
	
		private StateCondition[] _conditions;
	
		/// <summary>Number of consecutive conditions in each AND/OR group; an empty array is normalized to a single empty group.</summary>
		private int[] _resultGroups;
	
		/// <summary>Per-group evaluation results reused across a single ShouldTransition pass.</summary>
		private bool[] _results;
	
		internal StateTransition()
		{
		}
	
		public StateTransition(State targetState, StateCondition[] conditions, int[] resultGroups = null)
		{
			Init(targetState, conditions, resultGroups);
		}
	
		internal void Init(State targetState, StateCondition[] conditions, int[] resultGroups = null)
		{
			_targetState = targetState;
			_conditions = conditions;
			if (resultGroups == null || resultGroups.Length == 0)
			{
				resultGroups = new int[1];
			}
			_resultGroups = resultGroups;
			_results = new bool[_resultGroups.Length];
		}
	
		/// <summary>Outputs the target state and returns true when any condition group is satisfied; the misspelled name is preserved from the original API.</summary>
		public bool TryGetTransiton(out State state)
		{
			state = ShouldTransition() ? _targetState : null;
			return state != null;
		}
	
		public void OnStateEnter()
		{
			for (int i = 0; i < _conditions.Length; i++)
			{
				_conditions[i]._condition.OnStateEnter();
			}
		}
	
		public void OnStateExit()
		{
			for (int i = 0; i < _conditions.Length; i++)
			{
				_conditions[i]._condition.OnStateExit();
			}
		}
	
		/// <summary>Evaluates condition groups in order, short-circuiting inside a group so a failed condition skips that group's remaining conditions.</summary>
		private bool ShouldTransition()
		{
			int count = _resultGroups.Length;
			int groupIndex = 0;
			int conditionIndex = 0;
			while (groupIndex < count && conditionIndex < _conditions.Length)
			{
				for (int i = 0; i < _resultGroups[groupIndex]; i++)
				{
					if (i == 0 || _results[groupIndex])
					{
						_results[groupIndex] = _conditions[conditionIndex].IsMet();
					}
					conditionIndex++;
				}
				groupIndex++;
			}
	
			bool result = false;
			for (int i = 0; i < count && !result; i++)
			{
				result = _results[i];
			}
			return result;
		}
	
		/// <summary>Clears each condition's cached statement so conditions are re-evaluated on the next transition check.</summary>
		internal void ClearConditionsCache()
		{
			for (int i = 0; i < _conditions.Length; i++)
			{
				_conditions[i]._condition.ClearStatementCache();
			}
		}
	}
	
}
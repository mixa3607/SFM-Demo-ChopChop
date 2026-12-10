using UOP1.StateMachine.ScriptableObjects;

namespace UOP1.StateMachine
{
	/// <summary>Runtime instance of a StateSO that the StateMachine enters, exits, and updates each frame.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-23-43-957Z-b4b1f9c3", Notes = 0)]
	public class State
	{
		/// <summary>Authoring asset this runtime state was instantiated from.</summary>
		internal StateSO _originSO;
	
		/// <summary>Owning StateMachine used to resolve components and current state.</summary>
		internal StateMachine _stateMachine;
	
		/// <summary>Transitions evaluated in order; the first satisfied one selects the next state.</summary>
		internal StateTransition[] _transitions;
	
		/// <summary>Actions executed on state enter, update, and exit.</summary>
		internal StateAction[] _actions;
	
		internal State()
		{
		}
	
		public State(StateSO originSO, StateMachine stateMachine, StateTransition[] transitions, StateAction[] actions)
		{
			_originSO = originSO;
			_stateMachine = stateMachine;
			_transitions = transitions;
			_actions = actions;
		}
	
		public void OnStateEnter()
		{
			OnStateEnter(_transitions);
			OnStateEnter(_actions);
			static void OnStateEnter(IStateComponent[] comps)
			{
				for (int i = 0; i < comps.Length; i++)
				{
					comps[i].OnStateEnter();
				}
			}
		}
	
		public void OnUpdate()
		{
			for (int i = 0; i < _actions.Length; i++)
			{
				_actions[i].OnUpdate();
			}
		}
	
		public void OnStateExit()
		{
			OnStateExit(_transitions);
			OnStateExit(_actions);
			static void OnStateExit(IStateComponent[] comps)
			{
				for (int i = 0; i < comps.Length; i++)
				{
					comps[i].OnStateExit();
				}
			}
		}
	
		/// <summary>Finds the first satisfied transition, clears all condition caches, and outputs the target state.</summary>
		public bool TryGetTransition(out State state)
		{
			state = null;
			for (int i = 0; i < _transitions.Length; i++)
			{
				if (_transitions[i].TryGetTransiton(out state))
				{
					break;
				}
			}
			for (int i = 0; i < _transitions.Length; i++)
			{
				_transitions[i].ClearConditionsCache();
			}
			return state != null;
		}
	}
	
}
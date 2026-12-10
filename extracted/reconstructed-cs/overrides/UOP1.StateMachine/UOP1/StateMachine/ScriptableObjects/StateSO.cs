using System.Collections.Generic;
using UnityEngine;

namespace UOP1.StateMachine.ScriptableObjects
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-23-43-957Z-b4b1f9c3", Notes = 0)]
	[CreateAssetMenu]
	public class StateSO : ScriptableObject
	{
		[SerializeField]
		private StateActionSO[] _actions;

		internal State GetState(StateMachine stateMachine, Dictionary<ScriptableObject, object> createdInstances)
		{
			if (createdInstances.TryGetValue(this, out object cachedState))
				return (State)cachedState;

			State state = new State();
			createdInstances.Add(this, state);

			state._originSO = this;
			state._stateMachine = stateMachine;
			state._transitions = new StateTransition[0];
			state._actions = GetActions(_actions, stateMachine, createdInstances);

			return state;
		}

		private static StateAction[] GetActions(StateActionSO[] scriptableActions, StateMachine stateMachine, Dictionary<ScriptableObject, object> createdInstances)
		{
			int count = scriptableActions.Length;
			StateAction[] actions = new StateAction[count];
			for (int i = 0; i < count; i++)
			{
				actions[i] = scriptableActions[i].GetAction(stateMachine, createdInstances);
			}

			return actions;
		}
	}
}

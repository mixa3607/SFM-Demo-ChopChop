using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UOP1.StateMachine.ScriptableObjects
{
	/// <summary>ScriptableObject asset authoring state-machine edges that are compiled into runtime State and StateTransition graphs on initialization.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-23-43-957Z-b4b1f9c3", Notes = 0)]
	[CreateAssetMenu]
	public class TransitionTableSO : ScriptableObject
	{
		/// <summary>One authored edge: the source state, the target state, and the conditions that must hold to take it.</summary>
		[Serializable]
		public struct TransitionItem
		{
			public StateSO FromState;

			public StateSO ToState;

			public ConditionUsage[] Conditions;
		}

		/// <summary>A condition reference paired with its required result and the operator combining it with the next condition.</summary>
		[Serializable]
		public struct ConditionUsage
		{
			public Result ExpectedResult;

			public StateConditionSO Condition;

			public Operator Operator;
		}

		public enum Result
		{
			True,
			False
		}

		public enum Operator
		{
			And,
			Or
		}

		/// <summary>Authored edges grouped by FromState so each source state's outgoing transitions are built together.</summary>
		[SerializeField]
		private TransitionItem[] _transitions;

		/// <summary>Instantiates every authored state and its outgoing transitions, returning the first state as the machine's initial state.</summary>
		internal State GetInitialState(StateMachine stateMachine)
		{
			var states = new List<State>();
			var transitions = new List<StateTransition>();
			var createdInstances = new Dictionary<ScriptableObject, object>();

			IEnumerable<IGrouping<StateSO, TransitionItem>> initialStateGroups =
				_transitions.GroupBy(transition => transition.FromState);

			foreach (IGrouping<StateSO, TransitionItem> stateTransitions in initialStateGroups)
			{
				StateSO currentState = stateTransitions.Key;
				if (currentState == null)
				{
					throw new ArgumentNullException("Key", "TransitionTable: " + name);
				}

				State state = currentState.GetState(stateMachine, createdInstances);
				states.Add(state);
				transitions.Clear();

				foreach (TransitionItem transition in stateTransitions)
				{
					StateSO toState = transition.ToState;
					if (toState == null)
					{
						throw new ArgumentNullException("ToState",
							"TransitionTable: " + name + ", From State: " + currentState.name);
					}

					State targetState = toState.GetState(stateMachine, createdInstances);
					ProcessConditionUsages(stateMachine, transition.Conditions, createdInstances,
						out StateCondition[] conditions, out int[] resultGroups);

					var stateTransition = new StateTransition();
					stateTransition.Init(targetState, conditions, resultGroups);
					transitions.Add(stateTransition);
				}

				state._transitions = transitions.ToArray();
			}

			if (states.Count == 0)
			{
				throw new InvalidOperationException("TransitionTable " + name + " is empty.");
			}

			return states[0];
		}

		/// <summary>Creates runtime StateConditions and counts per OR group, where consecutive conditions joined by And share one group.</summary>
		private static void ProcessConditionUsages(StateMachine stateMachine, ConditionUsage[] conditionUsages,
			Dictionary<ScriptableObject, object> createdInstances, out StateCondition[] conditions, out int[] resultGroups)
		{
			int numConditions = conditionUsages.Length;
			conditions = new StateCondition[numConditions];

			for (int i = 0; i < numConditions; i++)
			{
				conditions[i] = conditionUsages[i].Condition.GetCondition(stateMachine,
					conditionUsages[i].ExpectedResult == Result.True, createdInstances);
			}

			var groups = new List<int>();
			int groupIndex = 0;
			for (int i = 0; i < numConditions; i++)
			{
				groups.Add(1);
				while (i < numConditions - 1 && conditionUsages[i].Operator == Operator.And)
				{
					i++;
					groups[groupIndex]++;
				}

				groupIndex++;
			}

			resultGroups = groups.ToArray();
		}
	}
}

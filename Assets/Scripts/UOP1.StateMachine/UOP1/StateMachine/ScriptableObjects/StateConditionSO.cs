using System.Collections.Generic;
using UnityEngine;

namespace UOP1.StateMachine.ScriptableObjects
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-23-43-957Z-b4b1f9c3", Notes = 0)]
	public abstract class StateConditionSO : ScriptableObject
	{
		/// <summary>Returns a StateCondition whose shared Condition instance is created and Awake-initialized on first use, keyed by this asset in createdInstances.</summary>
		internal StateCondition GetCondition(StateMachine stateMachine, bool expectedResult, Dictionary<ScriptableObject, object> createdInstances)
		{
			if (!createdInstances.TryGetValue(this, out object condition))
			{
				Condition newCondition = CreateCondition();
				newCondition._originSO = this;
				createdInstances.Add(this, newCondition);
				newCondition.Awake(stateMachine);
				condition = newCondition;
			}
			return new StateCondition(stateMachine, (Condition)condition, expectedResult);
		}
	
		protected abstract Condition CreateCondition();
	}
	
	public abstract class StateConditionSO<T> : StateConditionSO where T : Condition, new()
	{
		protected override Condition CreateCondition()
		{
			return new T();
		}
	}
	
}
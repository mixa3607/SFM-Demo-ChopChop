using System.Collections.Generic;
using UnityEngine;

namespace UOP1.StateMachine.ScriptableObjects
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-23-43-957Z-b4b1f9c3", Notes = 0)]
	public abstract class StateActionSO : DescriptionSMActionBaseSO
	{
		/// <summary>Returns the cached StateAction for this asset, or creates one, records it in createdInstances, links its origin SO, and awakens it.</summary>
		internal StateAction GetAction(StateMachine stateMachine, Dictionary<ScriptableObject, object> createdInstances)
		{
			if (createdInstances.TryGetValue(this, out object createdInstance))
			{
				return (StateAction)createdInstance;
			}
	
			StateAction stateAction = CreateAction();
			createdInstances.Add(this, stateAction);
			stateAction._originSO = this;
			stateAction.Awake(stateMachine);
			return stateAction;
		}
	
		protected abstract StateAction CreateAction();
	}
	
	public abstract class StateActionSO<T> : StateActionSO where T : StateAction, new()
	{
		protected override StateAction CreateAction()
		{
			return new T();
		}
	}
	
}
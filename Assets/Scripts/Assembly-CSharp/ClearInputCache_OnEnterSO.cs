using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject factory that creates the ClearInputCache_OnEnter state action, which on state enter clears the protagonist's jump input and resets the interaction type to None.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class ClearInputCache_OnEnterSO : StateActionSO
{
	protected override StateAction CreateAction()
	{
		return new ClearInputCache_OnEnter();
	}
}

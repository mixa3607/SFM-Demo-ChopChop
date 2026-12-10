using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject factory that creates the StopAgent state action, which stops the NavMeshAgent when its state is entered.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class StopAgentSO : StateActionSO
{
	protected override StateAction CreateAction()
	{
		return new StopAgent();
	}
}

using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject factory that creates the ResetHealth state action, which revives the entity's Damageable when the state is exited.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class ResetHealthSO : StateActionSO
{
	protected override StateAction CreateAction()
	{
		return new ResetHealth();
	}
}

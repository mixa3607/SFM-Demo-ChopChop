using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject that creates the ResetGetHitState action, which clears the Damageable's GetHit flag when the state exits.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class ResetGetHitStateSO : StateActionSO
{
	protected override StateAction CreateAction()
	{
		return new ResetGetHitState();
	}
}

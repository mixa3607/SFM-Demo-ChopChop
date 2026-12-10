using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>State action asset that instantiates DestroyEntity, which destroys the state machine's GameObject on state enter.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class DestroyEntitySO : StateActionSO
{
	protected override StateAction CreateAction()
	{
		return new DestroyEntity();
	}
}

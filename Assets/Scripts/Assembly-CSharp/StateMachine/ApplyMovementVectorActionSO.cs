using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject asset that instantiates ApplyMovementVectorAction, which passes the protagonist's movement vector to the CharacterController each update.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class ApplyMovementVectorActionSO : StateActionSO<ApplyMovementVectorAction>
{
}

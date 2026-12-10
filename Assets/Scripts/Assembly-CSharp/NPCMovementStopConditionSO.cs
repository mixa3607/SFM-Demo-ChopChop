using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>Creatable asset that supplies the NPCMovementStopCondition, which stops an NPC state once NPCMovementConfig.StopDuration has elapsed since state entry.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class NPCMovementStopConditionSO : StateConditionSO<NPCMovementStopCondition>
{
}

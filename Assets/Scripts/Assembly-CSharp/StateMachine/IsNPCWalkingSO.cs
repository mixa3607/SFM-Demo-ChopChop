using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject asset that instantiates IsNPCWalkingCondition, which evaluates true while the NPC's npcState is Walk.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class IsNPCWalkingSO : StateConditionSO<IsNPCWalkingCondition>
{
}

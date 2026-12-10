using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject asset that spawns HasHitHeadCondition, which is true while the character is moving upward and colliding with a ceiling.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class HasHitHeadConditionSO : StateConditionSO<HasHitHeadCondition>
{
}

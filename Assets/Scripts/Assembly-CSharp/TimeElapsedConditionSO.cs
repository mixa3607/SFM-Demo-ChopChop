using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject configuring a TimeElapsedCondition, which returns true once this duration has elapsed since state entry.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class TimeElapsedConditionSO : StateConditionSO<TimeElapsedCondition>
{
	/// <summary>Seconds that must pass after state entry before the paired TimeElapsedCondition reports true.</summary>
	public float timerLength = 0.5f;
}

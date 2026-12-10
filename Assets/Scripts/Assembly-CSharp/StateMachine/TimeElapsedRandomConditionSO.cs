using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>Scriptable condition config that fails until each state's randomized timer length, drawn once from [minTimerLength, maxTimerLength], has elapsed.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class TimeElapsedRandomConditionSO : StateConditionSO<TimeElapsedRandomCondition>
{
	/// <summary>Lower bound in seconds for each randomized timer interval.</summary>
	public float minTimerLength = 0.5f;

	/// <summary>Upper bound in seconds for each randomized timer interval.</summary>
	public float maxTimerLength = 0.5f;
}

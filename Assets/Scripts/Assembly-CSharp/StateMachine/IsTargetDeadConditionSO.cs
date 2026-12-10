using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject factory that creates an IsTargetDeadCondition, which succeeds when the critter's current target is dead (or when either the critter or target is missing).</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class IsTargetDeadConditionSO : StateConditionSO
{
	protected override Condition CreateCondition()
	{
		return new IsTargetDeadCondition();
	}
}

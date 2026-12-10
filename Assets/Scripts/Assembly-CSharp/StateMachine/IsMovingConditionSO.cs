using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>Creatable asset that configures the moving-input threshold used by the IsMovingCondition state-machine condition.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class IsMovingConditionSO : StateConditionSO<IsMovingCondition>
{
	/// <summary>Minimum squared horizontal movement-input magnitude (x*x + z*z) required to count as moving; compared against Protagonist.movementInput.</summary>
	public float treshold = 0.02f;
}

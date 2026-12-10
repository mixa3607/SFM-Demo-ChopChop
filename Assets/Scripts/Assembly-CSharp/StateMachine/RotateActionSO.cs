using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject config for RotateAction, exposed via CreateAssetMenu so rotation tuning can be authored as an asset.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class RotateActionSO : StateActionSO<RotateAction>
{
	/// <summary>Smoothing time (seconds) passed to Mathf.SmoothDamp when the protagonist rotates toward its movement direction.</summary>
	public float turnSmoothTime = 0.2f;
}

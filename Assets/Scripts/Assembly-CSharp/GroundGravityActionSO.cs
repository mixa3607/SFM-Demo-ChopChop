using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject asset that configures a GroundGravityAction and supplies its downward vertical velocity.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class GroundGravityActionSO : StateActionSO<GroundGravityAction>
{
	/// <summary>Y velocity applied to the protagonist's movementVector each update while on the ground (default -5).</summary>
	public float verticalPull = -5f;
}

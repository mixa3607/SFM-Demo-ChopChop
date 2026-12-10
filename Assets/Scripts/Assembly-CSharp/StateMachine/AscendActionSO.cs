using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject configuring the AscendAction; supplies the initial upward movement used by the Ascend state.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class AscendActionSO : StateActionSO<AscendAction>
{
	/// <summary>Upward movement speed assigned to the AscendAction's vertical velocity on state entry, before gravity takes over.</summary>
	public float initialJumpForce = 6f;
}

using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>Scriptable-object configuration for HorizontalMoveAction, supplying the speed applied to the protagonist's horizontal input each frame.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class HorizontalMoveActionSO : StateActionSO<HorizontalMoveAction>
{
	/// <summary>Multiplier applied to the protagonist's X and Z movement input to produce the horizontal movement vector.</summary>
	public float speed = 8f;
}

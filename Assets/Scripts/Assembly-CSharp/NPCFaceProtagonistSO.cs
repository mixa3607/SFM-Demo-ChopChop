using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject that configures an NPCFaceProtagonist action to continuously rotate its owner toward the player.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class NPCFaceProtagonistSO : StateActionSO
{
	/// <summary>Transform anchor providing the protagonist position that the owning NPC faces while the action is active.</summary>
	public TransformAnchor playerAnchor;

	protected override StateAction CreateAction()
	{
		return new NPCFaceProtagonist();
	}
}

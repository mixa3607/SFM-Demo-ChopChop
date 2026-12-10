using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>State-action asset whose CreateAction builds a CritterFaceProtagonist that turns its actor to face the configured player transform.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class CritterFaceProtagonistSO : StateActionSO
{
	/// <summary>Anchor supplying the player's Transform that the spawned action rotates the critter toward each update.</summary>
	public TransformAnchor playerAnchor;

	protected override StateAction CreateAction()
	{
		return new CritterFaceProtagonist();
	}
}

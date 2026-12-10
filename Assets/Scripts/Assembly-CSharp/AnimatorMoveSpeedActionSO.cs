using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>State action asset that creates an AnimatorMoveSpeedAction feeding the protagonist's movement-input magnitude into a chosen animator float parameter.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
[CreateAssetMenu]
public class AnimatorMoveSpeedActionSO : StateActionSO
{
	/// <summary>Animator float parameter (hashed once at action creation) that receives the current movement-input magnitude each state update.</summary>
	public string parameterName;

	protected override StateAction CreateAction()
	{
		int parameterHash = Animator.StringToHash(parameterName);
		return new AnimatorMoveSpeedAction(parameterHash);
	}
}

using UnityEngine;

/// <summary>StateMachineBehaviour that picks one of two idle variants on state entry and exposes it through the animator's "RandomIdle" integer parameter.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class RandomIdleAnimationBehaviour : StateMachineBehaviour
{
	/// <summary>Sets the "RandomIdle" animator integer to 0 or 1 so the blend tree plays a random idle animation variant.</summary>
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		int value = Random.Range(0, 2);
		animator.SetInteger("RandomIdle", value);
	}
}

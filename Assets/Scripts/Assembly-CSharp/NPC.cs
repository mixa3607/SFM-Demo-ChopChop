using System.Collections;
using UnityEngine;

/// <summary>Drives a state-machine-driven town character's NPCState, which StepController flips to Idle/Talk around dialogue and IsNPC*Condition reads to gate transitions.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class NPC : MonoBehaviour
{
	/// <summary>Current behavior state observed by IsNPCIdleCondition, IsNPCWalkingCondition and IsNPCTalkingCondition.</summary>
	public NPCState npcState;

	/// <summary>Other NPC objects whose state StepController forces to Idle when a dialogue starts and back to Talk when it ends.</summary>
	public GameObject[] talkingTo;

	/// <summary>Requests a delayed transition to NPCState.Walk via the WaitBeforeSwitch coroutine.</summary>
	public void SwitchToWalkState()
	{
		StartCoroutine(WaitBeforeSwitch());
	}

	/// <summary>Waits a random 0-4 seconds so the walk switch is staggered, then sets npcState to Walk.</summary>
	private IEnumerator WaitBeforeSwitch()
	{
		yield return new WaitForSeconds(Random.Range(0, 4));
		npcState = NPCState.Walk;
	}
}

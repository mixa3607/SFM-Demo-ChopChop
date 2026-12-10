using System.Collections;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class NPC : MonoBehaviour
{
	public NPCState npcState;

	public GameObject[] talkingTo;

	public void SwitchToWalkState()
	{
		StartCoroutine(WaitBeforeSwitch());
	}

	private IEnumerator WaitBeforeSwitch()
	{
		yield return new WaitForSeconds(Random.Range(0, 4));
		npcState = NPCState.Walk;
	}
}

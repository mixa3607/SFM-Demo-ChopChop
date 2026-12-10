using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>CreateAssetMenu-backed StateActionSO that instantiates the NPCMoveToNextDestination action, which advances an NPC's movement strategy toward its next roaming or pathway destination.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class NPCMoveToNextDestinationSO : StateActionSO
{
	protected override StateAction CreateAction()
	{
		return new NPCMoveToNextDestination();
	}
}

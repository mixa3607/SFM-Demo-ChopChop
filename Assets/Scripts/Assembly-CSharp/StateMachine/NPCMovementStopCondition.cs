using UOP1.StateMachine;
using UnityEngine;

/// <summary>State-machine condition that becomes true once the NPC has remained in the state for the configured StopDuration, driving timed pauses in NPCMovement.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class NPCMovementStopCondition : Condition
{
	/// <summary>Scene time captured on state enter, used as the baseline for measuring elapsed stop duration.</summary>
	private float _startTime;

	private NPCMovement _npcMovement;

	public override void Awake(StateMachine stateMachine)
	{
		_npcMovement = stateMachine.GetComponent<NPCMovement>();
	}

	public override void OnStateEnter()
	{
		_startTime = Time.time;
	}

	/// <summary>Returns true when the time elapsed since state entry reaches the NPCMovementConfig StopDuration.</summary>
	protected override bool Statement()
	{
		return Time.time >= _npcMovement.NPCMovementConfig.StopDuration + _startTime;
	}
}

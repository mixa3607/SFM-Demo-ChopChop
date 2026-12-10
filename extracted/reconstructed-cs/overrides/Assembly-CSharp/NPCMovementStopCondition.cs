using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class NPCMovementStopCondition : Condition
{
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

	protected override bool Statement()
	{
		return Time.time >= _npcMovement.NPCMovementConfig.StopDuration + _startTime;
	}
}

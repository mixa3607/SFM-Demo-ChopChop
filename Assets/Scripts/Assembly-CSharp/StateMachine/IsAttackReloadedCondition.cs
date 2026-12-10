using UOP1.StateMachine;
using UnityEngine;

/// <summary>State machine condition that becomes true once the child Attack's configured reload duration has elapsed since the state was entered.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class IsAttackReloadedCondition : Condition
{
	private float _startTime;

	private float _reloadDuration;

	public override void Awake(StateMachine stateMachine)
	{
		Attack attack = stateMachine.gameObject.GetComponentInChildren<Attack>(includeInactive: true);
		_reloadDuration = attack.AttackConfig.AttackReloadDuration;
	}

	public override void OnStateEnter()
	{
		_startTime = Time.time;
	}

	protected override bool Statement()
	{
		return Time.time >= _startTime + _reloadDuration;
	}
}

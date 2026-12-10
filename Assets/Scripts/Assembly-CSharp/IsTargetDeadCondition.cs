using UOP1.StateMachine;
using UnityEngine;

/// <summary>State machine condition that succeeds when the owning Critter has no current target or its target Damageable reports IsDead.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class IsTargetDeadCondition : Condition
{
	/// <summary>Critter cached from the state machine GameObject in Awake so Statement can read currentTarget synchronously.</summary>
	private Critter _critterScript;

	public override void Awake(StateMachine stateMachine)
	{
		_critterScript = stateMachine.GetComponent<Critter>();
	}

	/// <summary>Returns true when no target is assigned (Critter clears it on death) or the assigned target is dead.</summary>
	protected override bool Statement()
	{
		if (_critterScript != null && _critterScript.currentTarget != null)
		{
			return _critterScript.currentTarget.IsDead;
		}
		return true;
	}
}

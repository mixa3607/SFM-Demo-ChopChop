using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class IsTargetDeadCondition : Condition
{
	private Critter _critterScript;

	public override void Awake(StateMachine stateMachine)
	{
		_critterScript = stateMachine.GetComponent<Critter>();
	}

	protected override bool Statement()
	{
		if (_critterScript != null && _critterScript.currentTarget != null)
		{
			return _critterScript.currentTarget.IsDead;
		}
		return true;
	}
}

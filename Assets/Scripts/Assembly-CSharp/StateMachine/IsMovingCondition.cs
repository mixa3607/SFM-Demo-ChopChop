using UOP1.StateMachine;
using UnityEngine;

/// <summary>State-machine condition that passes when the protagonist's squared horizontal input magnitude exceeds the threshold configured on its IsMovingConditionSO origin.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 1)]
public class IsMovingCondition : Condition
{
	private Protagonist _protagonistScript;

	private IsMovingConditionSO _originSO => (IsMovingConditionSO)OriginSO;

	public override void Awake(StateMachine stateMachine)
	{
		_protagonistScript = stateMachine.GetComponent<Protagonist>();
	}

	protected override bool Statement()
	{
		Vector3 movementInput = _protagonistScript.movementInput;
		return movementInput.x * movementInput.x + movementInput.z * movementInput.z > _originSO.treshold;
	}
}

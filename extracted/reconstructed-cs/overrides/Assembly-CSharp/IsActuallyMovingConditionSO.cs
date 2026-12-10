using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class IsActuallyMovingConditionSO : StateConditionSO
{
	[SerializeField]
	private float _treshold = 0.02f;

	protected override Condition CreateCondition()
	{
		return new IsActuallyMovingCondition(_treshold);
	}
}

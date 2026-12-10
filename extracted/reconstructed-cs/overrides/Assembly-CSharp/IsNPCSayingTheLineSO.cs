using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
[CreateAssetMenu]
public class IsNPCSayingTheLineSO : StateConditionSO
{
	[SerializeField]
	private DialogueLineChannelSO _onLineDisplayed;

	[SerializeField]
	private ActorSO _protagonistActor;

	protected override Condition CreateCondition()
	{
		return new IsNPCSayingTheLineCondition(_onLineDisplayed, _protagonistActor);
	}
}

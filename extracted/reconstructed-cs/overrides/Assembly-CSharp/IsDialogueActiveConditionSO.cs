using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
[CreateAssetMenu]
public class IsDialogueActiveConditionSO : StateConditionSO
{
	[SerializeField]
	private DialogueDataChannelSO _startDialogueEvent;

	[SerializeField]
	private IntEventChannelSO _endDialogueEvent;

	protected override Condition CreateCondition()
	{
		return new IsDialogueActiveCondition(_startDialogueEvent, _endDialogueEvent);
	}
}

using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>State condition asset that reports whether a dialogue line has been displayed since the state was entered.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
[CreateAssetMenu]
public class IsANewLineDisplayedSO : StateConditionSO
{
	/// <summary>Dialogue line channel the condition subscribes to in order to detect a newly displayed line.</summary>
	[SerializeField]
	private DialogueLineChannelSO _onLineDisplayed;

	protected override Condition CreateCondition()
	{
		return new IsANewLineDisplayedCondition(_onLineDisplayed);
	}
}

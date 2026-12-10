using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>State machine condition asset that reports whether a dialogue is currently active, driven by the paired start/end dialogue event channels.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
[CreateAssetMenu]
public class IsDialogueActiveConditionSO : StateConditionSO
{
	/// <summary>Dialogue channel whose raise marks the dialogue as active.</summary>
	[SerializeField]
	private DialogueDataChannelSO _startDialogueEvent;

	/// <summary>Integer channel whose raise (dialogue type) marks the dialogue as finished.</summary>
	[SerializeField]
	private IntEventChannelSO _endDialogueEvent;

	protected override Condition CreateCondition()
	{
		return new IsDialogueActiveCondition(_startDialogueEvent, _endDialogueEvent);
	}
}

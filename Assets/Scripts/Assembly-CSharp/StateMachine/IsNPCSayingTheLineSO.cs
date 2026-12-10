using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>State-machine condition asset that is true while a dialogue line is being spoken by an actor other than the configured protagonist.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
[CreateAssetMenu]
public class IsNPCSayingTheLineSO : StateConditionSO
{
	/// <summary>Dialogue line channel subscribed to; each raised line updates whether the speaker is the protagonist.</summary>
	[SerializeField]
	private DialogueLineChannelSO _onLineDisplayed;

	/// <summary>Actor treated as the protagonist, compared by name against the line's speaker.</summary>
	[SerializeField]
	private ActorSO _protagonistActor;

	protected override Condition CreateCondition()
	{
		return new IsNPCSayingTheLineCondition(_onLineDisplayed, _protagonistActor);
	}
}

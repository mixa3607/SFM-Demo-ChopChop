using UOP1.StateMachine;
using UnityEngine.Localization;

/// <summary>State-machine condition that holds true when the most recently displayed dialogue line is spoken by someone other than the protagonist actor.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class IsNPCSayingTheLineCondition : Condition
{
	/// <summary>Dialogue-line channel subscribed while the state is active; each raised line updates the NPC-speaking flag.</summary>
	private DialogueLineChannelSO _sayLineEvent;

	/// <summary>Actor whose lines are treated as the protagonist's and therefore do not count as NPC speech.</summary>
	private ActorSO _protagonistActor;

	/// <summary>Latest evaluation of whether the displayed speaker differs from the protagonist.</summary>
	private bool _isNPCSayingTheLine;

	public IsNPCSayingTheLineCondition(DialogueLineChannelSO sayLineEvent, ActorSO protagonistActor)
	{
		_sayLineEvent = sayLineEvent;
		_protagonistActor = protagonistActor;
	}

	protected override bool Statement()
	{
		return _isNPCSayingTheLine;
	}

	public override void OnStateEnter()
	{
		if (_sayLineEvent != null)
		{
			_sayLineEvent.OnEventRaised += OnLineDisplayed;
		}
	}

	public override void OnStateExit()
	{
		if (_sayLineEvent != null)
		{
			_sayLineEvent.OnEventRaised -= OnLineDisplayed;
		}
	}

	/// <summary>Compares the speaking actor's name against the protagonist to update the NPC-speaking flag.</summary>
	private void OnLineDisplayed(LocalizedString line, ActorSO actor)
	{
		_isNPCSayingTheLine = actor.ActorName != _protagonistActor.ActorName;
	}
}

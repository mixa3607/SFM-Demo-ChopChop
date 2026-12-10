using UOP1.StateMachine;
using UnityEngine.Localization;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class IsNPCSayingTheLineCondition : Condition
{
	private DialogueLineChannelSO _sayLineEvent;

	private ActorSO _protagonistActor;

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

	private void OnLineDisplayed(LocalizedString line, ActorSO actor)
	{
		_isNPCSayingTheLine = actor.ActorName != _protagonistActor.ActorName;
	}
}

using UOP1.StateMachine;
using UnityEngine.Localization;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class IsANewLineDisplayedCondition(DialogueLineChannelSO sayLineEvent) : Condition
{
	private DialogueLineChannelSO _sayLineEvent = sayLineEvent;

	private bool _isAnewLineDisplayed;

	protected override bool Statement()
	{
		return _isAnewLineDisplayed;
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
		_isAnewLineDisplayed = false;
	}

	private void OnLineDisplayed(LocalizedString line, ActorSO actor)
	{
		_isAnewLineDisplayed = true;
	}
}

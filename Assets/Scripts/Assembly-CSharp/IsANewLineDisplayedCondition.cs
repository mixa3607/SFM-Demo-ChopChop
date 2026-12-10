using UOP1.StateMachine;
using UnityEngine.Localization;

/// <summary>State-machine condition that becomes true once its dialogue-line channel raises a line, subscribing on state enter and clearing on state exit.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class IsANewLineDisplayedCondition : Condition
{
	private DialogueLineChannelSO _sayLineEvent;

	/// <summary>Set by the line-displayed handler and reset to false when the state exits.</summary>
	private bool _isAnewLineDisplayed;

	public IsANewLineDisplayedCondition(DialogueLineChannelSO sayLineEvent)
	{
		_sayLineEvent = sayLineEvent;
	}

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

	/// <summary>Channel callback fired when a dialogue line is raised, marking a new line as displayed.</summary>
	private void OnLineDisplayed(LocalizedString line, ActorSO actor)
	{
		_isAnewLineDisplayed = true;
	}
}

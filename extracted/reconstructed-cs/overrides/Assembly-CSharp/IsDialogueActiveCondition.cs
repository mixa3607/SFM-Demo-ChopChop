using UOP1.StateMachine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class IsDialogueActiveCondition : Condition
{
	private DialogueDataChannelSO _startDialogueEvent;

	private IntEventChannelSO _endDialogueEvent;

	private bool _isDialogueActive;

	public IsDialogueActiveCondition(DialogueDataChannelSO startDialogueEvent, IntEventChannelSO endDialogueEvent)
	{
		_startDialogueEvent = startDialogueEvent;
		_endDialogueEvent = endDialogueEvent;
	}

	protected override bool Statement()
	{
		return _isDialogueActive;
	}

	public override void OnStateEnter()
	{
		if (_startDialogueEvent != null)
		{
			_startDialogueEvent.OnEventRaised += OnDialogueStart;
		}
		if (_endDialogueEvent != null)
		{
			_endDialogueEvent.OnEventRaised += OnDialogueEnd;
		}
	}

	public override void OnStateExit()
	{
		if (_startDialogueEvent != null)
		{
			_startDialogueEvent.OnEventRaised -= OnDialogueStart;
		}
		if (_endDialogueEvent != null)
		{
			_endDialogueEvent.OnEventRaised -= OnDialogueEnd;
		}
	}

	private void OnDialogueStart(DialogueDataSO dialogue)
	{
		_isDialogueActive = true;
	}

	private void OnDialogueEnd(int dialogueType)
	{
		_isDialogueActive = false;
	}
}

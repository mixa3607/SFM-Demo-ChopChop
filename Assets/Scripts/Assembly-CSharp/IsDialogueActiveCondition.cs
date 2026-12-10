using UOP1.StateMachine;
using UnityEngine.Events;

/// <summary>State-machine condition that stays true between a start-dialogue and end-dialogue channel event, subscribing to both only while the state is active.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class IsDialogueActiveCondition : Condition
{
	private DialogueDataChannelSO _startDialogueEvent;

	private IntEventChannelSO _endDialogueEvent;

	/// <summary>Latched flag set by the start event and cleared by the end event; read by Statement while the state is running.</summary>
	private bool _isDialogueActive;

	public IsDialogueActiveCondition(DialogueDataChannelSO startDialogueEvent, IntEventChannelSO endDialogueEvent)
	{
		_startDialogueEvent = startDialogueEvent;
		_endDialogueEvent = endDialogueEvent;
	}

	/// <summary>Returns the latched dialogue-active flag so the state machine can evaluate the transition.</summary>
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

	/// <summary>Clears the active flag regardless of the dialogue type payload, since any end-dialogue signal terminates the condition.</summary>
	private void OnDialogueEnd(int dialogueType)
	{
		_isDialogueActive = false;
	}
}

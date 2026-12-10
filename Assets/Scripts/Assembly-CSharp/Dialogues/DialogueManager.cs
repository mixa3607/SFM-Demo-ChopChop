using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

/// <summary>Drives dialogue playback line by line over the dialogue event channels, resolving each line's speaker from the configured actor list and reacting to player advance input.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class DialogueManager : MonoBehaviour
{
	[SerializeField]
	private List<ActorSO> _actorsList;

	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private GameStateSO _gameState;

	[SerializeField]
	private DialogueDataChannelSO _startDialogue;

	[SerializeField]
	private DialogueChoiceChannelSO _makeDialogueChoiceEvent;

	[SerializeField]
	private DialogueLineChannelSO _openUIDialogueEvent;

	[SerializeField]
	private DialogueChoicesChannelSO _showChoicesUIEvent;

	[SerializeField]
	private IntEventChannelSO _endDialogueWithTypeEvent;

	[SerializeField]
	private VoidEventChannelSO _continueWithStep;

	[SerializeField]
	private VoidEventChannelSO _playIncompleteDialogue;

	[SerializeField]
	private VoidEventChannelSO _makeWinningChoice;

	[SerializeField]
	private VoidEventChannelSO _makeLosingChoice;

	private int _counterDialogue;

	private int _counterLine;

	private DialogueDataSO _currentDialogue;

	private bool _reachedEndOfDialogue => _counterDialogue >= _currentDialogue.Lines.Count;

	private bool _reachedEndOfLine
	{
		get
		{
			Line line = _currentDialogue.Lines[_counterDialogue];
			return _counterLine >= line.TextList.Count;
		}
	}

	private void Start()
	{
		_startDialogue.OnEventRaised += DisplayDialogueData;
	}

	public void DisplayDialogueData(DialogueDataSO dialogueDataSO)
	{
		if (_gameState.CurrentGameState != GameState.Dialogue && _gameState.CurrentGameState != GameState.Cutscene)
		{
			_gameState.UpdateGameState(GameState.Dialogue);
		}

		_counterDialogue = 0;
		_counterLine = 0;
		_inputReader.EnableDialogueInput();
		_inputReader.AdvanceDialogueEvent += OnAdvance;
		_currentDialogue = dialogueDataSO;

		if (_currentDialogue.Lines == null)
		{
			Debug.LogError("Check Dialogue");
			return;
		}

		ActorSO actor = _actorsList.Find(candidate => candidate.ActorId == _currentDialogue.Lines[_counterDialogue].Actor);
		DisplayDialogueLine(_currentDialogue.Lines[_counterDialogue].TextList[_counterLine], actor);
	}

	public void DisplayDialogueLine(LocalizedString dialogueLine, ActorSO actor)
	{
		_openUIDialogueEvent.RaiseEvent(dialogueLine, actor);
	}

	private void OnAdvance()
	{
		_counterLine++;

		Line line = _currentDialogue.Lines[_counterDialogue];
		if (_counterLine < line.TextList.Count)
		{
			ActorSO actor = _actorsList.Find(candidate => candidate.ActorId == _currentDialogue.Lines[_counterDialogue].Actor);
			DisplayDialogueLine(line.TextList[_counterLine], actor);
			return;
		}

		if (line.Choices != null && line.Choices.Count > 0)
		{
			DisplayChoices(line.Choices);
			return;
		}

		_counterDialogue++;
		if (_counterDialogue >= _currentDialogue.Lines.Count)
		{
			DialogueEndedAndCloseDialogueUI();
			return;
		}

		_counterLine = 0;
		ActorSO nextActor = _actorsList.Find(candidate => candidate.ActorId == _currentDialogue.Lines[_counterDialogue].Actor);
		DisplayDialogueLine(_currentDialogue.Lines[_counterDialogue].TextList[_counterLine], nextActor);
	}

	private void DisplayChoices(List<Choice> choices)
	{
		_inputReader.AdvanceDialogueEvent -= OnAdvance;
		_makeDialogueChoiceEvent.OnEventRaised += MakeDialogueChoice;
		_showChoicesUIEvent.RaiseEvent(choices);
	}

	private void MakeDialogueChoice(Choice choice)
	{
		_makeDialogueChoiceEvent.OnEventRaised -= MakeDialogueChoice;

		switch (choice.ActionType)
		{
		case ChoiceActionType.DoNothing:
			if (choice.NextDialogue == null)
			{
				DialogueEndedAndCloseDialogueUI();
				return;
			}
			break;
		case ChoiceActionType.ContinueWithStep:
			if (_continueWithStep != null)
			{
				_continueWithStep.RaiseEvent();
			}
			break;
		case ChoiceActionType.WinningChoice:
			if (_makeWinningChoice != null)
			{
				_makeWinningChoice.RaiseEvent();
			}
			return;
		case ChoiceActionType.LosingChoice:
			if (_makeLosingChoice != null)
			{
				_makeLosingChoice.RaiseEvent();
			}
			return;
		case ChoiceActionType.IncompleteStep:
			if (_playIncompleteDialogue != null)
			{
				_playIncompleteDialogue.RaiseEvent();
			}
			break;
		default:
			return;
		}

		if (choice.NextDialogue != null)
		{
			DisplayDialogueData(choice.NextDialogue);
		}
	}

	/// <summary>Notifies listeners that a cutscene-owned dialogue finished, reporting the default dialogue type before handing control back.</summary>
	public void CutsceneDialogueEnded()
	{
		if (_endDialogueWithTypeEvent != null)
		{
			_endDialogueWithTypeEvent.RaiseEvent((int)DialogueType.DefaultDialogue);
		}
	}

	private void DialogueEndedAndCloseDialogueUI()
	{
		if (_currentDialogue.EndOfDialogueEvent != null)
		{
			_currentDialogue.EndOfDialogueEvent.RaiseEvent();
		}

		if (_endDialogueWithTypeEvent != null)
		{
			_endDialogueWithTypeEvent.RaiseEvent((int)_currentDialogue.DialogueType);
		}

		_inputReader.AdvanceDialogueEvent -= OnAdvance;
		_gameState.ResetToPreviousGameState();

		if (_gameState.CurrentGameState == GameState.Gameplay || _gameState.CurrentGameState == GameState.Combat)
		{
			_inputReader.EnableGameplayInput();
		}
	}
}

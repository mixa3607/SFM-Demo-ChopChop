using System;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Metadata;

/// <summary>A selectable dialogue response whose action type decides how DialogueManager advances or ends the conversation.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[Serializable]
public class Choice
{
	[SerializeField]
	private LocalizedString _response;

	[SerializeField]
	private DialogueDataSO _nextDialogue;

	/// <summary>Dialog flow action applied when this choice is picked by the player.</summary>
	[SerializeField]
	private ChoiceActionType _actionType;

	public LocalizedString Response => _response;

	public DialogueDataSO NextDialogue => _nextDialogue;

	public ChoiceActionType ActionType => _actionType;

	public void SetNextDialogue(DialogueDataSO dialogue)
	{
		_nextDialogue = dialogue;
	}

	public Choice(Choice choice)
	{
		_response = choice._response;
		_nextDialogue = choice._nextDialogue;
	}

	public Choice(LocalizedString response)
	{
		_response = response;
	}

	/// <summary>Parses the enum name stored in a localization comment's text into the choice's action type.</summary>
	public void SetChoiceAction(Comment comment)
	{
		_actionType = (ChoiceActionType)Enum.Parse(typeof(ChoiceActionType), comment.CommentText, ignoreCase: false);
	}
}

using System;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Metadata;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[Serializable]
public class Choice
{
	[SerializeField]
	private LocalizedString _response;

	[SerializeField]
	private DialogueDataSO _nextDialogue;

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

	public void SetChoiceAction(Comment comment)
	{
		_actionType = (ChoiceActionType)Enum.Parse(typeof(ChoiceActionType), comment.CommentText, ignoreCase: false);
	}
}

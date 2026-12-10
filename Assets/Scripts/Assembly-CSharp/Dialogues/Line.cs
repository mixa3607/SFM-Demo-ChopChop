using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Metadata;

/// <summary>One entry in a DialogueDataSO: the speaking actor, sequential localized text pages, and optional branching choices.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[Serializable]
public class Line
{
	[SerializeField]
	private ActorID _actorID;

	/// <summary>Localized text pages advanced one per input, until choices or the next line is reached.</summary>
	[SerializeField]
	private List<LocalizedString> _textList = null;

	/// <summary>Branching options shown by DialogueManager once all text pages of this line are exhausted; may be null.</summary>
	[SerializeField]
	private List<Choice> _choices;

	public ActorID Actor => _actorID;

	public List<LocalizedString> TextList => _textList;

	public List<Choice> Choices => _choices;

	/// <summary>Parses the actor name from an imported comment's text into the ActorID enum for this line's speaker.</summary>
	public void SetActor(Comment comment)
	{
		_actorID = (ActorID)Enum.Parse(typeof(ActorID), comment.CommentText, ignoreCase: false);
	}
}

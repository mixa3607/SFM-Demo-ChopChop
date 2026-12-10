using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Metadata;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[Serializable]
public class Line
{
	[SerializeField]
	private ActorID _actorID;

	[SerializeField]
	private List<LocalizedString> _textList = null;

	[SerializeField]
	private List<Choice> _choices;

	public ActorID Actor => _actorID;

	public List<LocalizedString> TextList => _textList;

	public List<Choice> Choices => _choices;

	public void SetActor(Comment comment)
	{
		_actorID = (ActorID)Enum.Parse(typeof(ActorID), comment.CommentText, ignoreCase: false);
	}
}

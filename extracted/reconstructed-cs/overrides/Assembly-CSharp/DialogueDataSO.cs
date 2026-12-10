using System.Collections.Generic;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class DialogueDataSO : ScriptableObject
{
	[SerializeField]
	private List<Line> _lines;

	[SerializeField]
	private DialogueType _dialogueType;

	[SerializeField]
	private VoidEventChannelSO _endOfDialogueEvent;

	public VoidEventChannelSO EndOfDialogueEvent => _endOfDialogueEvent;

	public List<Line> Lines => _lines;

	public DialogueType DialogueType
	{
		get
		{
			return _dialogueType;
		}
		set
		{
			_dialogueType = value;
		}
	}

	public void FinishDialogue()
	{
		if (_endOfDialogueEvent != null && _endOfDialogueEvent.OnEventRaised != null)
		{
			_endOfDialogueEvent.OnEventRaised();
		}
	}
}

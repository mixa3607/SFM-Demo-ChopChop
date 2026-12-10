using System.Collections.Generic;
using UnityEngine;

/// <summary>ScriptableObject asset describing one dialogue: its ordered lines, its DialogueType classification, and the end-of-dialogue channel raised when it completes.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class DialogueDataSO : ScriptableObject
{
	[SerializeField]
	private List<Line> _lines;

	/// <summary>Classifies this dialogue (start/completion/incompletion/default) so DialogueManager can report the outcome via the int end-dialogue event.</summary>
	[SerializeField]
	private DialogueType _dialogueType;

	/// <summary>Channel raised by FinishDialogue so listeners such as StepController can react to dialogue completion.</summary>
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

	/// <summary>Raises the end-of-dialogue channel when it is assigned and has at least one subscriber.</summary>
	public void FinishDialogue()
	{
		if (_endOfDialogueEvent != null && _endOfDialogueEvent.OnEventRaised != null)
		{
			_endOfDialogueEvent.OnEventRaised();
		}
	}
}

/// <summary>Classifies a DialogueDataSO so DialogueManager can report the dialogue's outcome by casting it to an int on the end-dialogue event channel.</summary>
public enum DialogueType
{
	StartDialogue,
	CompletionDialogue,
	IncompletionDialogue,
	DefaultDialogue
}

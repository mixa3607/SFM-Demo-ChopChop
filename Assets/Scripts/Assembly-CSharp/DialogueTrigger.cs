using UnityEngine;

/// <summary>Starts playback of its assigned DialogueDataSO through the DialogueManager whenever a collider enters this trigger.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
public class DialogueTrigger : MonoBehaviour
{
	[SerializeField]
	private DialogueManager _dialogueManager;

	[SerializeField]
	private DialogueDataSO _dialogueData;

	private void OnTriggerEnter(Collider other)
	{
		_dialogueManager.DisplayDialogueData(_dialogueData);
	}
}

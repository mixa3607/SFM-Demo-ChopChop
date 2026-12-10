using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that broadcasts the Choice picked in the dialogue choice UI to interested listeners such as DialogueManager.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class DialogueChoiceChannelSO : ScriptableObject
{
	/// <summary>Subscribers react to the player's selected Choice; DialogueManager.MakeDialogueChoice subscribes while choices are displayed.</summary>
	public UnityAction<Choice> OnEventRaised;

	/// <summary>Broadcasts the selected Choice; called by UIDialogueChoiceFiller.ButtonClicked when a choice button is pressed.</summary>
	public void RaiseEvent(Choice choice)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(choice);
		}
	}
}

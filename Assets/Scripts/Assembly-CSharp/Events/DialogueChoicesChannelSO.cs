using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that broadcasts the dialogue Choice list; DialogueManager raises it and UIDialogueManager subscribes to populate the choice UI.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class DialogueChoicesChannelSO : DescriptionBaseSO
{
	/// <summary>Subscribed to by listeners such as UIDialogueManager.ShowChoices, invoked with the available choices.</summary>
	public UnityAction<List<Choice>> OnEventRaised;

	/// <summary>Notifies all listeners of the current dialogue's Choice options, if any are subscribed.</summary>
	public void RaiseEvent(List<Choice> choices)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(choices);
		}
	}
}

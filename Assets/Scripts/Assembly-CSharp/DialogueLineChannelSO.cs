using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;

/// <summary>ScriptableObject event channel that broadcasts a localized dialogue line together with the actor speaking it; DialogueManager raises it and the dialogue UI and cutscene conditions subscribe.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class DialogueLineChannelSO : DescriptionBaseSO
{
	/// <summary>Subscribers (such as UIManager and dialogue conditions) receive the line and its speaking actor when RaiseEvent is called.</summary>
	public UnityAction<LocalizedString, ActorSO> OnEventRaised;

	/// <summary>Broadcasts the given dialogue line and speaking actor to all registered listeners, if any.</summary>
	public void RaiseEvent(LocalizedString line, ActorSO actor)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(line, actor);
		}
	}
}

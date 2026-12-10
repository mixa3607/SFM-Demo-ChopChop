using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel broadcast through InteractionManager that carries the ActorSO of the character entering dialogue.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class DialogueActorChannelSO : DescriptionBaseSO
{
	/// <summary>Subscribers receive the ActorSO of the speaking character when RaiseEvent is invoked.</summary>
	public UnityAction<ActorSO> OnEventRaised;

	/// <summary>Broadcasts the given actor to all subscribers, doing nothing when none are registered.</summary>
	public void RaiseEvent(ActorSO actor)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(actor);
		}
	}
}

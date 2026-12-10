using UnityEngine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class DialogueActorChannelSO : DescriptionBaseSO
{
	public UnityAction<ActorSO> OnEventRaised;

	public void RaiseEvent(ActorSO actor)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(actor);
		}
	}
}

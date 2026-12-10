using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class DialogueLineChannelSO : DescriptionBaseSO
{
	public UnityAction<LocalizedString, ActorSO> OnEventRaised;

	public void RaiseEvent(LocalizedString line, ActorSO actor)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(line, actor);
		}
	}
}

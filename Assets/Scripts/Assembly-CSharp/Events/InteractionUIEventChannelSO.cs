using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that toggles the interaction UI, driven by InteractionManager and consumed by UIManager.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class InteractionUIEventChannelSO : DescriptionBaseSO
{
	/// <summary>Raised with whether the interaction panel should be visible plus the current interaction type (InteractionType.None when hiding).</summary>
	public UnityAction<bool, InteractionType> OnEventRaised;

	/// <summary>Broadcasts an interaction UI visibility change to all subscribed listeners.</summary>
	public void RaiseEvent(bool state, InteractionType interactionType)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(state, interactionType);
		}
	}
}

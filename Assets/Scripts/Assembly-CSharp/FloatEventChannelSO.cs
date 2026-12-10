using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that broadcasts a single float to subscribers, used to relay volume-level changes between settings UI and audio systems.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class FloatEventChannelSO : DescriptionBaseSO
{
	/// <summary>Subscriber list (e.g. AudioManager) invoked with the broadcast float value when RaiseEvent fires.</summary>
	public UnityAction<float> OnEventRaised;

	/// <summary>Broadcasts the supplied float to all listeners if any are registered.</summary>
	public void RaiseEvent(float value)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(value);
		}
	}
}

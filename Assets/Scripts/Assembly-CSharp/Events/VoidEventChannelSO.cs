using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel without payload; subscribers hook OnEventRaised and RaiseEvent forwards the signal to all of them.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class VoidEventChannelSO : DescriptionBaseSO
{
	/// <summary>Listener list invoked by RaiseEvent; consumers subscribe in OnEnable and unsubscribe in OnDisable.</summary>
	public UnityAction OnEventRaised;

	/// <summary>Broadcasts the event to all currently registered OnEventRaised listeners, doing nothing when no one is subscribed.</summary>
	public void RaiseEvent()
	{
		if (OnEventRaised != null)
		{
			OnEventRaised();
		}
	}
}

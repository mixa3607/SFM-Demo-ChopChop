using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that broadcasts a single int payload (e.g. heal amount or dialogue type) to subscribers such as IntEventListener and StepController's EndDialogue handler.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class IntEventChannelSO : DescriptionBaseSO
{
	public UnityAction<int> OnEventRaised;

	/// <summary>Broadcasts the supplied int to every subscribed listener, doing nothing when no listeners are registered.</summary>
	public void RaiseEvent(int value)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(value);
		}
	}
}

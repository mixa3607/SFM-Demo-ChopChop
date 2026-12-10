using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that broadcasts an NPCMovementConfigSO so subscribed NPCMovement instances swap their movement settings.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class NPCMovementEventChannelSO : DescriptionBaseSO
{
	/// <summary>Subscribers such as NPCMovement register their Respond handler here to receive the broadcasted movement config.</summary>
	public UnityAction<NPCMovementConfigSO> OnEventRaised;

	/// <summary>Broadcasts the given config to all subscribers; no-op when nothing is subscribed.</summary>
	public void RaiseEvent(NPCMovementConfigSO value)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(value);
		}
	}
}

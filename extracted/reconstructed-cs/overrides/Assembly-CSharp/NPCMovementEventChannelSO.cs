using UnityEngine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class NPCMovementEventChannelSO : DescriptionBaseSO
{
	public UnityAction<NPCMovementConfigSO> OnEventRaised;

	public void RaiseEvent(NPCMovementConfigSO value)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(value);
		}
	}
}

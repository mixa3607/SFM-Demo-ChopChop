using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel broadcasting the spawned player's Transform; SpawnSystem raises it and TimelineBinder subscribes to bind timeline tracks to the new player.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class TransformEventChannelSO : DescriptionBaseSO
{
	public UnityAction<Transform> OnEventRaised;

	public void RaiseEvent(Transform value)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(value);
		}
	}
}

using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that broadcasts a boolean state (e.g. combat mode) to any subscribed listeners via OnEventRaised.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class BoolEventChannelSO : DescriptionBaseSO
{
	public event UnityAction<bool> OnEventRaised;

	/// <summary>Publishes the given boolean to all currently subscribed OnEventRaised listeners; does nothing when no one is subscribed.</summary>
	public void RaiseEvent(bool value)
	{
		OnEventRaised?.Invoke(value);
	}
}

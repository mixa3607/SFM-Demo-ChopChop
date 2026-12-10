using UnityEngine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class BoolEventChannelSO : DescriptionBaseSO
{
	public event UnityAction<bool> OnEventRaised;

	public void RaiseEvent(bool value)
	{
		OnEventRaised?.Invoke(value);
	}
}

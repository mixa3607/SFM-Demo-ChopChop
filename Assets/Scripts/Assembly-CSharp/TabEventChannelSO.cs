using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that broadcasts an InventoryTabSO selection to all subscribers of OnEventRaised.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class TabEventChannelSO : DescriptionBaseSO
{
	/// <summary>Listeners invoked with the selected inventory tab when RaiseEvent is called.</summary>
	public UnityAction<InventoryTabSO> OnEventRaised;

	public void RaiseEvent(InventoryTabSO tab)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(tab);
		}
	}
}

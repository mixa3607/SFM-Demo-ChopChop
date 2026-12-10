using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that broadcasts a single ItemSO through RaiseEvent to all subscribers, decoupling item producers from consumers such as InventoryManager, UIInventory and QuestManagerSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class ItemEventChannelSO : DescriptionBaseSO
{
	/// <summary>Subscriber list invoked by RaiseEvent with the item being used, equipped, cooked or gathered.</summary>
	public UnityAction<ItemSO> OnEventRaised;

	public void RaiseEvent(ItemSO item)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(item);
		}
	}
}

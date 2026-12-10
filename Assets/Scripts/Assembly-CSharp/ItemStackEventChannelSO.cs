using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that broadcasts an ItemStack (item plus amount) to subscribers such as InventoryManager and QuestManagerSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class ItemStackEventChannelSO : DescriptionBaseSO
{
	/// <summary>Subscribers receive the raised ItemStack; QuestManagerSO uses it to grant step rewards and InventoryManager to add them to the inventory.</summary>
	public UnityAction<ItemStack> OnEventRaised;

	/// <summary>Invokes all subscribers with the given item stack, doing nothing when no listener is registered.</summary>
	public void RaiseEvent(ItemStack itemStack)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(itemStack);
		}
	}
}

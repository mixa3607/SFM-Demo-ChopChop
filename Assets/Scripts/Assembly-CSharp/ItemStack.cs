using System;
using UnityEngine;

/// <summary>Serializable inventory entry pairing an item definition with a stack quantity, stored and compared by InventorySO and its consumers.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[Serializable]
public class ItemStack
{
	[SerializeField]
	private ItemSO _item;

	/// <summary>Stack quantity; InventorySO adds to or subtracts from it when items are gained, removed, or checked against ingredient requirements.</summary>
	public int Amount;

	public ItemSO Item => _item;

	public ItemStack()
	{
		_item = null;
		Amount = 0;
	}

	public ItemStack(ItemStack itemStack)
	{
		_item = itemStack._item;
		Amount = itemStack.Amount;
	}

	public ItemStack(ItemSO item, int amount)
	{
		_item = item;
		Amount = amount;
	}
}

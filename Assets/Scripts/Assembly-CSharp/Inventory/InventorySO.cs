using System.Collections.Generic;
using UnityEngine;

/// <summary>ScriptableObject inventory whose runtime stacks are reset from the authored defaults by Init and queried by managers and crafting code.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
[CreateAssetMenu]
public class InventorySO : ScriptableObject
{
	[SerializeField]
	private List<ItemStack> _items;

	/// <summary>Template stacks deep-copied into _items by Init so runtime add/remove never mutates the authored asset.</summary>
	[SerializeField]
	private List<ItemStack> _defaultItems;

	public List<ItemStack> Items => _items;

	public InventorySO()
	{
		_items = new List<ItemStack>();
		_defaultItems = new List<ItemStack>();
	}

	public void Init()
	{
		if (_items == null)
		{
			_items = new List<ItemStack>();
		}
		_items.Clear();
		foreach (ItemStack defaultItem in _defaultItems)
		{
			_items.Add(new ItemStack(defaultItem));
		}
	}

	public void Add(ItemSO itemToAdd, int count = 1)
	{
		if (count <= 0)
		{
			return;
		}
		for (int i = 0; i < _items.Count; i++)
		{
			if (_items[i].Item == itemToAdd)
			{
				if (_items[i].Item.ItemType.ActionType == ItemInventoryActionType.Use)
				{
					_items[i].Amount += count;
				}
				return;
			}
		}
		_items.Add(new ItemStack(itemToAdd, count));
	}

	public void Remove(ItemSO itemToRemove, int count = 1)
	{
		if (count <= 0)
		{
			return;
		}
		for (int i = 0; i < _items.Count; i++)
		{
			ItemStack itemStack = _items[i];
			if (itemStack.Item == itemToRemove)
			{
				if ((itemStack.Amount -= count) <= 0)
				{
					_items.Remove(itemStack);
				}
				return;
			}
		}
	}

	public bool Contains(ItemSO itemToFind)
	{
		for (int i = 0; i < _items.Count; i++)
		{
			if (_items[i].Item == itemToFind)
			{
				return true;
			}
		}
		return false;
	}

	public int Count(ItemSO itemToCount)
	{
		for (int i = 0; i < _items.Count; i++)
		{
			if (_items[i].Item == itemToCount)
			{
				return _items[i].Amount;
			}
		}
		return 0;
	}

	/// <summary>Returns one flag per requested ingredient stack indicating whether this inventory holds that item with at least the requested amount.</summary>
	public bool[] IngredientsAvailability(List<ItemStack> ingredients)
	{
		bool[] availability = new bool[ingredients.Count];
		for (int i = 0; i < ingredients.Count; i++)
		{
			availability[i] = _items.FindIndex((ItemStack ownedStack) => ownedStack.Item == ingredients[i].Item && ownedStack.Amount >= ingredients[i].Amount) != -1;
		}
		return availability;
	}

	/// <summary>True only when every requested ingredient stack is fully covered by this inventory.</summary>
	public bool hasIngredients(List<ItemStack> ingredients)
	{
		return ingredients.FindIndex((ItemStack j) => _items.FindIndex((ItemStack ownedStack) => ownedStack.Item == j.Item && ownedStack.Amount >= j.Amount) == -1) == -1;
	}
}

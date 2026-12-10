using System.Collections.Generic;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
[CreateAssetMenu]
public class InventorySO : ScriptableObject
{
	[SerializeField]
	private List<ItemStack> _items;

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

	public void Add(ItemSO item, int count = 1)
	{
		if (count <= 0)
		{
			return;
		}
		for (int i = 0; i < _items.Count; i++)
		{
			if (_items[i].Item == item)
			{
				if (_items[i].Item.ItemType.ActionType == ItemInventoryActionType.Use)
				{
					_items[i].Amount += count;
				}
				return;
			}
		}
		_items.Add(new ItemStack(item, count));
	}

	public void Remove(ItemSO item, int count = 1)
	{
		if (count <= 0)
		{
			return;
		}
		for (int i = 0; i < _items.Count; i++)
		{
			ItemStack itemStack = _items[i];
			if (itemStack.Item == item)
			{
				if ((itemStack.Amount -= count) <= 0)
				{
					_items.Remove(itemStack);
				}
				return;
			}
		}
	}

	public bool Contains(ItemSO item)
	{
		for (int i = 0; i < _items.Count; i++)
		{
			if (_items[i].Item == item)
			{
				return true;
			}
		}
		return false;
	}

	public int Count(ItemSO item)
	{
		for (int i = 0; i < _items.Count; i++)
		{
			if (_items[i].Item == item)
			{
				return _items[i].Amount;
			}
		}
		return 0;
	}

	public bool[] IngredientsAvailability(List<ItemStack> ingredients)
	{
		bool[] array = new bool[ingredients.Count];
		for (int i = 0; i < ingredients.Count; i++)
		{
			array[i] = _items.FindIndex((ItemStack o) => o.Item == ingredients[i].Item && o.Amount >= ingredients[i].Amount) != -1;
		}
		return array;
	}

	public bool hasIngredients(List<ItemStack> ingredients)
	{
		return ingredients.FindIndex((ItemStack j) => _items.FindIndex((ItemStack o) => o.Item == j.Item && o.Amount >= j.Amount) == -1) == -1;
	}
}

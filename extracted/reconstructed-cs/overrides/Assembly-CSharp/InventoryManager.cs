using System.Collections.Generic;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class InventoryManager : MonoBehaviour
{
	[SerializeField]
	private InventorySO _currentInventory;

	[SerializeField]
	private SaveSystem _saveSystem;

	[SerializeField]
	private ItemEventChannelSO _cookRecipeEvent;

	[SerializeField]
	private ItemEventChannelSO _useItemEvent;

	[SerializeField]
	private ItemEventChannelSO _equipItemEvent;

	[SerializeField]
	private ItemStackEventChannelSO _rewardItemEvent;

	[SerializeField]
	private ItemEventChannelSO _giveItemEvent;

	[SerializeField]
	private ItemEventChannelSO _addItemEvent;

	[SerializeField]
	private ItemEventChannelSO _removeItemEvent;

	private void OnEnable()
	{
		_cookRecipeEvent.OnEventRaised += CookRecipeEventRaised;
		_useItemEvent.OnEventRaised += UseItemEventRaised;
		_equipItemEvent.OnEventRaised += EquipItemEventRaised;
		_addItemEvent.OnEventRaised += AddItem;
		_removeItemEvent.OnEventRaised += RemoveItem;
		_rewardItemEvent.OnEventRaised += AddItemStack;
		_giveItemEvent.OnEventRaised += RemoveItem;
	}

	private void OnDisable()
	{
		_cookRecipeEvent.OnEventRaised -= CookRecipeEventRaised;
		_useItemEvent.OnEventRaised -= UseItemEventRaised;
		_equipItemEvent.OnEventRaised -= EquipItemEventRaised;
		_addItemEvent.OnEventRaised -= AddItem;
		_removeItemEvent.OnEventRaised -= RemoveItem;
	}

	private void AddItemWithUIUpdate(ItemSO item)
	{
		_currentInventory.Add(item);
		if (_currentInventory.Contains(item))
		{
			ItemStack itemStack = _currentInventory.Items.Find((ItemStack o) => o.Item == item);
		}
	}

	private void RemoveItemWithUIUpdate(ItemSO item)
	{
		ItemStack itemStack = new ItemStack();
		if (_currentInventory.Contains(item))
		{
			itemStack = _currentInventory.Items.Find((ItemStack o) => o.Item == item);
		}
		_currentInventory.Remove(item);
		bool flag = _currentInventory.Contains(item);
	}

	private void AddItem(ItemSO item)
	{
		_currentInventory.Add(item);
		_saveSystem.SaveDataToDisk();
	}

	private void AddItemStack(ItemStack itemStack)
	{
		_currentInventory.Add(itemStack.Item, itemStack.Amount);
		_saveSystem.SaveDataToDisk();
	}

	private void RemoveItem(ItemSO item)
	{
		_currentInventory.Remove(item);
		_saveSystem.SaveDataToDisk();
	}

	private void CookRecipeEventRaised(ItemSO recipe)
	{
		if (_currentInventory.Contains(recipe))
		{
			List<ItemStack> ingredientsList = recipe.IngredientsList;
			if (_currentInventory.hasIngredients(ingredientsList))
			{
				for (int i = 0; i < ingredientsList.Count; i++)
				{
					ItemStack ingredient = ingredientsList[i];
					if (ingredient.Item.ItemType.ActionType == ItemInventoryActionType.Use)
					{
						_currentInventory.Remove(ingredient.Item, ingredient.Amount);
					}
				}
				_currentInventory.Add(recipe.ResultingDish);
			}
		}
		_saveSystem.SaveDataToDisk();
	}

	private void UseItemEventRaised(ItemSO item)
	{
		_currentInventory.Remove(item);
		_saveSystem.SaveDataToDisk();
	}

	private void EquipItemEventRaised(ItemSO item)
	{
	}
}

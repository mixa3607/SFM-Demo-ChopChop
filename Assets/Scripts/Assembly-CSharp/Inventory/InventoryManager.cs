using System.Collections.Generic;
using UnityEngine;

/// <summary>Bridges item event channels to the active InventorySO and persists every mutation to disk via SaveSystem.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class InventoryManager : MonoBehaviour
{
	/// <summary>Live inventory asset mutated by all item event handlers.</summary>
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

	/// <summary>Raised when an NPC hands over inventory; handled by removing the item via RemoveItem.</summary>
	[SerializeField]
	private ItemEventChannelSO _giveItemEvent;

	[SerializeField]
	private ItemEventChannelSO _addItemEvent;

	[SerializeField]
	private ItemEventChannelSO _removeItemEvent;

	/// <summary>Subscribes each item event channel to its inventory handler.</summary>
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

	private void AddItemWithUIUpdate(ItemSO itemToAdd)
	{
		_currentInventory.Add(itemToAdd);
		if (_currentInventory.Contains(itemToAdd))
		{
			ItemStack itemStack = _currentInventory.Items.Find((ItemStack stack) => stack.Item == itemToAdd);
		}
	}

	/// <summary>Removes the item and caches whether it is still present, intended for a UI refresh that is not yet wired up.</summary>
	private void RemoveItemWithUIUpdate(ItemSO itemToRemove)
	{
		ItemStack itemStack = new ItemStack();
		if (_currentInventory.Contains(itemToRemove))
		{
			itemStack = _currentInventory.Items.Find((ItemStack stack) => stack.Item == itemToRemove);
		}
		_currentInventory.Remove(itemToRemove);
		bool stillContained = _currentInventory.Contains(itemToRemove);
	}

	private void AddItem(ItemSO itemToAdd)
	{
		_currentInventory.Add(itemToAdd);
		_saveSystem.SaveDataToDisk();
	}

	private void AddItemStack(ItemStack itemStack)
	{
		_currentInventory.Add(itemStack.Item, itemStack.Amount);
		_saveSystem.SaveDataToDisk();
	}

	private void RemoveItem(ItemSO itemToRemove)
	{
		_currentInventory.Remove(itemToRemove);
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

	private void UseItemEventRaised(ItemSO usedItem)
	{
		_currentInventory.Remove(usedItem);
		_saveSystem.SaveDataToDisk();
	}

	/// <summary>Placeholder handler; equipment effects are not implemented yet.</summary>
	private void EquipItemEventRaised(ItemSO equippedItem)
	{
	}
}

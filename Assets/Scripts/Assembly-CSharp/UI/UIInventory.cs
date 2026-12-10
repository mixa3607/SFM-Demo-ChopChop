using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Owns the inventory screen: switches item tabs, filters slots by tab, inspects items, and dispatches cook/use/equip actions through event channels.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class UIInventory : MonoBehaviour
{
	public UnityAction Closed;

	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private InventorySO _currentInventory;

	[SerializeField]
	private UIInventoryItem _itemPrefab;

	[SerializeField]
	private GameObject _contentParent;

	/// <summary>Warning shown when a cook action is attempted while the player is not near the pot.</summary>
	[SerializeField]
	private GameObject _errorPotMessage;

	[SerializeField]
	private UIInventoryInspector _inspectorPanel;

	[SerializeField]
	private List<InventoryTabSO> _tabTypesList;

	[SerializeField]
	private List<UIInventoryItem> _availableItemSlots;

	[SerializeField]
	private UIInventoryTabs _tabsPanel;

	[SerializeField]
	private UIActionButton _actionButton;

	[SerializeField]
	private VoidEventChannelSO _onInteractionEndedEvent;

	[SerializeField]
	private ItemEventChannelSO _useItemEvent;

	[SerializeField]
	private IntEventChannelSO _restoreHealth;

	[SerializeField]
	private ItemEventChannelSO _equipItemEvent;

	[SerializeField]
	private ItemEventChannelSO _cookRecipeEvent;

	private InventoryTabSO _selectedTab;

	/// <summary>Whether the player is currently interacting with a cooking pot; gates Cook-type actions.</summary>
	private bool _isNearPot;

	/// <summary>Index of the currently selected slot, or -1 when no slot is selected.</summary>
	private int selectedItemId;

	private void OnEnable()
	{
		_actionButton.Clicked += OnActionButtonClicked;
		_tabsPanel.TabChanged += OnChangeTab;
		_onInteractionEndedEvent.OnEventRaised += InteractionEnded;
		foreach (UIInventoryItem availableItemSlot in _availableItemSlots)
		{
			availableItemSlot.ItemSelected += InspectItem;
		}
		_inputReader.TabSwitched += OnSwitchTab;
	}

	private void OnDisable()
	{
		_actionButton.Clicked -= OnActionButtonClicked;
		_tabsPanel.TabChanged -= OnChangeTab;
		_onInteractionEndedEvent.OnEventRaised -= InteractionEnded;
		foreach (UIInventoryItem availableItemSlot in _availableItemSlots)
		{
			availableItemSlot.ItemSelected -= InspectItem;
		}
		_inputReader.TabSwitched -= OnSwitchTab;
	}

	/// <summary>Steps the selected tab forward or backward according to the sign of the scroll/tab input and refreshes the inventory view.</summary>
	private void OnSwitchTab(float orientation)
	{
		if (orientation == 0f)
		{
			return;
		}
		int currentIndex = _tabTypesList.FindIndex(tab => tab == _selectedTab);
		int newIndex = currentIndex;
		if (currentIndex != -1)
		{
			int candidateIndex = currentIndex + ((orientation < 0f) ? (-1) : 1);
			newIndex = Mathf.Clamp(candidateIndex, 0, _tabTypesList.Count - 1);
		}
		FillInventory(_tabTypesList[newIndex].TabType, _isNearPot);
	}

	/// <summary>Selects the tab matching the requested type, shows only items of that tab, and rebuilds the slot row.</summary>
	public void FillInventory(InventoryTabType _selectedTabType = InventoryTabType.CookingItem, bool isNearPot = false)
	{
		_isNearPot = isNearPot;
		int tabIndex = _tabTypesList.FindIndex(tab => tab.TabType == _selectedTabType);
		if (tabIndex == -1)
		{
			if (_tabTypesList != null && _tabTypesList.Count > 0)
			{
				_selectedTab = _tabTypesList[0];
			}
		}
		else
		{
			_selectedTab = _tabTypesList.Find(tab => tab.TabType == _selectedTabType);
		}
		if (_selectedTab != null)
		{
			_tabsPanel.SetTabs(_tabTypesList, _selectedTab);
			List<ItemStack> listItemsToShow = _currentInventory.Items.FindAll(stack => stack.Item.ItemType.TabType == _selectedTab);
			FillInvetoryItems(listItemsToShow);
		}
		else
		{
			Debug.LogError("There's no selected tab");
		}
	}

	private void InteractionEnded()
	{
		_isNearPot = false;
	}

	private void SetTabs(List<InventoryTabSO> typesList, InventoryTabSO selectedType)
	{
		_tabsPanel.SetTabs(typesList, selectedType);
	}

	private void FillInvetoryItems(List<ItemStack> listItemsToShow)
	{
		if (_availableItemSlots == null)
		{
			_availableItemSlots = new List<UIInventoryItem>();
		}
		int slotCount = Mathf.Max(listItemsToShow.Count, _availableItemSlots.Count);
		for (int i = 0; i < slotCount; i++)
		{
			if (i < listItemsToShow.Count)
			{
				_availableItemSlots[i].SetItem(listItemsToShow[i], selectedItemId == i);
			}
			else if (i < _availableItemSlots.Count)
			{
				_availableItemSlots[i].SetInactiveItem();
			}
		}
		_actionButton.gameObject.SetActive(false);
		_inspectorPanel.gameObject.SetActive(false);
		if (selectedItemId >= 0)
		{
			UnselectItem(selectedItemId);
			selectedItemId = -1;
		}
		if (_availableItemSlots.Count > 0)
		{
			_availableItemSlots[0].SelectFirstElement();
		}
	}

	private void UpdateItemInInventory(ItemStack itemToUpdate, bool removeItem)
	{
		if (_availableItemSlots == null)
		{
			_availableItemSlots = new List<UIInventoryItem>();
		}
		if (!removeItem)
		{
			int index = _availableItemSlots.FindIndex(slot => slot.currentItem == itemToUpdate);
			if (index == -1)
			{
				if (_currentInventory.Items.Count > _availableItemSlots.Count)
				{
					UIInventoryItem instantiatedSlot = Object.Instantiate(_itemPrefab, _contentParent.transform);
					_availableItemSlots.Add(instantiatedSlot);
				}
				index = _currentInventory.Items.Count;
			}
			else
			{
				index = _availableItemSlots.FindIndex(0, _availableItemSlots.Count, slot => slot.currentItem == itemToUpdate);
			}
			_availableItemSlots[index].SetItem(itemToUpdate, selectedItemId == index);
			return;
		}
		if (_availableItemSlots.FindIndex(slot => slot.currentItem == itemToUpdate) == -1)
		{
			return;
		}
		int removeIndex = _availableItemSlots.FindIndex(0, _availableItemSlots.Count, slot => slot.currentItem == itemToUpdate);
		_availableItemSlots[removeIndex].SetInactiveItem();
	}

	/// <summary>Highlights the slot holding the given item, fills the inspector, and configures the action button for the item's action type.</summary>
	public void InspectItem(ItemSO itemToInspect)
	{
		if (_availableItemSlots.FindIndex(slot => slot.currentItem.Item == itemToInspect) == -1)
		{
			return;
		}
		int itemIndex = _availableItemSlots.FindIndex(0, _availableItemSlots.Count, slot => slot.currentItem.Item == itemToInspect);
		if (selectedItemId >= 0 && selectedItemId != itemIndex)
		{
			UnselectItem(selectedItemId);
		}
		selectedItemId = itemIndex;
		ShowItemInformation(itemToInspect);
		_actionButton.gameObject.SetActive(true);
		_errorPotMessage.SetActive(false);
		ItemTypeSO itemType = itemToInspect.ItemType;
		bool isInteractable;
		if (itemType.ActionType == ItemInventoryActionType.Cook)
		{
			isInteractable = _currentInventory.hasIngredients(itemToInspect.IngredientsList) && _isNearPot;
			_errorPotMessage.SetActive(!_isNearPot);
		}
		else if (itemType.ActionType == ItemInventoryActionType.DoNothing)
		{
			_actionButton.gameObject.SetActive(false);
			isInteractable = false;
		}
		else
		{
			isInteractable = true;
		}
		_actionButton.FillInventoryButton(itemToInspect.ItemType, isInteractable);
	}

	private void ShowItemInformation(ItemSO inspectedItem)
	{
		bool[] availabilityArray = _currentInventory.IngredientsAvailability(inspectedItem.IngredientsList);
		_inspectorPanel.FillInspector(inspectedItem, availabilityArray);
		_inspectorPanel.gameObject.SetActive(true);
	}

	private void HideItemInformation()
	{
		_actionButton.gameObject.SetActive(false);
		_inspectorPanel.gameObject.SetActive(false);
	}

	private void UnselectItem(int itemIndex)
	{
		if (_availableItemSlots.Count > itemIndex)
		{
			_availableItemSlots[itemIndex].UnselectItem();
		}
	}

	private void UpdateInventory()
	{
		FillInventory(_selectedTab.TabType, _isNearPot);
	}

	/// <summary>Runs the selected item's action (cook, use, or equip) via its event channel and then refreshes the inventory.</summary>
	private void OnActionButtonClicked()
	{
		if (_availableItemSlots.Count <= selectedItemId || selectedItemId <= -1)
		{
			return;
		}
		ScriptableObject.CreateInstance<ItemSO>();
		UIInventoryItem uIInventoryItem = _availableItemSlots[selectedItemId];
		ItemStack currentItem = uIInventoryItem.currentItem;
		ItemSO selectedItem = currentItem.Item;
		ItemTypeSO itemType = selectedItem.ItemType;
		switch (itemType.ActionType)
		{
		case ItemInventoryActionType.Cook:
			_cookRecipeEvent.OnEventRaised?.Invoke(selectedItem);
			InspectItem(selectedItem);
			break;
		case ItemInventoryActionType.Use:
			if (selectedItem.HealthResorationValue > 0)
			{
				_restoreHealth.OnEventRaised?.Invoke(selectedItem.HealthResorationValue);
			}
			_useItemEvent.OnEventRaised?.Invoke(selectedItem);
			break;
		case ItemInventoryActionType.Equip:
			Debug.Log("Equip ITEM " + selectedItem.name);
			_equipItemEvent.OnEventRaised?.Invoke(selectedItem);
			return;
		default:
			return;
		}
		FillInventory(_selectedTab.TabType, _isNearPot);
	}

	private void UseItem(ItemSO itemToUse)
	{
		if (itemToUse.HealthResorationValue > 0)
		{
			_restoreHealth.OnEventRaised?.Invoke(itemToUse.HealthResorationValue);
		}
		_useItemEvent.OnEventRaised?.Invoke(itemToUse);
		FillInventory(_selectedTab.TabType, _isNearPot);
	}

	private void EquipItem(ItemSO itemToUse)
	{
		Debug.Log("Equip ITEM " + itemToUse.name);
		_equipItemEvent.OnEventRaised?.Invoke(itemToUse);
	}

	private void CookRecipe(ItemSO recipeToCook)
	{
		_cookRecipeEvent.OnEventRaised?.Invoke(recipeToCook);
		InspectItem(recipeToCook);
		FillInventory(_selectedTab.TabType, _isNearPot);
	}

	private void OnChangeTab(InventoryTabSO tabType)
	{
		FillInventory(tabType.TabType, _isNearPot);
	}

	public void CloseInventory()
	{
		Closed();
	}

	public UIInventory()
	{
		_tabTypesList = new List<InventoryTabSO>();
		selectedItemId = -1;
	}
}

/// <summary>Selects which inventory category a tab and its item listings belong to; consumed by UIInventory to filter items via ItemTypeSO.TabType.</summary>
public enum InventoryTabType
{
	/// <summary>Tab listing equippable/customization items.</summary>
	Customization,
	/// <summary>Tab listing usable ingredients; default tab when the inventory is opened normally.</summary>
	CookingItem,
	/// <summary>Tab listing cookable recipes; auto-selected when the inventory opens for cooking near a pot.</summary>
	Recipe
}

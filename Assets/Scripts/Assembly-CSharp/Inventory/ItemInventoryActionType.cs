/// <summary>The action an item offers in the inventory; authored on ItemTypeSO.ActionType and dispatched by UIInventory when the action button is clicked.</summary>
public enum ItemInventoryActionType
{
	/// <summary>Raises the cook-recipe event, but only enabled when the pot is nearby and all recipe ingredients are available.</summary>
	Cook,
	Use,
	Equip,
	/// <summary>Hides the action button, making the item non-interactable.</summary>
	DoNothing
}

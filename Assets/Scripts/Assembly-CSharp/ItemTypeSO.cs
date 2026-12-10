using UnityEngine;
using UnityEngine.Localization;

/// <summary>ScriptableObject describing an item category: its localized action label, color, inventory tab, and the inventory action (cook/use/equip) items of this type trigger.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class ItemTypeSO : ScriptableObject
{
	/// <summary>Localized verb shown on the inventory action button when an item of this type is selected.</summary>
	[SerializeField]
	private LocalizedString _actionName;

	[SerializeField]
	private Color _typeColor;

	[SerializeField]
	private itemInventoryType _type;

	/// <summary>Selects which inventory action event UIInventory dispatches for items of this type.</summary>
	[SerializeField]
	private ItemInventoryActionType _actionType;

	/// <summary>Inventory tab this item type is grouped under; UIInventory filters visible items by matching tab.</summary>
	[SerializeField]
	private InventoryTabSO _tabType;

	public LocalizedString ActionName => _actionName;

	public Color TypeColor => _typeColor;

	public ItemInventoryActionType ActionType => _actionType;

	public itemInventoryType Type => _type;

	public InventoryTabSO TabType => _tabType;
}

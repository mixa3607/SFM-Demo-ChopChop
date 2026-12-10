using UnityEngine;
using UnityEngine.Localization;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class ItemTypeSO : ScriptableObject
{
	[SerializeField]
	private LocalizedString _actionName;

	[SerializeField]
	private Color _typeColor;

	[SerializeField]
	private itemInventoryType _type;

	[SerializeField]
	private ItemInventoryActionType _actionType;

	[SerializeField]
	private InventoryTabSO _tabType;

	public LocalizedString ActionName => _actionName;

	public Color TypeColor => _typeColor;

	public ItemInventoryActionType ActionType => _actionType;

	public itemInventoryType Type => _type;

	public InventoryTabSO TabType => _tabType;
}

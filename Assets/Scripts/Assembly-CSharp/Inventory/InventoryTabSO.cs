using UnityEngine;

/// <summary>ScriptableObject describing one inventory tab (icon and category), consumed by UIInventoryTabs and UIInventoryTab.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class InventoryTabSO : ScriptableObject
{
	/// <summary>Sprite displayed on the corresponding UIInventoryTab button.</summary>
	[SerializeField]
	private Sprite _tabIcon;

	/// <summary>Item category filtered in the inventory when this tab is selected.</summary>
	[SerializeField]
	private InventoryTabType _tabType;

	public Sprite TabIcon => _tabIcon;

	public InventoryTabType TabType => _tabType;
}

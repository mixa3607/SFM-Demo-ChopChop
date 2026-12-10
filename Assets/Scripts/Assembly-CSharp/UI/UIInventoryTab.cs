using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Single clickable tab view inside UIInventoryTabs that renders an InventoryTabSO icon and forwards clicks to its TabClicked listener.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class UIInventoryTab : MonoBehaviour
{
	/// <summary>Raised with the current tab when the tab button is pressed; UIInventoryTabs subscribes it to relay TabChanged.</summary>
	public UnityAction<InventoryTabSO> TabClicked;

	[SerializeField]
	private Image _tabImage;

	[SerializeField]
	private Button _actionButton;

	[SerializeField]
	private Color _selectedIconColor;

	[SerializeField]
	private Color _deselectedIconColor;

	/// <summary>Tab data last assigned via SetTab; UIInventoryTabs compares it against the selected type to refresh selection state.</summary>
	[ReadOnly]
	public InventoryTabSO _currentTabType;

	public void SetTab(InventoryTabSO tabType, bool isSelected)
	{
		_currentTabType = tabType;
		_tabImage.sprite = tabType.TabIcon;
		UpdateState(isSelected);
	}

	public void UpdateState(bool isSelected)
	{
		_actionButton.interactable = !isSelected;
		_tabImage.color = isSelected ? _selectedIconColor : _deselectedIconColor;
	}

	public void ClickButton()
	{
		TabClicked(_currentTabType);
	}
}

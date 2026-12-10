using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class UIInventoryTab : MonoBehaviour
{
	public UnityAction<InventoryTabSO> TabClicked;

	[SerializeField]
	private Image _tabImage;

	[SerializeField]
	private Button _actionButton;

	[SerializeField]
	private Color _selectedIconColor;

	[SerializeField]
	private Color _deselectedIconColor;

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

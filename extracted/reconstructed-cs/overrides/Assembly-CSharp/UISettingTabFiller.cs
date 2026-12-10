using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class UISettingTabFiller : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _localizedTabTitle;

	[SerializeField]
	private Image _bgSelectedTab;

	[SerializeField]
	private Color _colorSelectedTab;

	[SerializeField]
	private Color _colorUnselectedTab;

	private SettingsType _currentTabType;

	public UnityAction<SettingsType> Clicked;

	public void SetTab(SettingsType settingTab, bool isSelected)
	{
		_localizedTabTitle.StringReference.TableEntryReference = settingTab.ToString();
		_currentTabType = settingTab;
		if (isSelected)
		{
			SelectTab();
		}
		else
		{
			UnselectTab();
		}
	}

	public void SetTab(SettingsType tabType)
	{
		if (_currentTabType == tabType)
		{
			SelectTab();
		}
		else
		{
			UnselectTab();
		}
	}

	private void SelectTab()
	{
		_bgSelectedTab.enabled = true;
		TextMeshProUGUI component = _localizedTabTitle.GetComponent<TextMeshProUGUI>();
		component.color = _colorSelectedTab;
	}

	private void UnselectTab()
	{
		_bgSelectedTab.enabled = false;
		TextMeshProUGUI component = _localizedTabTitle.GetComponent<TextMeshProUGUI>();
		component.color = _colorUnselectedTab;
	}

	public void Click()
	{
		Clicked(_currentTabType);
	}
}

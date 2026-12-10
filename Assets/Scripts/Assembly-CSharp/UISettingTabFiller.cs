using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;

/// <summary>Single settings-tab widget that localizes its title from its SettingsType and toggles selected/unselected visuals, dispatching Clicked on press.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class UISettingTabFiller : MonoBehaviour
{
	/// <summary>Localized tab-title label whose table entry key is the SettingsType name (Language/Graphics/Audio).</summary>
	[SerializeField]
	private LocalizeStringEvent _localizedTabTitle;

	/// <summary>Background image enabled only while this tab is the selected one.</summary>
	[SerializeField]
	private Image _bgSelectedTab;

	[SerializeField]
	private Color _colorSelectedTab;

	[SerializeField]
	private Color _colorUnselectedTab;

	/// <summary>SettingsType this tab represents, compared in SetTab and dispatched through Clicked.</summary>
	private SettingsType _currentTabType;

	/// <summary>Raised with _currentTabType on Click; UISettingTabsFiller subscribes its ChangeTab handler to it.</summary>
	public UnityAction<SettingsType> Clicked;

	/// <summary>Binds the tab's settings type, localizes its title, then applies selected or unselected visuals based on isSelected.</summary>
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

	/// <summary>Selects this tab when tabType matches its own settings type, otherwise unselects it.</summary>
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

	/// <summary>Dispatches the Clicked event with this tab's settings type.</summary>
	public void Click()
	{
		Clicked(_currentTabType);
	}
}

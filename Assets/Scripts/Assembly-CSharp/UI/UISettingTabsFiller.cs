using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Binds the serialized settings tab widgets to a SettingsType list, forwarding tab clicks to UISettingsController via ChooseTab.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UISettingTabsFiller : MonoBehaviour
{
	/// <summary>Raised when a tab is clicked; consumed by UISettingsController.OpenSetting to switch the active settings panel.</summary>
	public UnityAction<SettingsType> ChooseTab;

	[SerializeField]
	private UISettingTabFiller[] _settingTabsList;

	/// <summary>Populates each serialized tab with its SettingsType label, marks the first tab selected, and subscribes click handling.</summary>
	public void FillTabs(List<SettingsType> settingTabs)
	{
		for (int i = 0; i < settingTabs.Count; i++)
		{
			_settingTabsList[i].SetTab(settingTabs[i], i == 0);
			_settingTabsList[i].Clicked += ChangeTab;
		}
	}

	private void OnDisable()
	{
		for (int i = 0; i < _settingTabsList.Length; i++)
		{
			_settingTabsList[i].Clicked -= ChangeTab;
		}
	}

	/// <summary>Highlights only the tab matching the given type by letting every tab compare against its own stored type.</summary>
	public void SelectTab(SettingsType tabType)
	{
		for (int i = 0; i < _settingTabsList.Length; i++)
		{
			_settingTabsList[i].SetTab(tabType);
		}
	}

	/// <summary>Per-tab click relay that forwards the selected SettingsType to the ChooseTab listeners.</summary>
	public void ChangeTab(SettingsType tabType)
	{
		ChooseTab(tabType);
	}
}

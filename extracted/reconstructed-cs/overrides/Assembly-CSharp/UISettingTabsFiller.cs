using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UISettingTabsFiller : MonoBehaviour
{
	public UnityAction<SettingsType> ChooseTab;

	[SerializeField]
	private UISettingTabFiller[] _settingTabsList;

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

	public void SelectTab(SettingsType tabType)
	{
		for (int i = 0; i < _settingTabsList.Length; i++)
		{
			_settingTabsList[i].SetTab(tabType);
		}
	}

	public void ChangeTab(SettingsType tabType)
	{
		ChooseTab(tabType);
	}
}

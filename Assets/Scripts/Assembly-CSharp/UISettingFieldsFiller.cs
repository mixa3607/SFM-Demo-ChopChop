using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

/// <summary>Maps each SettingField to a UISettingItemFiller row, hiding unused rows and pre-selecting the current locale, volume, or fullscreen value.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class UISettingFieldsFiller : MonoBehaviour
{
	[SerializeField]
	private UISettingItemFiller[] _settingfieldsList;

	public void FillFields(List<SettingField> settingItems)
	{
		for (int i = 0; i < _settingfieldsList.Length; i++)
		{
			if (i < settingItems.Count)
			{
				SetField(settingItems[i], _settingfieldsList[i]);
				_settingfieldsList[i].gameObject.SetActive(true);
			}
			else
			{
				_settingfieldsList[i].gameObject.SetActive(false);
			}
		}
	}

	public void SetField(SettingField field, UISettingItemFiller uiField)
	{
		int paginationCount = 0;
		int selectedPaginationIndex = 0;
		string selectedOption = null;

		switch (field.settingFieldType)
		{
			case SettingFieldType.Language:
				paginationCount = LocalizationSettings.AvailableLocales.Locales.Count;
				selectedPaginationIndex = LocalizationSettings.AvailableLocales.Locales.FindIndex((Locale locale) => LocalizationSettings.Instance.GetSelectedLocale() == locale);
				selectedOption = LocalizationSettings.SelectedLocale.LocaleName;
				break;
			case SettingFieldType.Volume_SFx:
			case SettingFieldType.Volume_Music:
				selectedOption = "5";
				paginationCount = 10;
				selectedPaginationIndex = 5;
				break;
			case SettingFieldType.FullScreen:
				paginationCount = 2;
				selectedPaginationIndex = IsFullscreen();
				selectedOption = Screen.fullScreen ? "On" : "Off";
				break;
		}

		uiField.FillSettingField(paginationCount, selectedPaginationIndex, selectedOption);
	}

	/// <summary>Returns the fullscreen pagination index reversed: 0 when fullscreen is on, 1 when off.</summary>
	private int IsFullscreen()
	{
		return Screen.fullScreen ? 0 : 1;
	}
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;

/// <summary>Settings panel controller that swaps between audio, graphics and language sub-panels and persists changes to SettingsSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class UISettingsController : MonoBehaviour
{
	[SerializeField]
	private UISettingsLanguageComponent _languageComponent;

	[SerializeField]
	private UISettingsGraphicsComponent _graphicsComponent;

	[SerializeField]
	private UISettingsAudioComponent _audioComponent;

	[SerializeField]
	private UISettingTabsFiller _settingTabFiller;

	[SerializeField]
	private SettingsSO _currentSettings;

	[SerializeField]
	private List<SettingsType> _settingTabsList;

	private SettingsType _selectedTab;

	[SerializeField]
	private InputReader _inputReader;

	/// <summary>Raised after any settings category is saved so listeners can persist the current SettingsSO.</summary>
	[SerializeField]
	private VoidEventChannelSO SaveSettingsEvent;

	public UnityAction Closed;

	private void OnEnable()
	{
		_languageComponent._save += SaveLaguageSettings;
		_audioComponent._save += SaveAudioSettings;
		_graphicsComponent._save += SaveGraphicsSettings;
		_inputReader.MenuCloseEvent += CloseScreen;
		_inputReader.TabSwitched += SwitchTab;
		_settingTabFiller.FillTabs(_settingTabsList);
		_settingTabFiller.ChooseTab += OpenSetting;
		_selectedTab = SettingsType.Audio;
		_audioComponent.Setup(_currentSettings.MusicVolume, _currentSettings.SfxVolume, _currentSettings.MasterVolume);
		_languageComponent.gameObject.SetActive(value: false);
		_graphicsComponent.gameObject.SetActive(value: false);
		_audioComponent.gameObject.SetActive(value: true);
		_settingTabFiller.SelectTab(SettingsType.Audio);
	}

	private void OnDisable()
	{
		_inputReader.MenuCloseEvent -= CloseScreen;
		_inputReader.TabSwitched -= SwitchTab;
		_languageComponent._save -= SaveLaguageSettings;
		_audioComponent._save -= SaveAudioSettings;
		_graphicsComponent._save -= SaveGraphicsSettings;
	}

	public void CloseScreen()
	{
		Closed();
	}

	private void OpenSetting(SettingsType settingType)
	{
		_selectedTab = settingType;
		switch (settingType)
		{
		case SettingsType.Language:
			_currentSettings.SaveLanguageSettings(_currentSettings.CurrentLocale);
			break;
		case SettingsType.Graphics:
			_graphicsComponent.Setup();
			break;
		case SettingsType.Audio:
			_audioComponent.Setup(_currentSettings.MusicVolume, _currentSettings.SfxVolume, _currentSettings.MasterVolume);
			break;
		}
		_languageComponent.gameObject.SetActive(settingType == SettingsType.Language);
		_graphicsComponent.gameObject.SetActive(settingType == SettingsType.Graphics);
		_audioComponent.gameObject.SetActive(settingType == SettingsType.Audio);
		_settingTabFiller.SelectTab(settingType);
	}

	/// <summary>Steps the selected tab by one using the sign of the input orientation, clamping to the tab list bounds.</summary>
	private void SwitchTab(float orientation)
	{
		if (orientation == 0f)
		{
			return;
		}
		int selectedIndex = _settingTabsList.FindIndex(0, _settingTabsList.Count, (SettingsType tab) => tab == _selectedTab);
		if (selectedIndex != -1)
		{
			int nextIndex = ((!(orientation < 0f)) ? (selectedIndex + 1) : (selectedIndex - 1));
			selectedIndex = Mathf.Clamp(nextIndex, 0, _settingTabsList.Count - 1);
		}
		OpenSetting(_settingTabsList[selectedIndex]);
	}

	/// <summary>Stores the chosen locale in SettingsSO and raises SaveSettingsEvent.</summary>
	public void SaveLaguageSettings(Locale locale)
	{
		_currentSettings.SaveLanguageSettings(locale);
		SaveSettingsEvent.RaiseEvent();
	}

	public void SaveGraphicsSettings(int newResolutionsIndex, int newAntiAliasingIndex, float newShadowDistance, bool fullscreenState)
	{
		_currentSettings.SaveGraphicsSettings(newResolutionsIndex, newAntiAliasingIndex, newShadowDistance, fullscreenState);
		SaveSettingsEvent.RaiseEvent();
	}

	private void SaveAudioSettings(float musicVolume, float sfxVolume, float masterVolume)
	{
		_currentSettings.SaveAudioSettings(musicVolume, sfxVolume, masterVolume);
		SaveSettingsEvent.RaiseEvent();
	}

	public UISettingsController()
	{
		_settingTabsList = new List<SettingsType>();
		_selectedTab = SettingsType.Audio;
	}
}

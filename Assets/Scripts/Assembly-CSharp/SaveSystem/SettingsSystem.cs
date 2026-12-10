using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Rendering.Universal;

/// <summary>Boots persisted settings from disk, applies them to audio event channels, resolution, URP asset and locale, and re-saves when the SaveSettings event fires.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class SettingsSystem : MonoBehaviour
{
	/// <summary>Void channel raised by the settings UI to trigger writing the current settings to disk.</summary>
	[SerializeField]
	private VoidEventChannelSO SaveSettingsEvent;

	[SerializeField]
	private SettingsSO _currentSettings;

	/// <summary>URP pipeline asset whose global shadow distance and MSAA sample count are overridden from saved settings.</summary>
	[SerializeField]
	private UniversalRenderPipelineAsset _urpAsset;

	[SerializeField]
	private SaveSystem _saveSystem;

	[SerializeField]
	private FloatEventChannelSO _changeMasterVolumeEventChannel;

	[SerializeField]
	private FloatEventChannelSO _changeSFXVolumeEventChannel;

	[SerializeField]
	private FloatEventChannelSO _changeMusicVolumeEventChannel;

	/// <summary>Loads the save file, hydrates the settings asset from it, then pushes the values to the runtime systems.</summary>
	private void Awake()
	{
		_saveSystem.LoadSaveDataFromDisk();
		_currentSettings.LoadSavedSettings(_saveSystem.saveData);
		SetCurrentSettings();
	}

	private void OnEnable()
	{
		SaveSettingsEvent.OnEventRaised += SaveSettings;
	}

	private void OnDisable()
	{
		SaveSettingsEvent.OnEventRaised -= SaveSettings;
	}

	/// <summary>Broadcasts volumes on the audio channels and applies resolution (falling back to the current one when the saved index is out of range), URP quality and locale.</summary>
	private void SetCurrentSettings()
	{
		_changeMusicVolumeEventChannel.RaiseEvent(_currentSettings.MusicVolume);
		_changeSFXVolumeEventChannel.RaiseEvent(_currentSettings.SfxVolume);
		_changeMasterVolumeEventChannel.RaiseEvent(_currentSettings.MasterVolume);

		Resolution currentResolution = Screen.currentResolution;
		Resolution[] resolutions = Screen.resolutions;
		int width;
		int height;
		if (_currentSettings.ResolutionsIndex < resolutions.Length)
		{
			Resolution resolution = Screen.resolutions[_currentSettings.ResolutionsIndex];
			width = resolution.width;
			height = resolution.height;
		}
		else
		{
			width = currentResolution.width;
			height = currentResolution.height;
		}
		Screen.SetResolution(width, height, _currentSettings.IsFullscreen);

		_urpAsset.shadowDistance = _currentSettings.ShadowDistance;
		_urpAsset.msaaSampleCount = _currentSettings.AntiAliasingIndex;

		LocalizationSettings.Instance.SetSelectedLocale(_currentSettings.CurrentLocale);
	}

	/// <summary>Persists the current save data to disk when the SaveSettings event is raised.</summary>
	private void SaveSettings()
	{
		_saveSystem.SaveDataToDisk();
	}
}

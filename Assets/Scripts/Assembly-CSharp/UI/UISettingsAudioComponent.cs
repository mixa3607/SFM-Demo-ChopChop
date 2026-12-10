using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Audio tab of the settings menu: edits music, SFX and master volumes through setting item fillers, pushes them to FloatEventChannelSO channels, and reports saved volumes via the _save event.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class UISettingsAudioComponent : MonoBehaviour
{
	[SerializeField]
	private UISettingItemFiller _masterVolumeField;

	[SerializeField]
	private UISettingItemFiller _musicVolumeField;

	[SerializeField]
	private UISettingItemFiller _sfxVolumeField;

	[SerializeField]
	private UIGenericButton _saveButton;

	[SerializeField]
	private UIGenericButton _resetButton;

	[SerializeField]
	private FloatEventChannelSO _masterVolumeEventChannel;

	[SerializeField]
	private FloatEventChannelSO _sFXVolumeEventChannel;

	[SerializeField]
	private FloatEventChannelSO _musicVolumeEventChannel;

	private float _musicVolume { get; set; }

	private float _sfxVolume { get; set; }

	private float _masterVolume { get; set; }

	private float _savedMusicVolume { get; set; }

	private float _savedSfxVolume { get; set; }

	private float _savedMasterVolume { get; set; }

	/// <summary>Number of volume steps used for pagination; each increase/decrease shifts volume by 1/_maxVolume and the filler shows _maxVolume + 1 options.</summary>
	private int _maxVolume = 10;

	public event UnityAction<float, float, float> _save = delegate
	{
	};

	private void OnEnable()
	{
		_musicVolumeField.OnNextOption += IncreaseMusicVolume;
		_musicVolumeField.OnPreviousOption += DecreaseMusicVolume;
		_saveButton.Clicked += SaveVolumes;
		_resetButton.Clicked += ResetVolumes;
		_sfxVolumeField.OnNextOption += IncreaseSFXVolume;
		_sfxVolumeField.OnPreviousOption += DecreaseSFXVolume;
		_masterVolumeField.OnNextOption += IncreaseMasterVolume;
		_masterVolumeField.OnPreviousOption += DecreaseMasterVolume;
	}

	private void OnDisable()
	{
		float savedSfxVolume = _savedSfxVolume;
		float savedMusicVolume = _savedMusicVolume;
		float savedMasterVolume = _savedMasterVolume;
		_musicVolume = savedSfxVolume;
		_sfxVolume = savedMusicVolume;
		_savedMusicVolume = savedSfxVolume;
		_savedSfxVolume = savedMusicVolume;
		_masterVolume = savedMasterVolume;
		SetMusicVolumeField();
		SetSfxVolumeField();
		SetMasterVolumeField();
		_musicVolumeField.OnNextOption -= IncreaseMusicVolume;
		_musicVolumeField.OnPreviousOption -= DecreaseMusicVolume;
		_saveButton.Clicked -= SaveVolumes;
		_resetButton.Clicked -= ResetVolumes;
		_sfxVolumeField.OnNextOption -= IncreaseSFXVolume;
		_sfxVolumeField.OnPreviousOption -= DecreaseSFXVolume;
		_masterVolumeField.OnNextOption -= IncreaseMasterVolume;
		_masterVolumeField.OnPreviousOption -= DecreaseMasterVolume;
	}

	/// <summary>Seeds the current and saved volume caches from persisted settings and refreshes all three setting fields.</summary>
	public void Setup(float musicVolume, float sfxVolume, float masterVolume)
	{
		_masterVolume = masterVolume;
		_musicVolume = sfxVolume;
		_sfxVolume = musicVolume;
		_savedMasterVolume = masterVolume;
		_savedMusicVolume = sfxVolume;
		_savedSfxVolume = musicVolume;
		SetMusicVolumeField();
		SetSfxVolumeField();
		SetMasterVolumeField();
	}

	private void SetMusicVolumeField()
	{
		int selectedPaginationIndex = (int)Math.Round(_maxVolume * _musicVolume);
		int selectedVolume = (int)Math.Round(_maxVolume * _musicVolume);
		string selectedOption = selectedVolume.ToString();
		_musicVolumeEventChannel.RaiseEvent(_musicVolume);
		_musicVolumeField.FillSettingField(_maxVolume + 1, selectedPaginationIndex, selectedOption);
	}

	private void SetSfxVolumeField()
	{
		int selectedPaginationIndex = (int)Math.Round(_maxVolume * _sfxVolume);
		int selectedVolume = (int)Math.Round(_maxVolume * _sfxVolume);
		string selectedOption = selectedVolume.ToString();
		_sFXVolumeEventChannel.RaiseEvent(_sfxVolume);
		_sfxVolumeField.FillSettingField(_maxVolume + 1, selectedPaginationIndex, selectedOption);
	}

	private void SetMasterVolumeField()
	{
		int selectedPaginationIndex = (int)Math.Round(_maxVolume * _masterVolume);
		int selectedVolume = (int)Math.Round(_maxVolume * _masterVolume);
		string selectedOption = selectedVolume.ToString();
		_masterVolumeEventChannel.RaiseEvent(_masterVolume);
		_masterVolumeField.FillSettingField(_maxVolume + 1, selectedPaginationIndex, selectedOption);
	}

	private void SetMusicVolume()
	{
		_musicVolumeEventChannel.RaiseEvent(_musicVolume);
	}

	private void SetSfxVolume()
	{
		_sFXVolumeEventChannel.RaiseEvent(_sfxVolume);
	}

	private void SetMasterVolume()
	{
		_masterVolumeEventChannel.RaiseEvent(_masterVolume);
	}

	private void IncreaseMasterVolume()
	{
		_masterVolume = Mathf.Clamp01(_masterVolume + 1f / _maxVolume);
		SetMasterVolumeField();
	}

	private void DecreaseMasterVolume()
	{
		_masterVolume = Mathf.Clamp01(_masterVolume - 1f / _maxVolume);
		SetMasterVolumeField();
	}

	private void IncreaseMusicVolume()
	{
		_musicVolume = Mathf.Clamp01(_musicVolume + 1f / _maxVolume);
		SetMusicVolumeField();
	}

	private void DecreaseMusicVolume()
	{
		_musicVolume = Mathf.Clamp01(_musicVolume - 1f / _maxVolume);
		SetMusicVolumeField();
	}

	private void IncreaseSFXVolume()
	{
		_sfxVolume = Mathf.Clamp01(_sfxVolume + 1f / _maxVolume);
		SetSfxVolumeField();
	}

	private void DecreaseSFXVolume()
	{
		_sfxVolume = Mathf.Clamp01(_sfxVolume - 1f / _maxVolume);
		SetSfxVolumeField();
	}

	/// <summary>Restores the cached saved volumes and refreshes all three setting fields without raising the _save event.</summary>
	private void ResetVolumes()
	{
		float savedSfxVolume = _savedSfxVolume;
		float savedMusicVolume = _savedMusicVolume;
		float savedMasterVolume = _savedMasterVolume;
		_musicVolume = savedSfxVolume;
		_sfxVolume = savedMusicVolume;
		_savedMusicVolume = savedSfxVolume;
		_savedSfxVolume = savedMusicVolume;
		_masterVolume = savedMasterVolume;
		SetMusicVolumeField();
		SetSfxVolumeField();
		SetMasterVolumeField();
	}

	/// <summary>Copies current volumes into the saved cache and invokes the _save event as (music, sfx, master), which UISettingsController persists.</summary>
	private void SaveVolumes()
	{
		UnityAction<float, float, float> save = _save;
		float masterVolume = _masterVolume;
		float musicVolume = _musicVolume;
		float sfxVolume = _sfxVolume;
		_savedMasterVolume = masterVolume;
		_savedMusicVolume = musicVolume;
		_savedSfxVolume = sfxVolume;
		save(musicVolume, sfxVolume, masterVolume);
	}
}

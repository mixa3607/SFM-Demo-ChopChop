using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;

/// <summary>Graphics settings tab that edits resolution, MSAA sample count, shadow distance and fullscreen state live, caching a baseline for ResetSettings and publishing changes through the _save event.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UISettingsGraphicsComponent : MonoBehaviour
{
	[SerializeField]
	private List<ShadowDistanceTier> _shadowDistanceTierList;

	[SerializeField]
	private UniversalRenderPipelineAsset _uRPAsset;

	private int _savedResolutionIndex;

	private int _savedAntiAliasingIndex;

	private int _savedShadowDistanceTier;

	private bool _savedFullscreenState;

	private int _currentResolutionIndex;

	private List<Resolution> _resolutionsList;

	[SerializeField]
	private UISettingItemFiller _resolutionsField;

	private int _currentAntiAliasingIndex;

	private List<string> _currentAntiAliasingList;

	[SerializeField]
	private UISettingItemFiller _antiAliasingField;

	private int _currentShadowDistanceTier;

	[SerializeField]
	private UISettingItemFiller _shadowDistanceField;

	private bool _isFullscreen;

	[SerializeField]
	private UISettingItemFiller _fullscreenField;

	public event UnityAction<int, int, float, bool> _save;

	private Resolution _currentResolution;

	[SerializeField]
	private UIGenericButton _saveButton;

	[SerializeField]
	private UIGenericButton _resetButton;

	private void OnEnable()
	{
		_resolutionsField.OnNextOption += NextResolution;
		_resolutionsField.OnPreviousOption += PreviousResolution;
		_shadowDistanceField.OnNextOption += NextShadowDistanceTier;
		_shadowDistanceField.OnPreviousOption += PreviousShadowDistanceTier;
		_fullscreenField.OnNextOption += NextFullscreenState;
		_fullscreenField.OnPreviousOption += PreviousFullscreenState;
		_antiAliasingField.OnNextOption += NextAntiAliasingTier;
		_antiAliasingField.OnPreviousOption += PreviousAntiAliasingTier;
		_saveButton.Clicked += SaveSettings;
		_resetButton.Clicked += ResetSettings;
	}

	/// <summary>Reverts every graphics setting to the saved baseline when the panel is hidden, then detaches the pagination and button listeners.</summary>
	private void OnDisable()
	{
		_currentResolutionIndex = _savedResolutionIndex;
		OnResolutionChange();
		_currentAntiAliasingIndex = _savedAntiAliasingIndex;
		_uRPAsset.msaaSampleCount = _savedAntiAliasingIndex;
		SetAntiAliasingField();
		_currentShadowDistanceTier = _savedShadowDistanceTier;
		OnShadowDistanceChange();
		_isFullscreen = _savedFullscreenState;
		OnFullscreenChange();
		_resolutionsField.OnNextOption -= NextResolution;
		_resolutionsField.OnPreviousOption -= PreviousResolution;
		_shadowDistanceField.OnNextOption -= NextShadowDistanceTier;
		_shadowDistanceField.OnPreviousOption -= PreviousShadowDistanceTier;
		_fullscreenField.OnNextOption -= NextFullscreenState;
		_fullscreenField.OnPreviousOption -= PreviousFullscreenState;
		_antiAliasingField.OnNextOption -= NextAntiAliasingTier;
		_antiAliasingField.OnPreviousOption -= PreviousAntiAliasingTier;
		_saveButton.Clicked -= SaveSettings;
		_resetButton.Clicked -= ResetSettings;
	}

	/// <summary>Reads the current screen, MSAA and URP shadow settings and records them as the saved baseline restored by ResetSettings and OnDisable.</summary>
	public void Init()
	{
		_resolutionsList = GetResolutionsList();
		_currentShadowDistanceTier = GetCurrentShadowDistanceTier();
		_currentAntiAliasingList = GetDropdownData(Enum.GetNames(typeof(MsaaQuality)));
		_currentResolution = Screen.currentResolution;
		_currentResolutionIndex = GetCurrentResolutionIndex();
		_isFullscreen = Screen.fullScreen;
		_currentAntiAliasingIndex = _uRPAsset.msaaSampleCount;
		_savedResolutionIndex = _currentResolutionIndex;
		_savedShadowDistanceTier = _currentShadowDistanceTier;
		_savedAntiAliasingIndex = _currentAntiAliasingIndex;
		_savedFullscreenState = _isFullscreen;
	}

	public void Setup()
	{
		Init();
		SetResolutionField();
		SetShadowDistance();
		SetFullscreen();
		SetAntiAliasingField();
	}

	private void SetResolutionField()
	{
		string resolutionLabel = _resolutionsList[_currentResolutionIndex].ToString();
		int length = resolutionLabel.IndexOf("@");
		string selectedOption = resolutionLabel.Substring(0, length);
		_resolutionsField.FillSettingField(_resolutionsList.Count, _currentResolutionIndex, selectedOption);
	}

	private List<Resolution> GetResolutionsList()
	{
		List<Resolution> resolutions = new List<Resolution>();
		for (int i = 0; i < Screen.resolutions.Length; i++)
		{
			resolutions.Add(Screen.resolutions[i]);
		}
		return resolutions;
	}

	private int GetCurrentResolutionIndex()
	{
		if (_resolutionsList == null)
		{
			_resolutionsList = GetResolutionsList();
		}
		return _resolutionsList.FindIndex(0, _resolutionsList.Count, (Resolution resolution) => resolution.width == _currentResolution.width && resolution.height == _currentResolution.height);
	}

	private void NextResolution()
	{
		_currentResolutionIndex++;
		_currentResolutionIndex = Mathf.Clamp(_currentResolutionIndex, 0, _resolutionsList.Count - 1);
		OnResolutionChange();
	}

	private void PreviousResolution()
	{
		_currentResolutionIndex--;
		_currentResolutionIndex = Mathf.Clamp(_currentResolutionIndex, 0, _resolutionsList.Count - 1);
		OnResolutionChange();
	}

	private void OnResolutionChange()
	{
		_currentResolution = _resolutionsList[_currentResolutionIndex];
		Screen.SetResolution(_currentResolution.width, _currentResolution.height, _isFullscreen);
		SetResolutionField();
	}

	private void SetShadowDistance()
	{
		ShadowDistanceTier shadowDistanceTier = _shadowDistanceTierList[_currentShadowDistanceTier];
		_shadowDistanceField.FillSettingField_Localized(_shadowDistanceTierList.Count, _currentShadowDistanceTier, shadowDistanceTier.TierDescription);
	}

	private int GetCurrentShadowDistanceTier()
	{
		int tierIndex = _shadowDistanceTierList.FindIndex((ShadowDistanceTier tier) => tier.Distance == _uRPAsset.shadowDistance);
		if (tierIndex == -1)
		{
			Debug.LogError("Current shadow distance is not in the tier List " + _uRPAsset.shadowDistance.ToString());
			return -1;
		}
		return _shadowDistanceTierList.FindIndex(0, _shadowDistanceTierList.Count, (ShadowDistanceTier tier) => tier.Distance == _uRPAsset.shadowDistance);
	}

	private void NextShadowDistanceTier()
	{
		_currentShadowDistanceTier++;
		_currentShadowDistanceTier = Mathf.Clamp(_currentShadowDistanceTier, 0, _shadowDistanceTierList.Count);
		OnShadowDistanceChange();
	}

	private void PreviousShadowDistanceTier()
	{
		_currentShadowDistanceTier--;
		_currentShadowDistanceTier = Mathf.Clamp(_currentShadowDistanceTier, 0, _shadowDistanceTierList.Count);
		OnShadowDistanceChange();
	}

	private void OnShadowDistanceChange()
	{
		_uRPAsset.shadowDistance = _shadowDistanceTierList[_currentShadowDistanceTier].Distance;
		SetShadowDistance();
	}

	private void SetFullscreen()
	{
		if (!_isFullscreen)
		{
			_fullscreenField.FillSettingField_Localized(2, 0, "Off");
		}
		else
		{
			_fullscreenField.FillSettingField_Localized(2, 1, "On");
		}
	}

	private bool GetCurrentFullscreenState()
	{
		return Screen.fullScreen;
	}

	private void NextFullscreenState()
	{
		_isFullscreen = true;
		OnFullscreenChange();
	}

	private void PreviousFullscreenState()
	{
		_isFullscreen = false;
		OnFullscreenChange();
	}

	private void OnFullscreenChange()
	{
		Screen.fullScreen = _isFullscreen;
		SetFullscreen();
	}

	private void SetAntiAliasingField()
	{
		string optionLabel = _currentAntiAliasingList[_currentAntiAliasingIndex];
		optionLabel = optionLabel.Replace("_", "");
		_antiAliasingField.FillSettingField(_currentAntiAliasingList.Count, _currentAntiAliasingIndex, optionLabel);
	}

	private int GetCurrentAntialiasing()
	{
		return _uRPAsset.msaaSampleCount;
	}

	private void NextAntiAliasingTier()
	{
		_currentAntiAliasingIndex++;
		_currentAntiAliasingIndex = Mathf.Clamp(_currentAntiAliasingIndex, 0, _currentAntiAliasingList.Count - 1);
		_uRPAsset.msaaSampleCount = _currentAntiAliasingIndex;
		SetAntiAliasingField();
	}

	private void PreviousAntiAliasingTier()
	{
		_currentAntiAliasingIndex--;
		_currentAntiAliasingIndex = Mathf.Clamp(_currentAntiAliasingIndex, 0, _currentAntiAliasingList.Count - 1);
		_uRPAsset.msaaSampleCount = _currentAntiAliasingIndex;
		SetAntiAliasingField();
	}

	private void OnAntiAliasingChange()
	{
		_uRPAsset.msaaSampleCount = _currentAntiAliasingIndex;
		SetAntiAliasingField();
	}

	private List<string> GetDropdownData(string[] optionNames, params string[] customOptions)
	{
		List<string> dropdownData = new List<string>();
		if (optionNames.Length > 0)
		{
			for (int i = 0; i < optionNames.Length; i++)
			{
				dropdownData.Add(optionNames[i]);
			}
		}
		if (customOptions.Length > 0)
		{
			for (int j = 0; j < customOptions.Length; j++)
			{
				dropdownData.Add(customOptions[j]);
			}
		}
		return dropdownData;
	}

	/// <summary>Commits the current selections as the new baseline and raises _save with resolution index, MSAA count, shadow distance and fullscreen flag.</summary>
	public void SaveSettings()
	{
		_savedResolutionIndex = _currentResolutionIndex;
		_savedAntiAliasingIndex = _currentAntiAliasingIndex;
		_savedShadowDistanceTier = _currentShadowDistanceTier;
		_savedFullscreenState = _isFullscreen;
		_save(_currentResolutionIndex, _currentAntiAliasingIndex, _shadowDistanceTierList[_currentShadowDistanceTier].Distance, _isFullscreen);
	}

	public void ResetSettings()
	{
		_currentResolutionIndex = _savedResolutionIndex;
		OnResolutionChange();
		_currentAntiAliasingIndex = _savedAntiAliasingIndex;
		_uRPAsset.msaaSampleCount = _savedAntiAliasingIndex;
		SetAntiAliasingField();
		_currentShadowDistanceTier = _savedShadowDistanceTier;
		OnShadowDistanceChange();
		_isFullscreen = _savedFullscreenState;
		OnFullscreenChange();
	}

	public UISettingsGraphicsComponent()
	{
		_shadowDistanceTierList = new List<ShadowDistanceTier>();
		_save = delegate
		{
		};
	}
}

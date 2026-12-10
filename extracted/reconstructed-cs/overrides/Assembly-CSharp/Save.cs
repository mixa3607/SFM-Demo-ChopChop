using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 1)]
[Serializable]
public class Save
{
	public string _locationId;

	public List<SerializedItemStack> _itemStacks;

	public List<string> _finishedQuestlineItemsGUIds;

	public float _masterVolume;

	public float _musicVolume;

	public float _sfxVolume;

	public int _resolutionsIndex;

	public int _antiAliasingIndex;

	public float _shadowDistance;

	public bool _isFullscreen;

	public Locale _currentLocale;

	public void SaveSettings(SettingsSO settings)
	{
		_masterVolume = settings.MasterVolume;
		_musicVolume = settings.MusicVolume;
		_sfxVolume = settings.SfxVolume;
		_resolutionsIndex = settings.ResolutionsIndex;
		_antiAliasingIndex = settings.AntiAliasingIndex;
		_shadowDistance = settings.ShadowDistance;
		_isFullscreen = settings.IsFullscreen;
		_currentLocale = settings.CurrentLocale;
	}

	public string ToJson()
	{
		return JsonUtility.ToJson(this, prettyPrint: false);
	}

	public void LoadFromJson(string json)
	{
		if (string.IsNullOrEmpty(json))
		{
			return;
		}
		object self = this;
		if (self == null)
		{
			throw new ArgumentNullException("objectToOverwrite");
		}
		if (self is UnityEngine.Object obj && !(obj is MonoBehaviour) && !(obj is ScriptableObject))
		{
			throw new ArgumentException("Engine types cannot be overwritten from JSON outside of the Editor.");
		}
		JsonUtility.FromJsonOverwrite(json, this);
	}

	public Save()
	{
		_itemStacks = new List<SerializedItemStack>();
		_finishedQuestlineItemsGUIds = new List<string>();
	}
}

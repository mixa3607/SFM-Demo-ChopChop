using UnityEngine;
using UnityEngine.Localization;

/// <summary>ScriptableObject holding the player's audio, graphics, and locale preferences, persisted to and restored from Save data by SettingsSystem.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class SettingsSO : ScriptableObject
{
	[SerializeField]
	private float _masterVolume;

	[SerializeField]
	private float _musicVolume;

	[SerializeField]
	private float _sfxVolume;

	[SerializeField]
	private int _resolutionsIndex;

	[SerializeField]
	private int _antiAliasingIndex;

	[SerializeField]
	private float _shadowDistance;

	[SerializeField]
	private bool _isFullscreen;

	[SerializeField]
	private Locale _currentLocale;

	public float MasterVolume => _masterVolume;

	public float MusicVolume => _musicVolume;

	public float SfxVolume => _sfxVolume;

	public int ResolutionsIndex => _resolutionsIndex;

	public int AntiAliasingIndex => _antiAliasingIndex;

	public float ShadowDistance => _shadowDistance;

	public bool IsFullscreen => _isFullscreen;

	public Locale CurrentLocale => _currentLocale;

	public void SaveAudioSettings(float newMusicVolume, float newSfxVolume, float newMasterVolume)
	{
		_masterVolume = newMasterVolume;
		_musicVolume = newMusicVolume;
		_sfxVolume = newSfxVolume;
	}

	public void SaveGraphicsSettings(int newResolutionsIndex, int newAntiAliasingIndex, float newShadowDistance, bool fullscreenState)
	{
		_isFullscreen = fullscreenState;
		_shadowDistance = newShadowDistance;
		_resolutionsIndex = newResolutionsIndex;
		_antiAliasingIndex = newAntiAliasingIndex;
	}

	public void SaveLanguageSettings(Locale locale)
	{
		_currentLocale = locale;
	}

	public void LoadSavedSettings(Save savedFile)
	{
		_masterVolume = savedFile._masterVolume;
		_musicVolume = savedFile._musicVolume;
		_sfxVolume = savedFile._sfxVolume;
		_resolutionsIndex = savedFile._resolutionsIndex;
		_antiAliasingIndex = savedFile._antiAliasingIndex;
		_shadowDistance = savedFile._shadowDistance;
		_isFullscreen = savedFile._isFullscreen;
		_currentLocale = savedFile._currentLocale;
	}
}

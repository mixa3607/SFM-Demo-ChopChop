using System;
using UnityEngine.Localization;

/// <summary>Serializable descriptor pairing a settings category with its localized tab title for the settings menu.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[Serializable]
public class SettingTab
{
	/// <summary>Settings category this tab represents (Language, Graphics, or Audio).</summary>
	public SettingsType settingTabsType;

	/// <summary>Localized display label shown on the tab.</summary>
	public LocalizedString title;
}

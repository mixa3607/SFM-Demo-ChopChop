using System;
using UnityEngine.Localization;

/// <summary>Serializable settings entry consumed by UISettingFieldsFiller to pick the control kind and localized label for one option.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[Serializable]
public class SettingField
{
	/// <summary>Settings tab (Language, Graphics, Audio) the option is grouped under.</summary>
	public SettingsType settingTabsType;

	public SettingFieldType settingFieldType;

	public LocalizedString title;
}

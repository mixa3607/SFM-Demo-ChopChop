using System;

/// <summary>Identifies which game setting a SettingField controls; consumed by UISettingFieldsFiller when populating the settings menu.</summary>
[Serializable]
public enum SettingFieldType
{
	Language,
	Volume_SFx,
	Volume_Music,
	Resolution,
	FullScreen,
	ShadowDistance,
	AntiAliasing,
	ShadowQuality,
	Volume_Master
}

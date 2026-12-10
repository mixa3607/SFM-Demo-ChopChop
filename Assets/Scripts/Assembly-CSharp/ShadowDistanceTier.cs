using System;

/// <summary>Serializable shadow-quality preset pairing a URP shadow distance with its localized dropdown label, consumed by UISettingsGraphicsComponent.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[Serializable]
public class ShadowDistanceTier
{
	/// <summary>Shadow distance written to UniversalRenderPipelineAsset.shadowDistance when this tier is selected.</summary>
	public float Distance;

	/// <summary>Localized display name shown in the shadow distance settings dropdown.</summary>
	public string TierDescription;
}

using UnityEngine;
using UnityEngine.Localization;

/// <summary>Scene asset describing a teleportable location, adding a localized display name to the base GameSceneSO scene reference.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class LocationSO : GameSceneSO
{
	/// <summary>Localized location name bound into UI string events by LocalizeSceneNameFromSO.</summary>
	public LocalizedString locationName;
}

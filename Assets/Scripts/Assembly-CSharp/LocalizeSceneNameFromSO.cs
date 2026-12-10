using UnityEngine;
using UnityEngine.Localization.Components;

/// <summary>Binds the serialized LocalizeStringEvent to the location's localized scene name at startup.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
public class LocalizeSceneNameFromSO : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _localizationEvent;

	[SerializeField]
	private LocationSO _location;

	private void Start()
	{
		LocationSO location = _location;
		_localizationEvent.StringReference = location.locationName;
	}
}

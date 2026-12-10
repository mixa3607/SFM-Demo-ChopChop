using TMPro;
using UnityEngine;

/// <summary>Debug-menu button that labels itself with a destination location and entrance path, then asks its parent EditorTeleporter to teleport there.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class LocationTeleporterButton : MonoBehaviour
{
	[SerializeField]
	private LocationSO _location;

	[SerializeField]
	private PathSO _path;

	[SerializeField]
	private TextMeshProUGUI label;

	private EditorTeleporter _teleporter;

	private void Awake()
	{
		EditorTeleporter componentInParent = GetComponentInParent<EditorTeleporter>();
		_teleporter = componentInParent;
	}

	private void Start()
	{
		TextMeshProUGUI textMeshProUGUI = label;
		string locationName = _location.name;
		string pathName = _path.name;
		string labelText = locationName + " via " + pathName;
		textMeshProUGUI.text = labelText;
	}

	/// <summary>Routes the configured location/path pair to the parent EditorTeleporter, which switches paths and raises the load-location request.</summary>
	public void IssueTeleport()
	{
		_teleporter.Teleport(_location, _path);
	}
}

using TMPro;
using UnityEngine;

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
		string text = _location.name;
		string text2 = _path.name;
		string text3 = text + " via " + text2;
		textMeshProUGUI.text = text3;
	}

	public void IssueTeleport()
	{
		_teleporter.Teleport(_location, _path);
	}
}

using UnityEngine;

/// <summary>Development cheat UI that toggles a hidden menu and teleports to any LocationSO via a chosen PathSO, broadcasting load requests through the shared LoadEventChannelSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class EditorTeleporter : MonoBehaviour
{
	[SerializeField]
	private InputReader _inputReader;

	/// <summary>Cheat menu root object, hidden on Start and toggled by the InputReader cheat-menu event.</summary>
	[SerializeField]
	private GameObject _cheatMenu;

	/// <summary>Shared path storage written before a teleport so the destination knows which entrance was used.</summary>
	[SerializeField]
	private PathStorageSO _path;

	[SerializeField]
	private LoadEventChannelSO _loadLocationRequest;

	/// <summary>Tracks the previous destination to suppress redundant load requests when the same location is selected twice.</summary>
	private LocationSO _lastLocationTeleportedTo;

	private void OnEnable()
	{
		_inputReader.CheatMenuEvent += ToggleCheatMenu;
	}

	private void OnDisable()
	{
		_inputReader.CheatMenuEvent -= ToggleCheatMenu;
	}

	private void Start()
	{
		_cheatMenu.SetActive(false);
	}

	private void ToggleCheatMenu()
	{
		_cheatMenu.SetActive(!_cheatMenu.activeInHierarchy);
	}

	/// <summary>Records the chosen entrance in path storage and raises a load request for the destination, skipping repeats of the last location.</summary>
	public void Teleport(LocationSO where, PathSO whichEntrance)
	{
		if (where != _lastLocationTeleportedTo)
		{
			_path.lastPathTaken = whichEntrance;
			_lastLocationTeleportedTo = where;
			_loadLocationRequest.RaiseEvent(where);
		}
	}
}

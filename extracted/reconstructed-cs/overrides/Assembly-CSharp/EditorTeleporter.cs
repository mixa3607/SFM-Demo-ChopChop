using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class EditorTeleporter : MonoBehaviour
{
	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private GameObject _cheatMenu;

	[SerializeField]
	private PathStorageSO _path;

	[SerializeField]
	private LoadEventChannelSO _loadLocationRequest;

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

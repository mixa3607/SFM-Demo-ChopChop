using UnityEngine;

/// <summary>Lazily spawns and toggles the pause menu prefab, swapping InputReader between the menu and gameplay action maps.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class MenuController : MonoBehaviour
{
	[SerializeField]
	private InputReader _inputReader;

	/// <summary>Menu prefab instantiated on first open and reused for all subsequent openings.</summary>
	[SerializeField]
	private GameObject _menuPrefab;

	private GameObject _menuInstance;

	/// <summary>Instantiates the menu if needed, shows it, and enables the menu input map.</summary>
	private void OpenMenu()
	{
		if (_menuInstance == null)
		{
			_menuInstance = Object.Instantiate(_menuPrefab);
		}
		_menuInstance.SetActive(value: true);
		_inputReader.EnableMenuInput();
	}

	/// <summary>Hides the menu and restores the gameplay input map.</summary>
	private void UnpauseMenu()
	{
		_menuInstance.SetActive(value: false);
		_inputReader.EnableGameplayInput();
	}
}

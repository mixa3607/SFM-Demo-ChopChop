using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class MenuController : MonoBehaviour
{
	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private GameObject _menuPrefab;

	private GameObject _menuInstance;

	private void OpenMenu()
	{
		if (_menuInstance == null)
		{
			_menuInstance = Object.Instantiate(_menuPrefab);
		}
		_menuInstance.SetActive(value: true);
		_inputReader.EnableMenuInput();
	}

	private void UnpauseMenu()
	{
		_menuInstance.SetActive(value: false);
		_inputReader.EnableGameplayInput();
	}
}

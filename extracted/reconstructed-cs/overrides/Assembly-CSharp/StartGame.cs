using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class StartGame : MonoBehaviour
{
	[SerializeField]
	private GameSceneSO _locationsToLoad;

	[SerializeField]
	private SaveSystem _saveSystem;

	[SerializeField]
	private bool _showLoadScreen;

	[SerializeField]
	private LoadEventChannelSO _loadLocation;

	[SerializeField]
	private VoidEventChannelSO _onNewGameButton;

	[SerializeField]
	private VoidEventChannelSO _onContinueButton;

	private bool _hasSaveData;

	private void Start()
	{
		_hasSaveData = _saveSystem.LoadSaveDataFromDisk();
		_onNewGameButton.OnEventRaised += StartNewGame;
		_onContinueButton.OnEventRaised += ContinuePreviousGame;
	}

	private void OnDestroy()
	{
		_onNewGameButton.OnEventRaised -= StartNewGame;
		_onContinueButton.OnEventRaised -= ContinuePreviousGame;
	}

	private void StartNewGame()
	{
		_hasSaveData = false;
		_saveSystem.WriteEmptySaveFile();
		_saveSystem.SetNewGameData();
		_loadLocation.RaiseEvent(_locationsToLoad, _showLoadScreen);
	}

	private void ContinuePreviousGame()
	{
		StartCoroutine(LoadSaveGame());
	}

	private void OnResetSaveDataPress()
	{
		_hasSaveData = false;
	}

	private IEnumerator LoadSaveGame()
	{
		yield return StartCoroutine(_saveSystem.LoadSavedInventory());
		_saveSystem.LoadSavedQuestlineStatus();
		AsyncOperationHandle<LocationSO> asyncOperationHandle = Addressables.LoadAssetAsync<LocationSO>(_saveSystem.saveData._locationId);
		yield return asyncOperationHandle;
		if (asyncOperationHandle.Status == AsyncOperationStatus.Succeeded)
		{
			_loadLocation.RaiseEvent(asyncOperationHandle.Result, _showLoadScreen);
		}
	}
}

using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;

/// <summary>Main-menu bootstrap that wires the new-game and continue buttons to the save system's reset/restore flows and dispatches location loads.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class StartGame : MonoBehaviour
{
	/// <summary>Initial location requested when the player starts a brand new game.</summary>
	[SerializeField]
	private GameSceneSO _locationsToLoad;

	[SerializeField]
	private SaveSystem _saveSystem;

	/// <summary>Passed through to the load event to toggle the loading screen while the location loads.</summary>
	[SerializeField]
	private bool _showLoadScreen;

	[SerializeField]
	private LoadEventChannelSO _loadLocation;

	[SerializeField]
	private VoidEventChannelSO _onNewGameButton;

	[SerializeField]
	private VoidEventChannelSO _onContinueButton;

	/// <summary>Whether a save file existed at startup; cleared when starting a new game or resetting save data.</summary>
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

	/// <summary>Wipes the save file, resets inventory and questlines, then loads the initial location.</summary>
	private void StartNewGame()
	{
		_hasSaveData = false;
		_saveSystem.WriteEmptySaveFile();
		_saveSystem.SetNewGameData();
		_loadLocation.RaiseEvent(_locationsToLoad, _showLoadScreen);
	}

	/// <summary>Restores saved inventory and questline progress, then loads the saved location.</summary>
	private void ContinuePreviousGame()
	{
		StartCoroutine(LoadSaveGame());
	}

	/// <summary>Marks that no save data is available, disabling the continue path after a reset.</summary>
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

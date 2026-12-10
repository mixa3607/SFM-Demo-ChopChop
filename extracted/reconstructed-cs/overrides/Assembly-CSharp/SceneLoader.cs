using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class SceneLoader : MonoBehaviour
{
	[SerializeField]
	private GameSceneSO _gameplayScene;

	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private LoadEventChannelSO _loadLocation;

	[SerializeField]
	private LoadEventChannelSO _loadMenu;

	[SerializeField]
	private LoadEventChannelSO _coldStartupLocation;

	[SerializeField]
	private BoolEventChannelSO _toggleLoadingScreen;

	[SerializeField]
	private VoidEventChannelSO _onSceneReady;

	[SerializeField]
	private FadeChannelSO _fadeRequestChannel;

	private AsyncOperationHandle<SceneInstance> _loadingOperationHandle;

	private AsyncOperationHandle<SceneInstance> _gameplayManagerLoadingOpHandle;

	private GameSceneSO _sceneToLoad;

	private GameSceneSO _currentlyLoadedScene;

	private bool _showLoadingScreen;

	private SceneInstance _gameplayManagerSceneInstance;

	private float _fadeDuration = 0.5f;

	private bool _isLoading;

	private void OnEnable()
	{
		_loadLocation.OnLoadingRequested += LoadLocation;
		_loadMenu.OnLoadingRequested += LoadMenu;
	}

	private void OnDisable()
	{
		_loadLocation.OnLoadingRequested -= LoadLocation;
		_loadMenu.OnLoadingRequested -= LoadMenu;
	}

	private void LoadLocation(GameSceneSO locationToLoad, bool showLoadingScreen, bool fadeScreen)
	{
		if (_isLoading)
		{
			return;
		}
		_sceneToLoad = locationToLoad;
		_showLoadingScreen = showLoadingScreen;
		_isLoading = true;
		if (_gameplayManagerSceneInstance.Scene.isLoaded)
		{
			StartCoroutine(UnloadPreviousScene());
			return;
		}
		_gameplayManagerLoadingOpHandle = _gameplayScene.sceneReference.LoadSceneAsync(LoadSceneMode.Additive);
		_gameplayManagerLoadingOpHandle.Completed += OnGameplayManagersLoaded;
	}

	private void OnGameplayManagersLoaded(AsyncOperationHandle<SceneInstance> obj)
	{
		_gameplayManagerSceneInstance = _gameplayManagerLoadingOpHandle.Result;
		StartCoroutine(UnloadPreviousScene());
	}

	private void LoadMenu(GameSceneSO menuToLoad, bool showLoadingScreen, bool fadeScreen)
	{
		if (_isLoading)
		{
			return;
		}
		_sceneToLoad = menuToLoad;
		_showLoadingScreen = showLoadingScreen;
		_isLoading = true;
		if (_gameplayManagerSceneInstance.Scene.isLoaded)
		{
			Addressables.UnloadSceneAsync(_gameplayManagerLoadingOpHandle);
		}
		StartCoroutine(UnloadPreviousScene());
	}

	private IEnumerator UnloadPreviousScene()
	{
		_inputReader.DisableAllInput();
		_fadeRequestChannel.FadeOut(_fadeDuration);
		yield return new WaitForSeconds(_fadeDuration);
		if (_currentlyLoadedScene != null)
		{
			_currentlyLoadedScene.sceneReference.UnLoadScene();
		}
		LoadNewScene();
	}

	private void LoadNewScene()
	{
		if (_showLoadingScreen)
		{
			_toggleLoadingScreen.RaiseEvent(true);
		}
		_loadingOperationHandle = _sceneToLoad.sceneReference.LoadSceneAsync(LoadSceneMode.Additive, activateOnLoad: true);
		_loadingOperationHandle.Completed += OnNewSceneLoaded;
	}

	private void OnNewSceneLoaded(AsyncOperationHandle<SceneInstance> obj)
	{
		_currentlyLoadedScene = _sceneToLoad;
		SceneManager.SetActiveScene(obj.Result.Scene);
		LightProbes.TetrahedralizeAsync();
		_isLoading = false;
		if (_showLoadingScreen)
		{
			_toggleLoadingScreen.RaiseEvent(false);
		}
		_fadeRequestChannel.FadeIn(_fadeDuration);
		_onSceneReady.RaiseEvent();
	}

	private void StartGameplay()
	{
		_onSceneReady.RaiseEvent();
	}

	private void ExitGame()
	{
		Application.Quit();
		Debug.Log("Exit!");
	}
}

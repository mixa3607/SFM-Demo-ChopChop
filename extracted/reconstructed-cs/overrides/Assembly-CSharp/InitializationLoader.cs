using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class InitializationLoader : MonoBehaviour
{
	[SerializeField]
	private GameSceneSO _managersScene;

	[SerializeField]
	private GameSceneSO _menuToLoad;

	[SerializeField]
	private AssetReference _menuLoadChannel;

	private void Start()
	{
		_managersScene.sceneReference.LoadSceneAsync(LoadSceneMode.Additive).Completed += LoadEventChannel;
	}

	private void LoadEventChannel(AsyncOperationHandle<SceneInstance> obj)
	{
		_menuLoadChannel.LoadAssetAsync<LoadEventChannelSO>().Completed += LoadMainMenu;
	}

	private void LoadMainMenu(AsyncOperationHandle<LoadEventChannelSO> obj)
	{
		obj.Result.RaiseEvent(_menuToLoad, showLoadingScreen: true);
		SceneManager.UnloadSceneAsync(0);
	}
}

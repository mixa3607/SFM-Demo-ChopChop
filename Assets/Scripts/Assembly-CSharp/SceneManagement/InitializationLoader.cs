using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

/// <summary>Bootstrap loader that additively loads the persistent managers scene, resolves the LoadEventChannelSO, requests the menu scene, and unloads the bootstrap scene at build index 0.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class InitializationLoader : MonoBehaviour
{
	/// <summary>Persistent managers scene loaded additively first so its scene loader can service later load requests.</summary>
	[SerializeField]
	private GameSceneSO _managersScene;

	/// <summary>Menu scene passed to the load channel once initialization completes.</summary>
	[SerializeField]
	private GameSceneSO _menuToLoad;

	/// <summary>Asset reference to the LoadEventChannelSO used to dispatch the menu load request.</summary>
	[SerializeField]
	private AssetReference _menuLoadChannel;

	private void Start()
	{
		_managersScene.sceneReference.LoadSceneAsync(LoadSceneMode.Additive).Completed += LoadEventChannel;
	}

	private void LoadEventChannel(AsyncOperationHandle<SceneInstance> managersSceneHandle)
	{
		_menuLoadChannel.LoadAssetAsync<LoadEventChannelSO>().Completed += LoadMainMenu;
	}

	private void LoadMainMenu(AsyncOperationHandle<LoadEventChannelSO> channelHandle)
	{
		channelHandle.Result.RaiseEvent(_menuToLoad, showLoadingScreen: true);
		SceneManager.UnloadSceneAsync(0);
	}
}

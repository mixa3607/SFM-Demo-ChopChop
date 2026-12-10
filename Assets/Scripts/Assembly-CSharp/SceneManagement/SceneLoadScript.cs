using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Trigger volume that additively loads the scene identified by scenePath + sceneName when entered, and only if that scene is not already loaded.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class SceneLoadScript : MonoBehaviour
{
	/// <summary>Path prefix prepended to sceneName when calling SceneManager.LoadSceneAsync.</summary>
	public string scenePath;

	/// <summary>Scene name used both for the already-loaded check and as the async load target.</summary>
	public string sceneName;

	/// <summary>Scans currently loaded scenes and additively loads the configured scene if its name is not already present.</summary>
	private void OnTriggerEnter(Collider other)
	{
		bool isSceneAlreadyLoaded = false;
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			if (sceneName.Equals(SceneManager.GetSceneAt(i).name))
			{
				isSceneAlreadyLoaded = true;
			}
		}
		if (!isSceneAlreadyLoaded)
		{
			SceneManager.LoadSceneAsync(scenePath + sceneName, new LoadSceneParameters(LoadSceneMode.Additive));
			SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
		}
	}
}

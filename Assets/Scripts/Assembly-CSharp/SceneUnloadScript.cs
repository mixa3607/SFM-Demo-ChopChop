using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Unloads a scene by name when a collider exits this trigger, provided the scene is currently loaded.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class SceneUnloadScript : MonoBehaviour
{
	/// <summary>Name of the loaded scene to unload when a collider exits the trigger.</summary>
	public string sceneName;

	/// <summary>Logs each loaded scene and unloads sceneName asynchronously when a loaded scene name matches.</summary>
	private void OnTriggerExit(Collider other)
	{
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			Debug.Log(SceneManager.GetSceneAt(i).name);
			if (sceneName.Equals(SceneManager.GetSceneAt(i).name))
			{
				SceneManager.UnloadSceneAsync(sceneName);
			}
		}
	}
}

using UnityEngine;
using UnityEngine.SceneManagement;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class SceneUnloadScript : MonoBehaviour
{
	public string sceneName;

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

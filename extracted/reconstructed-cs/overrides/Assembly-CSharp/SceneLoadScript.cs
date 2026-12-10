using UnityEngine;
using UnityEngine.SceneManagement;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class SceneLoadScript : MonoBehaviour
{
	public string scenePath;

	public string sceneName;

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

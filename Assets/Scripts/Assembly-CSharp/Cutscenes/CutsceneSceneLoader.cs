using UnityEngine;

/// <summary>Requests loading the assigned cutscene scene through the scene load event channel, with fading but no loading screen.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
public class CutsceneSceneLoader : MonoBehaviour
{
	[SerializeField]
	private GameSceneSO _sceneToLoad;

	[SerializeField]
	private LoadEventChannelSO _sceneLoadChannel;

	/// <summary>Raises the load request for the assigned scene with fade enabled and the loading screen suppressed, suitable for cutscene transitions.</summary>
	public void LoadScene()
	{
		_sceneLoadChannel.RaiseEvent(_sceneToLoad, showLoadingScreen: false, fadeScreen: true);
	}
}

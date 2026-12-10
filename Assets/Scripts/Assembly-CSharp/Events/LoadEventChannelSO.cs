using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that requests loading a GameSceneSO and is consumed by SceneLoader via OnLoadingRequested.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class LoadEventChannelSO : DescriptionBaseSO
{
	/// <summary>Raised with the target scene, whether to show the loading screen, and whether to fade the screen; SceneLoader binds this to LoadLocation and LoadMenu.</summary>
	public UnityAction<GameSceneSO, bool, bool> OnLoadingRequested;

	/// <summary>Notifies listeners of a load request, warning if no SceneLoader is currently subscribed.</summary>
	public void RaiseEvent(GameSceneSO locationToLoad, bool showLoadingScreen = false, bool fadeScreen = false)
	{
		if (OnLoadingRequested != null)
		{
			OnLoadingRequested.Invoke(locationToLoad, showLoadingScreen, fadeScreen);
		}
		else
		{
			Debug.LogWarning("A Scene loading was requested, but nobody picked it up. Check why there is no SceneLoader already present, and make sure it's listening on this Load Event channel.");
		}
	}
}

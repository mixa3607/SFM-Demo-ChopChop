using UnityEngine;
using UnityEngine.Events;

/// <summary>Shows or hides the loading screen GameObject in response to a boolean event channel while enabled.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class LoadingInterfaceController : MonoBehaviour
{
	/// <summary>Root GameObject toggled active by the loading screen event.</summary>
	[SerializeField]
	private GameObject _loadingInterface;

	/// <summary>Event channel whose boolean payload is forwarded to the loading interface's active state.</summary>
	[SerializeField]
	private BoolEventChannelSO _toggleLoadingScreen;

	private void OnEnable()
	{
		_toggleLoadingScreen.OnEventRaised += ToggleLoadingScreen;
	}

	private void OnDisable()
	{
		_toggleLoadingScreen.OnEventRaised -= ToggleLoadingScreen;
	}

	private void ToggleLoadingScreen(bool state)
	{
		_loadingInterface.SetActive(state);
	}
}

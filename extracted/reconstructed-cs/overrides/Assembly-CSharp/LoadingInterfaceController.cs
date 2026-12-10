using UnityEngine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class LoadingInterfaceController : MonoBehaviour
{
	[SerializeField]
	private GameObject _loadingInterface;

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

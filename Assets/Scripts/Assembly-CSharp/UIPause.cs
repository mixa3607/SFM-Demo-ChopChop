using UnityEngine;
using UnityEngine.Events;

/// <summary>Pause-menu screen owned by UIManager that raises Resumed, SettingsScreenOpened, and BackToMainRequested events from its buttons and the menu-close input.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UIPause : MonoBehaviour
{
	[SerializeField]
	private InputReader _inputReader;

	/// <summary>Resume button; also becomes the default selection when the screen opens.</summary>
	[SerializeField]
	private UIGenericButton _resumeButton;

	[SerializeField]
	private UIGenericButton _settingsButton;

	/// <summary>Triggers BackToMainRequested so UIManager can show the back-to-menu confirmation popup.</summary>
	[SerializeField]
	private UIGenericButton _backToMenuButton;

	/// <summary>Raised with true while the pause screen is enabled and false when disabled, so listeners can track whether the menu is open.</summary>
	[SerializeField]
	private BoolEventChannelSO _onPauseOpened;

	public event UnityAction Resumed;

	public event UnityAction SettingsScreenOpened;

	public event UnityAction BackToMainRequested;

	private void OnEnable()
	{
		_onPauseOpened.RaiseEvent(true);
		_resumeButton.SetButton(isSelect: true);
		_inputReader.MenuCloseEvent += Resume;
		_resumeButton.Clicked += Resume;
		_settingsButton.Clicked += OpenSettingsScreen;
		_backToMenuButton.Clicked += BackToMainMenuConfirmation;
	}

	private void OnDisable()
	{
		_onPauseOpened.RaiseEvent(false);
		_inputReader.MenuCloseEvent -= Resume;
		_resumeButton.Clicked -= Resume;
		_settingsButton.Clicked -= OpenSettingsScreen;
		_backToMenuButton.Clicked -= BackToMainMenuConfirmation;
	}

	private void Resume()
	{
		Resumed();
	}

	private void OpenSettingsScreen()
	{
		SettingsScreenOpened();
	}

	private void BackToMainMenuConfirmation()
	{
		BackToMainRequested();
	}

	/// <summary>Raises Resumed directly, allowing external callers to close the pause screen through the same path as the resume button.</summary>
	public void CloseScreen()
	{
		Resumed();
	}
}

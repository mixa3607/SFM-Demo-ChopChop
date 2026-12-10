using UnityEngine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UIPause : MonoBehaviour
{
	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private UIGenericButton _resumeButton;

	[SerializeField]
	private UIGenericButton _settingsButton;

	[SerializeField]
	private UIGenericButton _backToMenuButton;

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

	public void CloseScreen()
	{
		Resumed();
	}
}

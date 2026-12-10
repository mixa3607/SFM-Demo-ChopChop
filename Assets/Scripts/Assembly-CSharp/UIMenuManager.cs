using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Owns the main menu panels and wires UIMainMenu button actions to settings, credits, confirmation popups, and the new/continue game event channels.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class UIMenuManager : MonoBehaviour
{
	[SerializeField]
	private UIPopup _popupPanel;

	[SerializeField]
	private UISettingsController _settingsPanel;

	[SerializeField]
	private UICredits _creditsPanel;

	[SerializeField]
	private UIMainMenu _mainMenuPanel;

	[SerializeField]
	private SaveSystem _saveSystem;

	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private VoidEventChannelSO _startNewGameEvent;

	[SerializeField]
	private VoidEventChannelSO _continueGameEvent;

	/// <summary>Cached result of the disk save check; drives Continue-button availability and whether starting a new game needs confirmation.</summary>
	private bool _hasSaveData;

	private IEnumerator Start()
	{
		_inputReader.EnableMenuInput();
		yield return new WaitForSeconds(0.4f);
		SetMenuScreen();
	}

	/// <summary>Loads save presence from disk and subscribes the main menu button callbacks to the popup, settings, and credits flows.</summary>
	private void SetMenuScreen()
	{
		_hasSaveData = _saveSystem.LoadSaveDataFromDisk();
		_mainMenuPanel.SetMenuScreen(_hasSaveData);
		_mainMenuPanel.ContinueButtonAction += _continueGameEvent.RaiseEvent;
		_mainMenuPanel.NewGameButtonAction += ButtonStartNewGameClicked;
		_mainMenuPanel.SettingsButtonAction += OpenSettingsScreen;
		_mainMenuPanel.CreditsButtonAction += OpenCreditsScreen;
		_mainMenuPanel.ExitButtonAction += ShowExitConfirmationPopup;
	}

	private void ButtonStartNewGameClicked()
	{
		if (_hasSaveData)
		{
			ShowStartNewGameConfirmationPopup();
			return;
		}
		_startNewGameEvent.RaiseEvent();
	}

	private void ConfirmStartNewGame()
	{
		_startNewGameEvent.RaiseEvent();
	}

	private void ShowStartNewGameConfirmationPopup()
	{
		_popupPanel.ConfirmationResponseAction += StartNewGamePopupResponse;
		_popupPanel.ClosePopupAction += HidePopup;
		_popupPanel.gameObject.SetActive(value: true);
		_popupPanel.SetPopup(PopupType.NewGame);
	}

	/// <summary>Resolves the New Game confirmation: raises the start event when confirmed, otherwise raises the continue event for the existing save.</summary>
	private void StartNewGamePopupResponse(bool startNewGameConfirmed)
	{
		_popupPanel.ConfirmationResponseAction -= StartNewGamePopupResponse;
		_popupPanel.ClosePopupAction -= HidePopup;
		_popupPanel.gameObject.SetActive(value: false);
		if (startNewGameConfirmed)
		{
			_startNewGameEvent.RaiseEvent();
		}
		else
		{
			_continueGameEvent.RaiseEvent();
		}
		_mainMenuPanel.SetMenuScreen(_hasSaveData);
	}

	private void HidePopup()
	{
		_popupPanel.ClosePopupAction -= HidePopup;
		_popupPanel.gameObject.SetActive(value: false);
		_mainMenuPanel.SetMenuScreen(_hasSaveData);
	}

	public void OpenSettingsScreen()
	{
		_settingsPanel.gameObject.SetActive(value: true);
		_settingsPanel.Closed += CloseSettingsScreen;
	}

	public void CloseSettingsScreen()
	{
		_settingsPanel.Closed -= CloseSettingsScreen;
		_settingsPanel.gameObject.SetActive(value: false);
		_mainMenuPanel.SetMenuScreen(_hasSaveData);
	}

	public void OpenCreditsScreen()
	{
		_creditsPanel.gameObject.SetActive(value: true);
		_creditsPanel.OnCloseCredits += CloseCreditsScreen;
	}

	public void CloseCreditsScreen()
	{
		_creditsPanel.OnCloseCredits -= CloseCreditsScreen;
		_creditsPanel.gameObject.SetActive(value: false);
		_mainMenuPanel.SetMenuScreen(_hasSaveData);
	}

	public void ShowExitConfirmationPopup()
	{
		_popupPanel.ConfirmationResponseAction += HideExitConfirmationPopup;
		_popupPanel.gameObject.SetActive(value: true);
		_popupPanel.SetPopup(PopupType.Quit);
	}

	/// <summary>Resolves the Quit confirmation, quitting the application when accepted and always restoring the main menu screen.</summary>
	private void HideExitConfirmationPopup(bool quitConfirmed)
	{
		_popupPanel.ConfirmationResponseAction -= HideExitConfirmationPopup;
		_popupPanel.gameObject.SetActive(value: false);
		if (quitConfirmed)
		{
			Application.Quit(0);
		}
		_mainMenuPanel.SetMenuScreen(_hasSaveData);
	}

	private void OnDestroy()
	{
		_popupPanel.ConfirmationResponseAction -= HideExitConfirmationPopup;
		_popupPanel.ConfirmationResponseAction -= StartNewGamePopupResponse;
	}
}

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Main menu panel whose button action delegates are wired by UIMenuManager to start/continue/settings/credits/exit flows.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class UIMainMenu : MonoBehaviour
{
	/// <summary>Continue button kept non-interactable until a save file exists.</summary>
	[SerializeField]
	private Button _continueButton;

	[SerializeField]
	private Button _NewGameButton;

	public UnityAction NewGameButtonAction;

	public UnityAction ContinueButtonAction;

	public UnityAction SettingsButtonAction;

	public UnityAction CreditsButtonAction;

	public UnityAction ExitButtonAction;

	/// <summary>Toggles the continue button on save availability and gives keyboard/controller focus to the default button.</summary>
	public void SetMenuScreen(bool hasSaveData)
	{
		_continueButton.interactable = hasSaveData;
		Button button = (hasSaveData ? _continueButton : _NewGameButton);
		button.Select();
	}

	public void NewGameButton()
	{
		NewGameButtonAction();
	}

	public void ContinueButton()
	{
		ContinueButtonAction();
	}

	public void SettingsButton()
	{
		SettingsButtonAction();
	}

	public void CreditsButton()
	{
		CreditsButtonAction();
	}

	public void ExitButton()
	{
		ExitButtonAction();
	}
}

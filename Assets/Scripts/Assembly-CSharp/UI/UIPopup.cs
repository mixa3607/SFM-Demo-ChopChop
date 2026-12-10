using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

/// <summary>Modal confirmation popup driven by UIManager; configures its title, description and buttons from the selected PopupType and reports the player's choice via ConfirmationResponseAction.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UIPopup : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _titleText;

	[SerializeField]
	private LocalizeStringEvent _descriptionText;

	[SerializeField]
	private Button _buttonClose;

	[SerializeField]
	private UIGenericButton _popupButton1;

	[SerializeField]
	private UIGenericButton _popupButton2;

	[SerializeField]
	private InputReader _inputReader;

	/// <summary>PopupType currently displayed, retained after SetPopup so the localization keys and button labels stay consistent.</summary>
	private PopupType _actualType;

	public event UnityAction<bool> ConfirmationResponseAction;

	public event UnityAction ClosePopupAction;

	private void OnDisable()
	{
		_popupButton2.Clicked -= CancelButtonClicked;
		_popupButton1.Clicked -= ConfirmButtonClicked;
		_inputReader.MenuCloseEvent -= ClosePopupButtonClicked;
	}

	/// <summary>Populates the localized title/description and button labels for the given PopupType, showing two buttons (with a close button when Cancel should also be available) and subscribing the click handlers.</summary>
	public void SetPopup(PopupType popupType)
	{
		_actualType = popupType;

		_titleText.StringReference.TableEntryReference = _actualType + "_Popup_Title";
		_descriptionText.StringReference.TableEntryReference = _actualType + "_Popup_Description";

		string confirmText = PopupButtonType.Confirm + "_" + _actualType;
		string cancelText = PopupButtonType.Cancel + "_" + _actualType;

		bool showCloseButton;
		switch (_actualType)
		{
		case PopupType.Quit:
			_popupButton1.SetButton(confirmText, isSelected: true);
			_popupButton2.SetButton(cancelText, isSelected: false);
			showCloseButton = false;
			break;
		case PopupType.NewGame:
		case PopupType.BackToMenu:
			_popupButton1.SetButton(confirmText, isSelected: true);
			_popupButton2.SetButton(cancelText, isSelected: false);
			showCloseButton = true;
			break;
		default:
			_popupButton1.gameObject.SetActive(value: true);
			_popupButton2.gameObject.SetActive(value: false);
			_popupButton1.Clicked += ConfirmButtonClicked;
			_buttonClose.gameObject.SetActive(value: false);
			return;
		}

		_popupButton1.gameObject.SetActive(value: true);
		_popupButton2.gameObject.SetActive(value: true);
		_popupButton2.Clicked += CancelButtonClicked;
		_popupButton1.Clicked += ConfirmButtonClicked;
		_buttonClose.gameObject.SetActive(showCloseButton);
		if (showCloseButton)
		{
			_inputReader.MenuCloseEvent += ClosePopupButtonClicked;
		}
	}

	/// <summary>Raised by InputReader.MenuCloseEvent or the close button to notify listeners through ClosePopupAction without a confirmation result.</summary>
	public void ClosePopupButtonClicked()
	{
		ClosePopupAction();
	}

	private void ConfirmButtonClicked()
	{
		ConfirmationResponseAction(true);
	}

	private void CancelButtonClicked()
	{
		ConfirmationResponseAction(false);
	}
}

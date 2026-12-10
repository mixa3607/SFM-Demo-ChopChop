using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

/// <summary>Inventory action button that shows an item's localized action label, sets its keyboard prompt, and forwards the input reader's inventory action event to the Clicked callback.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UIActionButton : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _buttonActionText;

	[SerializeField]
	private Button _buttonAction;

	/// <summary>Prompt widget updated to show the keyboard interaction key when the button is filled.</summary>
	[SerializeField]
	private UIButtonPrompt _buttonPromptSetter;

	[SerializeField]
	private InputReader _inputReader;

	public UnityAction Clicked;

	/// <summary>Tracks whether this button is currently subscribed to InputReader.InventoryActionButtonEvent to avoid duplicate or dangling subscriptions.</summary>
	private bool _hasEvent;

	/// <summary>Configures the button for the given item type, subscribing to the input action event only when the button is interactable.</summary>
	public void FillInventoryButton(ItemTypeSO itemType, bool isInteractable = true)
	{
		_buttonAction.interactable = isInteractable;
		_buttonActionText.StringReference = itemType.ActionName;
		_buttonPromptSetter.SetButtonPrompt(isKeyboard: true);

		if (!isInteractable)
		{
			if (_inputReader != null && _hasEvent)
			{
				_inputReader.InventoryActionButtonEvent -= ClickActionButton;
			}
		}
		else if (_inputReader != null)
		{
			_hasEvent = true;
			_inputReader.InventoryActionButtonEvent += ClickActionButton;
		}
	}

	/// <summary>Raised by the input reader's inventory action event and forwards it to the Clicked callback consumed by UIInventory.</summary>
	public void ClickActionButton()
	{
		Clicked();
	}

	/// <summary>Unsubscribes from the input reader's inventory action event so disabled buttons no longer fire Clicked.</summary>
	private void OnDisable()
	{
		if (_inputReader != null && _hasEvent)
		{
			_inputReader.InventoryActionButtonEvent -= ClickActionButton;
		}
	}
}

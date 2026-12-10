using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UIActionButton : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _buttonActionText;

	[SerializeField]
	private Button _buttonAction;

	[SerializeField]
	private UIButtonPrompt _buttonPromptSetter;

	[SerializeField]
	private InputReader _inputReader;

	public UnityAction Clicked;

	private bool _hasEvent;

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

	public void ClickActionButton()
	{
		Clicked();
	}

	private void OnDisable()
	{
		if (_inputReader != null && _hasEvent)
		{
			_inputReader.InventoryActionButtonEvent -= ClickActionButton;
		}
	}
}

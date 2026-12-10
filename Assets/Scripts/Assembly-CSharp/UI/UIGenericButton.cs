using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

/// <summary>Menu button wrapper that binds a localized label to a MultiInputButton and exposes a Clicked action that host screens subscribe to.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class UIGenericButton : MonoBehaviour
{
	/// <summary>Localized string event that renders the button's caption text.</summary>
	[SerializeField]
	private LocalizeStringEvent _buttonText;

	[SerializeField]
	private MultiInputButton _button;

	/// <summary>Invoked by Click; menus such as UIPause and UISettingsLanguageComponent attach their handlers here.</summary>
	public UnityAction Clicked;

	/// <summary>Tracks whether this button was configured as the menu's default selection so OnDisable can reset it.</summary>
	private bool _isDefaultSelection;

	private void OnDisable()
	{
		_button.IsSelected = false;
		_isDefaultSelection = false;
	}

	/// <summary>Marks this button as the default selection and, if selected, asks the selection handler to highlight it without creating a click.</summary>
	public void SetButton(bool isSelect)
	{
		_isDefaultSelection = isSelect;
		if (isSelect)
		{
			_button.UpdateSelected();
		}
	}

	/// <summary>Assigns a localized caption and optionally selects the button, as used by popup confirmation/cancel buttons.</summary>
	public void SetButton(LocalizedString localizedString, bool isSelected)
	{
		_buttonText.StringReference = localizedString;
		if (isSelected)
		{
			_button.Select();
		}
	}

	/// <summary>Assigns a raw localization table entry reference (e.g. "Confirm_Quit") and optionally selects the button.</summary>
	public void SetButton(string tableEntryReference, bool isSelected)
	{
		LocalizedString stringReference = _buttonText.StringReference;
		stringReference.TableEntryReference = tableEntryReference;
		if (isSelected)
		{
			_button.Select();
		}
	}

	private void SelectButton()
	{
		_button.Select();
	}

	/// <summary>Fires the Clicked action; intended to be bound to the Button's onClick event.</summary>
	public void Click()
	{
		Clicked();
	}
}

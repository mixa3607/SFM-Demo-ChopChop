using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class UIGenericButton : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _buttonText;

	[SerializeField]
	private MultiInputButton _button;

	public UnityAction Clicked;

	private bool _isDefaultSelection;

	private void OnDisable()
	{
		_button.IsSelected = false;
		_isDefaultSelection = false;
	}

	public void SetButton(bool isSelect)
	{
		_isDefaultSelection = isSelect;
		if (isSelect)
		{
			_button.UpdateSelected();
		}
	}

	public void SetButton(LocalizedString localizedString, bool isSelected)
	{
		_buttonText.StringReference = localizedString;
		if (isSelected)
		{
			_button.Select();
		}
	}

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

	public void Click()
	{
		Clicked();
	}
}

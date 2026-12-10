using UnityEngine;
using UnityEngine.Localization.Components;

/// <summary>UI row that displays a single dialogue Choice and raises it on the shared DialogueChoiceChannelSO when its button is clicked.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class UIDialogueChoiceFiller : MonoBehaviour
{
	/// <summary>Localized label bound to the displayed choice's Response text.</summary>
	[SerializeField]
	private LocalizeStringEvent _choiceText;

	/// <summary>Button whose interactable and selection state reflect this row's current choice.</summary>
	[SerializeField]
	private MultiInputButton _actionButton;

	/// <summary>Shared channel that receives the chosen Choice when this row is clicked.</summary>
	[SerializeField]
	private DialogueChoiceChannelSO _onChoiceMade;

	private Choice _currentChoice;

	/// <summary>Binds the row to the given Choice, enables its button, and highlights it when isSelected marks it as the initial selection.</summary>
	public void FillChoice(Choice choiceToFill, bool isSelected)
	{
		_currentChoice = choiceToFill;
		_choiceText.StringReference = choiceToFill.Response;
		_actionButton.interactable = true;
		if (isSelected)
		{
			_actionButton.UpdateSelected();
		}
	}

	/// <summary>Raises the currently bound Choice on the choice channel, if any listener is registered.</summary>
	public void ButtonClicked()
	{
		DialogueChoiceChannelSO onChoiceMade = _onChoiceMade;
		if (onChoiceMade.OnEventRaised != null)
		{
			onChoiceMade.OnEventRaised(_currentChoice);
		}
	}
}

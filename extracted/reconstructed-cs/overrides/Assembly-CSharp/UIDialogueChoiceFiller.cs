using UnityEngine;
using UnityEngine.Localization.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class UIDialogueChoiceFiller : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _choiceText;

	[SerializeField]
	private MultiInputButton _actionButton;

	[SerializeField]
	private DialogueChoiceChannelSO _onChoiceMade;

	private Choice _currentChoice;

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

	public void ButtonClicked()
	{
		DialogueChoiceChannelSO onChoiceMade = _onChoiceMade;
		if (onChoiceMade.OnEventRaised != null)
		{
			onChoiceMade.OnEventRaised(_currentChoice);
		}
	}
}

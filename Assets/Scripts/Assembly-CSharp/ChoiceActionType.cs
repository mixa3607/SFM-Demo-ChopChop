/// <summary>Action a dialogue choice resolves to in DialogueManager, selecting which event channel fires and whether the dialogue advances.</summary>
public enum ChoiceActionType
{
	/// <summary>Ends the dialogue when the choice has no next dialogue; otherwise continues to it.</summary>
	DoNothing,
	/// <summary>Raises the continue-with-step event before advancing to the next dialogue.</summary>
	ContinueWithStep,
	/// <summary>Raises the winning-choice event and stops the dialogue without advancing.</summary>
	WinningChoice,
	/// <summary>Raises the losing-choice event and stops the dialogue without advancing.</summary>
	LosingChoice,
	/// <summary>Raises the incomplete-dialogue event before advancing to the next dialogue.</summary>
	IncompleteStep
}

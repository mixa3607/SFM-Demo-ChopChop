/// <summary>Quest step objective kind consumed by QuestManagerSO when validating the current step.</summary>
public enum StepType
{
	Dialogue,
	/// <summary>Player must hand the step's item over; QuestManagerSO raises the give-item event.</summary>
	GiveItem,
	/// <summary>Step completes only if the player's inventory already contains the step's item.</summary>
	CheckItem
}

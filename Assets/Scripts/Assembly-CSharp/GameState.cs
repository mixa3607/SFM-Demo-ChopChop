/// <summary>Mutually exclusive gameplay modes tracked by GameStateSO, which raises the combat-state event whenever Combat is entered or left.</summary>
public enum GameState
{
	/// <summary>Normal exploration mode that allows movement, interaction, and opening the inventory or cooking screen.</summary>
	Gameplay,
	Pause,
	Inventory,
	Dialogue,
	Cutscene,
	LocationTransition,
	/// <summary>Set automatically by GameStateSO while at least one alert enemy is registered.</summary>
	Combat
}

/// <summary>Selects which critter proximity zone a PlayerIsInZone state condition checks.</summary>
public enum ZoneType
{
	/// <summary>Corresponds to Critter.isPlayerInAlertZone, the wider awareness zone.</summary>
	Alert,
	/// <summary>Corresponds to Critter.isPlayerInAttackZone, the closer engagement zone.</summary>
	Attack
}

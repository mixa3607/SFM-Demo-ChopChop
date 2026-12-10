using System;
using UOP1.StateMachine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class PlayerIsInZone : Condition
{
	private Critter _critter;

	public override void Awake(StateMachine stateMachine)
	{
		_critter = stateMachine.GetComponent<Critter>();
	}

	protected override bool Statement()
	{
		if (_critter == null)
		{
			return false;
		}
		if (OriginSO is PlayerIsInZoneSO playerIsInZoneSO)
		{
			if (playerIsInZoneSO.zone == ZoneType.Alert)
			{
				return _critter.isPlayerInAlertZone;
			}
			if (playerIsInZoneSO.zone == ZoneType.Attack)
			{
				return _critter.isPlayerInAttackZone;
			}
			return false;
		}
		throw new InvalidCastException();
	}
}

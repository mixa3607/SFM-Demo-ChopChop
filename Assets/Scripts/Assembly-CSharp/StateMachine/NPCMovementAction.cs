/// <summary>Strategy base class for NPC locomotion; NPCMoveToNextDestination creates a RoamingMovementAction or PathwayMovementAction and forwards state-machine callbacks to it.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public abstract class NPCMovementAction
{
	public abstract void OnUpdate();

	/// <summary>Called by NPCMoveToNextDestination when the NPC enters the movement state, so the strategy can set speed and destination.</summary>
	public abstract void OnStateEnter();

	/// <summary>Called by NPCMoveToNextDestination when the NPC leaves the movement state, allowing the strategy to release agent control.</summary>
	public abstract void OnStateExit();
}

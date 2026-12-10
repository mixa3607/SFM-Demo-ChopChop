using UOP1.StateMachine;

/// <summary>State-machine condition that is true while the NPC owned by the state machine is in NPCState.Walk.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class IsNPCWalkingCondition : Condition
{
	private NPC _npcScript;

	/// <summary>Caches the NPC component from the state machine so Statement can query its current state.</summary>
	public override void Awake(StateMachine stateMachine)
	{
		NPC component = stateMachine.GetComponent<NPC>();
		_npcScript = component;
	}

	/// <summary>Returns true only when the cached NPC's npcState equals NPCState.Walk.</summary>
	protected override bool Statement()
	{
		NPC npcScript = _npcScript;
		return npcScript.npcState == NPCState.Walk;
	}
}

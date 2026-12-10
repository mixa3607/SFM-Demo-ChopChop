using UOP1.StateMachine;

/// <summary>State-machine condition that is true while the owning NPC's state is Idle, created by IsNPCIdleSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class IsNPCIdleCondition : Condition
{
	private NPC _npcScript;

	public override void Awake(StateMachine stateMachine)
	{
		_npcScript = stateMachine.GetComponent<NPC>();
	}

	/// <summary>Returns true only when the NPC attached to the state machine is in NPCState.Idle.</summary>
	protected override bool Statement()
	{
		return _npcScript.npcState == NPCState.Idle;
	}
}

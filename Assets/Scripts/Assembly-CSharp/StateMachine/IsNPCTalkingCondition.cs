using UOP1.StateMachine;

/// <summary>State machine condition that is true while the owning NPC is in the Talk state, created via IsNPCTalkingSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class IsNPCTalkingCondition : Condition
{
	/// <summary>NPC resolved once from the state machine's GameObject and queried each Statement evaluation.</summary>
	private NPC _npcScript;

	public override void Awake(StateMachine stateMachine)
	{
		NPC component = stateMachine.GetComponent<NPC>();
		_npcScript = component;
	}

	/// <summary>Returns true while the cached NPC's state is NPCState.Talk.</summary>
	protected override bool Statement()
	{
		NPC npcScript = _npcScript;
		return npcScript.npcState == NPCState.Talk;
	}
}

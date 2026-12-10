using UOP1.StateMachine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class IsNPCTalkingCondition : Condition
{
	private NPC _npcScript;

	public override void Awake(StateMachine stateMachine)
	{
		NPC component = stateMachine.GetComponent<NPC>();
		_npcScript = component;
	}

	protected override bool Statement()
	{
		NPC npcScript = _npcScript;
		return npcScript.npcState == NPCState.Talk;
	}
}

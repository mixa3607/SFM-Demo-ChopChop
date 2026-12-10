using UOP1.StateMachine;

/// <summary>State-machine condition that is true while the actor's StepController reports an active dialogue.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class IsNPCDialogueCondition : Condition
{
	private StepController _stepControllerScript;

	public override void Awake(StateMachine stateMachine)
	{
		_stepControllerScript = stateMachine.GetComponent<StepController>();
	}

	/// <summary>Returns true when StepController.isInDialogue is set, entered or exited via a dialogue event.</summary>
	protected override bool Statement()
	{
		return _stepControllerScript.isInDialogue;
	}
}

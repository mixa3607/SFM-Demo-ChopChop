using UOP1.StateMachine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class IsPickingUpCondition : Condition
{
	private InteractionManager _interactScript;

	public override void Awake(StateMachine stateMachine)
	{
		InteractionManager component = stateMachine.GetComponent<InteractionManager>();
		_interactScript = component;
	}

	protected override bool Statement()
	{
		InteractionManager interactScript = _interactScript;
		if (interactScript.currentInteractionType != InteractionType.PickUp)
		{
			return false;
		}
		interactScript.currentInteractionType = InteractionType.None;
		return true;
	}
}

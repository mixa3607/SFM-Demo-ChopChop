using UOP1.StateMachine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class ClearInputCache_OnEnter : StateAction
{
	private Protagonist _protagonist;

	private InteractionManager _interactionManager;

	public override void Awake(StateMachine stateMachine)
	{
		Protagonist component = stateMachine.GetComponent<Protagonist>();
		_protagonist = component;
		InteractionManager componentInChildren = stateMachine.GetComponentInChildren<InteractionManager>();
		_interactionManager = componentInChildren;
	}

	public override void OnUpdate()
	{
	}

	public override void OnStateEnter()
	{
		Protagonist protagonist = _protagonist;
		protagonist.jumpInput = false;
		InteractionManager interactionManager = _interactionManager;
		interactionManager.currentInteractionType = InteractionType.None;
	}
}

using UOP1.StateMachine;

/// <summary>State-machine condition that fires once when the InteractionManager's current interaction is PickUp, consuming it by resetting the type to None.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class IsPickingUpCondition : Condition
{
	/// <summary>InteractionManager cached from the state machine in Awake.</summary>
	private InteractionManager _interactScript;

	public override void Awake(StateMachine stateMachine)
	{
		InteractionManager component = stateMachine.GetComponent<InteractionManager>();
		_interactScript = component;
	}

	/// <summary>Returns true for a pending PickUp interaction and clears currentInteractionType to None so the pick-up is handled only once.</summary>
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

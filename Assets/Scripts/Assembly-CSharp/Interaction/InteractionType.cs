/// <summary>Classifies the kind of interaction available from a trigger, derived from object tags in InteractionManager and forwarded to the interaction UI event channel.</summary>
public enum InteractionType
{
	/// <summary>Sentinel meaning no interactable is present; used to hide the interaction prompt.</summary>
	None,
	/// <summary>Assigned to objects tagged "Pickable" and resolved by the collect flow that grants the item and destroys the object.</summary>
	PickUp,
	/// <summary>Assigned to objects tagged "CookingPot"; triggers cooking start and switches input to menu mode.</summary>
	Cook,
	/// <summary>Assigned to objects tagged "NPC"; starts dialogue with the target's StepController and switches input to dialogue mode.</summary>
	Talk
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

/// <summary>Tracks trigger-based interactable objects, resolves their InteractionType, and drives pick-up, cooking, and dialogue interactions through event channels.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class InteractionManager : MonoBehaviour
{
	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private ItemEventChannelSO _onObjectPickUp;

	[SerializeField]
	private VoidEventChannelSO _onCookingStart;

	[SerializeField]
	private DialogueActorChannelSO _startTalking;

	[SerializeField]
	private InteractionUIEventChannelSO _toggleInteractionUI;

	[SerializeField]
	private VoidEventChannelSO _onInteractionEnded;

	[SerializeField]
	private PlayableDirectorChannelSO _onCutsceneStart;

	/// <summary>Type of the interaction most recently started, used to decide whether to re-show the interaction UI when it ends.</summary>
	[ReadOnly]
	public InteractionType currentInteractionType;

	private LinkedList<Interaction> _potentialInteractions;

	private void OnEnable()
	{
		_inputReader.InteractEvent += OnInteractionButtonPress;
		_onInteractionEnded.OnEventRaised += OnInteractionEnd;
		_onCutsceneStart.OnEventRaised += ResetPotentialInteractions;
	}

	private void OnDisable()
	{
		_inputReader.InteractEvent -= OnInteractionButtonPress;
		_onInteractionEnded.OnEventRaised -= OnInteractionEnd;
		_onCutsceneStart.OnEventRaised -= ResetPotentialInteractions;
	}

	private void Collect()
	{
		GameObject interactableObject = _potentialInteractions.First.Value.interactableObject;
		_potentialInteractions.RemoveFirst();
		if (_onObjectPickUp != null)
		{
			CollectableItem collectableItem = interactableObject.GetComponent<CollectableItem>();
			_onObjectPickUp.OnEventRaised?.Invoke(collectableItem.GetItem());
		}
		Destroy(interactableObject);
		_toggleInteractionUI.OnEventRaised?.Invoke(false, InteractionType.None);
	}

	private void OnInteractionButtonPress()
	{
		if (_potentialInteractions.Count == 0)
		{
			return;
		}

		Interaction interaction = _potentialInteractions.First.Value;
		currentInteractionType = interaction.type;

		if (interaction.type == InteractionType.Cook)
		{
			if (_onCookingStart != null)
			{
				_onCookingStart.OnEventRaised?.Invoke();
				_inputReader.EnableMenuInput();
			}
		}
		else if (interaction.type == InteractionType.Talk)
		{
			if (_startTalking != null)
			{
				interaction.interactableObject.GetComponent<StepController>().InteractWithCharacter();
				_inputReader.EnableDialogueInput();
			}
		}
	}

	/// <summary>Adds or removes the given object from the potential interaction list as it enters or leaves a trigger.</summary>
	public void OnTriggerChangeDetected(bool entered, GameObject interactableObject)
	{
		if (entered)
		{
			AddPotentialInteraction(interactableObject);
		}
		else
		{
			RemovePotentialInteraction(interactableObject);
		}
	}

	/// <summary>Derives the interaction type from the object's tag (Pickable, CookingPot, NPC) and queues it for the highest-priority first interaction.</summary>
	private void AddPotentialInteraction(GameObject interactableObject)
	{
		Interaction interaction = new Interaction(InteractionType.None, interactableObject);
		if (interactableObject.CompareTag("Pickable"))
		{
			interaction.type = InteractionType.PickUp;
		}
		else if (interactableObject.CompareTag("CookingPot"))
		{
			interaction.type = InteractionType.Cook;
		}
		else if (interactableObject.CompareTag("NPC"))
		{
			interaction.type = InteractionType.Talk;
		}

		if (interaction.type != InteractionType.None)
		{
			_potentialInteractions.AddFirst(interaction);
			RequestUpdateUI(true);
		}
	}

	/// <summary>Removes the object's interaction and refreshes the interaction UI for the remaining potential interactions.</summary>
	private void RemovePotentialInteraction(GameObject interactableObject)
	{
		foreach (Interaction interaction in _potentialInteractions)
		{
			if (interaction.interactableObject == interactableObject)
			{
				_potentialInteractions.Remove(interaction);
				break;
			}
		}

		RequestUpdateUI(_potentialInteractions.Count > 0);
	}

	private void RequestUpdateUI(bool visible)
	{
		if (visible)
		{
			Interaction interaction = _potentialInteractions.First.Value;
			_toggleInteractionUI.OnEventRaised?.Invoke(true, interaction.type);
		}
		else
		{
			_toggleInteractionUI.OnEventRaised?.Invoke(false, InteractionType.None);
		}
	}

	private void OnInteractionEnd()
	{
		if (currentInteractionType == InteractionType.Cook || currentInteractionType == InteractionType.Talk)
		{
			RequestUpdateUI(true);
		}

		_inputReader.EnableGameplayInput();
	}

	private void ResetPotentialInteractions(PlayableDirector _playableDirector)
	{
		_potentialInteractions.Clear();
		RequestUpdateUI(_potentialInteractions.Count > 0);
	}

	public InteractionManager()
	{
		_potentialInteractions = new LinkedList<Interaction>();
	}
}

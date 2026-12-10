using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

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

	public void OnTriggerChangeDetected(bool entered, GameObject obj)
	{
		if (entered)
		{
			AddPotentialInteraction(obj);
		}
		else
		{
			RemovePotentialInteraction(obj);
		}
	}

	private void AddPotentialInteraction(GameObject obj)
	{
		Interaction interaction = new Interaction(InteractionType.None, obj);
		if (obj.CompareTag("Pickable"))
		{
			interaction.type = InteractionType.PickUp;
		}
		else if (obj.CompareTag("CookingPot"))
		{
			interaction.type = InteractionType.Cook;
		}
		else if (obj.CompareTag("NPC"))
		{
			interaction.type = InteractionType.Talk;
		}

		if (interaction.type != InteractionType.None)
		{
			_potentialInteractions.AddFirst(interaction);
			RequestUpdateUI(true);
		}
	}

	private void RemovePotentialInteraction(GameObject obj)
	{
		foreach (Interaction interaction in _potentialInteractions)
		{
			if (interaction.interactableObject == obj)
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

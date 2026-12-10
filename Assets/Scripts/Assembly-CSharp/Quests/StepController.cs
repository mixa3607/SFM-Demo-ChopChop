using UnityEngine;
using UnityEngine.Events;

/// <summary>Per-NPC dialogue controller that selects quest or fallback dialogue, drives the dialogue start/end channels, and toggles the NPC Talk/Idle states while a conversation is active.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class StepController : MonoBehaviour
{
	[SerializeField]
	private ActorSO _actor;

	[SerializeField]
	private DialogueDataSO _defaultDialogue;

	[SerializeField]
	private QuestManagerSO _questData;

	[SerializeField]
	private GameStateSO _gameStateManager;

	[SerializeField]
	private VoidEventChannelSO _winDialogueEvent;

	[SerializeField]
	private VoidEventChannelSO _loseDialogueEvent;

	/// <summary>Int channel raised with the dialogue type to terminate the current conversation and re-enable NPC dialogue states.</summary>
	[SerializeField]
	private IntEventChannelSO _endDialogueEvent;

	/// <summary>Channel raised with the chosen DialogueDataSO when a conversation begins.</summary>
	public DialogueDataChannelSO _startDialogueEvent;

	/// <summary>Optional dialogue camera shot, detached from its parent and hidden at Start, then enabled only during a conversation.</summary>
	public GameObject dialogueShot;

	private DialogueDataSO _currentDialogue;

	/// <summary>True while a conversation is active; polled by IsNPCDialogueCondition to gate the NPC state machine.</summary>
	public bool isInDialogue;

	private void Start()
	{
		if ((bool)dialogueShot)
		{
			dialogueShot.transform.parent = null;
			dialogueShot.SetActive(value: false);
		}
	}

	private void PlayDefaultDialogue()
	{
		if ((bool)_defaultDialogue)
		{
			_currentDialogue = _defaultDialogue;
			StartDialogue();
		}
	}

	/// <summary>Called by InteractionManager on a talk interaction; asks the quest manager for dialogue when in Gameplay and falls back to the default dialogue.</summary>
	public void InteractWithCharacter()
	{
		if (_gameStateManager.CurrentGameState != GameState.Gameplay)
		{
			return;
		}
		DialogueDataSO dialogueDataSO = _questData.InteractWithCharacter(_actor, isCheckValidity: false, isValid: false);
		if ((bool)dialogueDataSO)
		{
			_currentDialogue = dialogueDataSO;
		}
		else
		{
			if (!(bool)_defaultDialogue)
			{
				return;
			}
			_currentDialogue = _defaultDialogue;
		}
		StartDialogue();
	}

	private void StartDialogue()
	{
		if (_startDialogueEvent.OnEventRaised != null)
		{
			_startDialogueEvent.OnEventRaised(_currentDialogue);
		}
		_endDialogueEvent.OnEventRaised += EndDialogue;
		NPC component = base.gameObject.GetComponent<NPC>();
		if (component.talkingTo != null)
		{
			GameObject[] talkingTo = component.talkingTo;
			foreach (GameObject gameObject in talkingTo)
			{
				gameObject.GetComponent<NPC>().npcState = NPCState.Idle;
			}
		}
		_winDialogueEvent.OnEventRaised += PlayWinDialogue;
		_loseDialogueEvent.OnEventRaised += PlayLoseDialogue;
		isInDialogue = true;
		if ((bool)dialogueShot)
		{
			dialogueShot.SetActive(value: true);
		}
	}

	private void EndDialogue(int dialogueType)
	{
		_endDialogueEvent.OnEventRaised -= EndDialogue;
		_winDialogueEvent.OnEventRaised -= PlayWinDialogue;
		_loseDialogueEvent.OnEventRaised -= PlayLoseDialogue;
		NPC component = GetComponent<NPC>();
		if (component.talkingTo != null)
		{
			GameObject[] talkingTo = component.talkingTo;
			foreach (GameObject gameObject in talkingTo)
			{
				gameObject.GetComponent<NPC>().npcState = NPCState.Talk;
			}
		}
		isInDialogue = false;
		if ((bool)dialogueShot)
		{
			dialogueShot.SetActive(value: false);
		}
	}

	/// <summary>Lose-dialogue outcome handler that re-queries the quest manager with validity checking and restarts dialogue if one is returned.</summary>
	private void PlayLoseDialogue()
	{
		if (!(bool)_questData)
		{
			return;
		}
		DialogueDataSO dialogueDataSO = _questData.InteractWithCharacter(_actor, isCheckValidity: true, isValid: false);
		if ((bool)dialogueDataSO)
		{
			_currentDialogue = dialogueDataSO;
			StartDialogue();
		}
	}

	/// <summary>Win-dialogue outcome handler that re-queries the quest manager with validity checking and restarts dialogue if one is returned.</summary>
	private void PlayWinDialogue()
	{
		if (!(bool)_questData)
		{
			return;
		}
		DialogueDataSO dialogueDataSO = _questData.InteractWithCharacter(_actor, isCheckValidity: true, isValid: true);
		if ((bool)dialogueDataSO)
		{
			_currentDialogue = dialogueDataSO;
			StartDialogue();
		}
	}

	private void StopConversation()
	{
		NPC component = base.gameObject.GetComponent<NPC>();
		if (component.talkingTo == null)
		{
			return;
		}
		GameObject[] talkingTo = component.talkingTo;
		foreach (GameObject gameObject in talkingTo)
		{
			gameObject.GetComponent<NPC>().npcState = NPCState.Idle;
		}
	}

	private void ResumeConversation()
	{
		NPC component = GetComponent<NPC>();
		if (component.talkingTo == null)
		{
			return;
		}
		GameObject[] talkingTo = component.talkingTo;
		foreach (GameObject gameObject in talkingTo)
		{
			gameObject.GetComponent<NPC>().npcState = NPCState.Talk;
		}
	}
}

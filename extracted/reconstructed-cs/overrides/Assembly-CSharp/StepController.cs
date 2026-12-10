using UnityEngine;
using UnityEngine.Events;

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

	[SerializeField]
	private IntEventChannelSO _endDialogueEvent;

	public DialogueDataChannelSO _startDialogueEvent;

	public GameObject dialogueShot;

	private DialogueDataSO _currentDialogue;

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

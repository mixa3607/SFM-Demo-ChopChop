using System.Collections.Generic;
using UnityEngine;

/// <summary>ScriptableObject that advances the ordered questlines/quests/steps, raising dialogue, cutscene and reward events and persisting progress via SaveSystem.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class QuestManagerSO : ScriptableObject
{
	/// <summary>Ordered chain of questlines; the first questline not yet done becomes the active one.</summary>
	[SerializeField]
	private List<QuestlineSO> _questlines;

	[SerializeField]
	private InventorySO _inventory;

	/// <summary>Item assigned to the current step when the player makes the winning dialogue choice.</summary>
	[SerializeField]
	private ItemSO _winningItem;

	/// <summary>Item assigned to the current step when the player makes the losing dialogue choice.</summary>
	[SerializeField]
	private ItemSO _losingItem;

	[SerializeField]
	private VoidEventChannelSO _continueWithStepEvent;

	[SerializeField]
	private IntEventChannelSO _endDialogueEvent;

	[SerializeField]
	private VoidEventChannelSO _makeWinningChoiceEvent;

	[SerializeField]
	private VoidEventChannelSO _makeLosingChoiceEvent;

	[SerializeField]
	private VoidEventChannelSO _playCompletionDialogueEvent;

	[SerializeField]
	private VoidEventChannelSO _playIncompleteDialogueEvent;

	[SerializeField]
	private VoidEventChannelSO _startWinningCutscene;

	[SerializeField]
	private VoidEventChannelSO _startLosingCutscene;

	[SerializeField]
	private ItemEventChannelSO _giveItemEvent;

	[SerializeField]
	private ItemStackEventChannelSO _rewardItemEvent;

	[SerializeField]
	private SaveSystem saveSystem;

	private QuestSO _currentQuest;

	private QuestlineSO _currentQuestline;

	private StepSO _currentStep;

	private int _currentQuestIndex;

	private int _currentQuestlineIndex;

	private int _currentStepIndex;

	public void OnDisable()
	{
		_continueWithStepEvent.OnEventRaised -= CheckStepValidity;
		_endDialogueEvent.OnEventRaised -= EndDialogue;
		_makeWinningChoiceEvent.OnEventRaised -= MakeWinningChoice;
		_makeLosingChoiceEvent.OnEventRaised -= MakeLosingChoice;
	}

	public void StartGame()
	{
		_continueWithStepEvent.OnEventRaised += CheckStepValidity;
		_endDialogueEvent.OnEventRaised += EndDialogue;
		_makeWinningChoiceEvent.OnEventRaised += MakeWinningChoice;
		_makeLosingChoiceEvent.OnEventRaised += MakeLosingChoice;
		StartQuestline();
	}

	private void StartQuestline()
	{
		if (_questlines == null)
		{
			return;
		}
		if (_questlines.FindIndex(questline => !questline.IsDone) == -1)
		{
			return;
		}
		_currentQuestlineIndex = _questlines.FindIndex(0, _questlines.Count, questline => !questline.IsDone);
		if (_currentQuestlineIndex >= 0)
		{
			_currentQuestline = _questlines.Find(questline => !questline.IsDone);
		}
	}

	private bool HasStep(ActorSO actorToCheckWith)
	{
		if (_currentStep == null)
		{
			return false;
		}
		return _currentStep.Actor == actorToCheckWith;
	}

	private bool CheckQuestlineForQuestWithActor(ActorSO actorToCheckWith)
	{
		if (_currentQuest != null)
		{
			return false;
		}
		if (_currentQuestline == null)
		{
			return false;
		}
		return _currentQuestline.Quests.FindIndex(quest => !quest.IsDone && quest.Steps != null && quest.Steps[0].Actor == actorToCheckWith) != -1;
	}

	public DialogueDataSO InteractWithCharacter(ActorSO actor, bool isCheckValidity, bool isValid)
	{
		if (_currentQuest == null && CheckQuestlineForQuestWithActor(actor))
		{
			StartQuest(actor);
		}
		if (!HasStep(actor))
		{
			return null;
		}
		StepSO step = _currentStep;
		if (!isCheckValidity)
		{
			return step.DialogueBeforeStep;
		}
		if (!isValid)
		{
			return step.IncompleteDialogue;
		}
		return step.CompleteDialogue;
	}

	private void StartQuest(ActorSO actorToCheckWith)
	{
		if (_currentQuest != null)
		{
			return;
		}
		if (_currentQuestline == null)
		{
			return;
		}
		int questIndex = _currentQuestline.Quests.FindIndex(0, _currentQuestline.Quests.Count, quest => !quest.IsDone && quest.Steps != null && quest.Steps[0].Actor == actorToCheckWith);
		_currentQuestIndex = questIndex;
		List<QuestSO> quests = _currentQuestline.Quests;
		if (questIndex >= 0 && questIndex < quests.Count)
		{
			_currentQuest = quests[questIndex];
			_currentStepIndex = 0;
			List<StepSO> steps = _currentQuest.Steps;
			_currentStepIndex = steps.FindIndex(0, steps.Count, step => !step.IsDone);
			if (_currentStepIndex >= 0)
			{
				StartStep();
			}
		}
	}

	private void MakeWinningChoice()
	{
		_currentStep.Item = _winningItem;
		_currentStep.EndStepEvent = _startWinningCutscene;
		CheckStepValidity();
	}

	private void MakeLosingChoice()
	{
		_currentStep.Item = _losingItem;
		_currentStep.EndStepEvent = _startLosingCutscene;
		CheckStepValidity();
	}

	private void StartStep()
	{
		List<StepSO> steps = _currentQuest.Steps;
		if (steps != null && _currentStepIndex < steps.Count)
		{
			_currentStep = steps[_currentStepIndex];
		}
	}

	private void CheckStepValidity()
	{
		if (_currentStep == null)
		{
			return;
		}
		StepSO step = _currentStep;
		switch (step.Type)
		{
		case StepType.Dialogue:
			if (step.CompleteDialogue == null)
			{
				EndStep();
				return;
			}
			_playCompletionDialogueEvent.OnEventRaised?.Invoke();
			break;
		case StepType.GiveItem:
			if (_inventory.Contains(step.Item))
			{
				_giveItemEvent.RaiseEvent(_currentStep.Item);
				_playCompletionDialogueEvent.OnEventRaised?.Invoke();
			}
			else
			{
				_playIncompleteDialogueEvent.OnEventRaised?.Invoke();
			}
			break;
		case StepType.CheckItem:
			if (_inventory.Contains(step.Item))
			{
				_playCompletionDialogueEvent.OnEventRaised?.Invoke();
			}
			else
			{
				_playIncompleteDialogueEvent.OnEventRaised?.Invoke();
			}
			break;
		}
	}

	private void EndDialogue(int dialogueType)
	{
		if (dialogueType == 0)
		{
			CheckStepValidity();
			return;
		}
		if (dialogueType == 1)
		{
			StepSO step = _currentStep;
			if (step.HasReward && step.RewardItem != null)
			{
				ItemStack stack = new ItemStack(_currentStep.RewardItem, _currentStep.RewardItemCount);
				_rewardItemEvent.OnEventRaised?.Invoke(stack);
			}
			EndStep();
		}
	}

	private void EndStep()
	{
		_currentStep = null;
		if (_currentQuest == null)
		{
			return;
		}
		List<StepSO> steps = _currentQuest.Steps;
		if (_currentStepIndex >= steps.Count)
		{
			return;
		}
		StepSO step = steps[_currentStepIndex];
		if (step.EndStepEvent != null)
		{
			step.EndStepEvent.OnEventRaised?.Invoke();
		}
		step.IsDone = true;
		saveSystem.SaveDataToDisk();
		int nextStepIndex = _currentStepIndex + 1;
		if (_currentQuest.Steps.Count > nextStepIndex)
		{
			_currentStepIndex = nextStepIndex;
			StartStep();
		}
		else
		{
			EndQuest();
		}
	}

	private void EndQuest()
	{
		if (_currentQuest != null)
		{
			QuestSO currentQuest = _currentQuest;
			VoidEventChannelSO endQuestEvent = currentQuest.EndQuestEvent;
			currentQuest.IsDone = true;
			if (endQuestEvent != null)
			{
				endQuestEvent.OnEventRaised?.Invoke();
			}
			saveSystem.SaveDataToDisk();
		}
		_currentQuest = null;
		_currentQuestIndex = -1;
		if (_currentQuestline != null && _currentQuestline.Quests.FindIndex(quest => !quest.IsDone) == -1)
		{
			EndQuestline();
		}
	}

	private void EndQuestline()
	{
		if (_questlines == null)
		{
			return;
		}
		if (_currentQuestline != null)
		{
			QuestlineSO currentQuestline = _currentQuestline;
			VoidEventChannelSO endQuestlineEvent = currentQuestline.EndQuestlineEvent;
			if (endQuestlineEvent != null)
			{
				endQuestlineEvent.OnEventRaised?.Invoke();
			}
			currentQuestline.IsDone = true;
			saveSystem.SaveDataToDisk();
		}
		if (_questlines.FindIndex(questline => questline.IsDone) != -1)
		{
			StartQuestline();
		}
	}

	public List<string> GetFinishedQuestlineItemsGUIds()
	{
		List<string> guids = new List<string>();
		foreach (QuestlineSO questline in _questlines)
		{
			if (questline.IsDone)
			{
				guids.Add(questline.Guid);
			}
			foreach (QuestSO quest in questline.Quests)
			{
				if (quest.IsDone)
				{
					guids.Add(quest.Guid);
				}
				foreach (StepSO step in quest.Steps)
				{
					if (step.IsDone)
					{
						guids.Add(step.Guid);
					}
				}
			}
		}
		return guids;
	}

	public void SetFinishedQuestlineItemsFromSave(List<string> finishedItemsGUIds)
	{
		foreach (QuestlineSO questline in _questlines)
		{
			questline.IsDone = finishedItemsGUIds.FindIndex(guid => guid == questline.Guid) != -1;
			foreach (QuestSO quest in questline.Quests)
			{
				quest.IsDone = finishedItemsGUIds.FindIndex(guid => guid == quest.Guid) != -1;
				foreach (StepSO step in quest.Steps)
				{
					step.IsDone = finishedItemsGUIds.FindIndex(guid => guid == step.Guid) != -1;
				}
			}
		}
		StartQuestline();
	}

	public void ResetQuestlines()
	{
		foreach (QuestlineSO questline in _questlines)
		{
			questline.IsDone = false;
			foreach (QuestSO quest in questline.Quests)
			{
				quest.IsDone = false;
				foreach (StepSO step in quest.Steps)
				{
					step.IsDone = false;
				}
			}
		}
		_currentQuest = null;
		_currentQuestline = null;
		_currentStep = null;
		_currentQuestIndex = 0;
		_currentQuestlineIndex = 0;
		_currentStepIndex = 0;
		StartQuestline();
	}

	public bool IsNewGame()
	{
		return _questlines.FindIndex(questline => questline.Quests.FindIndex(j => j.Steps.FindIndex(k => k.IsDone) != -1) != -1) == -1;
	}
}

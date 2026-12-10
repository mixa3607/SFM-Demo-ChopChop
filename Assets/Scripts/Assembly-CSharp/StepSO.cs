using System;
using UnityEngine;

/// <summary>A single step inside a QuestSO, carrying the actor, step type, dialogues and optional item reward that QuestManagerSO evaluates and completes.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class StepSO : SerializableScriptableObject
{
	[SerializeField]
	private ActorSO _actor;

	[SerializeField]
	private DialogueDataSO _dialogueBeforeStep;

	[SerializeField]
	private DialogueDataSO _completeDialogue;

	[SerializeField]
	private DialogueDataSO _incompleteDialogue;

	[SerializeField]
	private StepType _type;

	[SerializeField]
	private ItemSO _item;

	/// <summary>Gates whether QuestManagerSO grants _rewardItem when the completion dialogue ends.</summary>
	[SerializeField]
	private bool _hasReward;

	[SerializeField]
	private ItemSO _rewardItem;

	/// <summary>Number of RewardItem copies wrapped into an ItemStack when the reward is granted.</summary>
	[SerializeField]
	private int _rewardItemCount = 1;

	[SerializeField]
	private bool _isDone;

	/// <summary>Event raised on FinishStep, overridden at runtime by QuestManagerSO to trigger the win/lose cutscene channels.</summary>
	[SerializeField]
	private VoidEventChannelSO _endStepEvent;

	public DialogueDataSO DialogueBeforeStep
	{
		get
		{
			return _dialogueBeforeStep;
		}
		set
		{
			_dialogueBeforeStep = value;
		}
	}

	public DialogueDataSO CompleteDialogue
	{
		get
		{
			return _completeDialogue;
		}
		set
		{
			_completeDialogue = value;
		}
	}

	public DialogueDataSO IncompleteDialogue
	{
		get
		{
			return _incompleteDialogue;
		}
		set
		{
			_incompleteDialogue = value;
		}
	}

	public ItemSO Item
	{
		get
		{
			return _item;
		}
		set
		{
			_item = value;
		}
	}

	public bool HasReward => _hasReward;

	public ItemSO RewardItem => _rewardItem;

	public int RewardItemCount => _rewardItemCount;

	public VoidEventChannelSO EndStepEvent
	{
		get
		{
			return _endStepEvent;
		}
		set
		{
			_endStepEvent = value;
		}
	}

	public StepType Type => _type;

	public bool IsDone
	{
		get
		{
			return _isDone;
		}
		set
		{
			_isDone = value;
		}
	}

	public ActorSO Actor => _actor;

	/// <summary>Raises EndStepEvent (if wired) and marks the step done; QuestManagerSO normally completes steps through its own EndStep path instead.</summary>
	public void FinishStep()
	{
		if (_endStepEvent != null && _endStepEvent.OnEventRaised != null)
		{
			_endStepEvent.OnEventRaised();
		}
		_isDone = true;
	}

	/// <summary>Returns a newly created empty DialogueDataSO rather than one of the step's configured dialogues.</summary>
	public DialogueDataSO StepToDialogue()
	{
		return ScriptableObject.CreateInstance<DialogueDataSO>();
	}
}

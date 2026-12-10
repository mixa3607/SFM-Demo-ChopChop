using System;
using UnityEngine;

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

	[SerializeField]
	private bool _hasReward;

	[SerializeField]
	private ItemSO _rewardItem;

	[SerializeField]
	private int _rewardItemCount = 1;

	[SerializeField]
	private bool _isDone;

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

	public void FinishStep()
	{
		if (_endStepEvent != null && _endStepEvent.OnEventRaised != null)
		{
			_endStepEvent.OnEventRaised();
		}
		_isDone = true;
	}

	public DialogueDataSO StepToDialogue()
	{
		return ScriptableObject.CreateInstance<DialogueDataSO>();
	}
}

using System.Collections.Generic;
using UnityEngine;

/// <summary>ScriptableObject describing a single quest as an ordered list of steps, flagged done once all its steps complete and broadcasting its end event when finished.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class QuestSO : SerializableScriptableObject
{
	/// <summary>Quest identifier assigned by QuestlineSO during setup.</summary>
	[SerializeField]
	private int _idQuest;

	/// <summary>Ordered steps advanced sequentially by QuestManagerSO; the quest ends when the last step is done.</summary>
	[SerializeField]
	private List<StepSO> _steps;

	[SerializeField]
	private bool _isDone;

	/// <summary>Event channel raised when the quest completes or its playable state is finished.</summary>
	[SerializeField]
	private VoidEventChannelSO _endQuestEvent;

	public int IdQuest => _idQuest;

	public List<StepSO> Steps => _steps;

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

	public VoidEventChannelSO EndQuestEvent => _endQuestEvent;

	/// <summary>Marks the quest done and raises EndQuestEvent for listeners such as QuestManagerSO.</summary>
	public void FinishQuest()
	{
		_isDone = true;
		VoidEventChannelSO endQuestEvent = _endQuestEvent;
		if (endQuestEvent != null)
		{
			endQuestEvent.OnEventRaised?.Invoke();
		}
	}

	/// <summary>Assigns the quest identifier, typically when the quest is wired into a questline.</summary>
	public void SetQuestId(int id)
	{
		_idQuest = id;
	}

	public QuestSO()
	{
		_steps = new List<StepSO>();
	}
}

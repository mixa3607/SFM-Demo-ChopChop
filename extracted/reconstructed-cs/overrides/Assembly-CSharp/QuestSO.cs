using System.Collections.Generic;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class QuestSO : SerializableScriptableObject
{
	[SerializeField]
	private int _idQuest;

	[SerializeField]
	private List<StepSO> _steps;

	[SerializeField]
	private bool _isDone;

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

	public void FinishQuest()
	{
		_isDone = true;
		VoidEventChannelSO endQuestEvent = _endQuestEvent;
		if (endQuestEvent != null)
		{
			endQuestEvent.OnEventRaised?.Invoke();
		}
	}

	public void SetQuestId(int id)
	{
		_idQuest = id;
	}

	public QuestSO()
	{
		_steps = new List<StepSO>();
	}
}

using System.Collections.Generic;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class QuestlineSO : SerializableScriptableObject
{
	[SerializeField]
	private int _idQuestLine;

	[SerializeField]
	private List<QuestSO> _quests = new List<QuestSO>();

	[SerializeField]
	private bool _isDone;

	[SerializeField]
	private VoidEventChannelSO _endQuestlineEvent;

	public int IdQuestline => _idQuestLine;

	public List<QuestSO> Quests => _quests;

	public VoidEventChannelSO EndQuestlineEvent => _endQuestlineEvent;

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

	public void FinishQuestline()
	{
		if (_endQuestlineEvent != null && _endQuestlineEvent.OnEventRaised != null)
		{
			_endQuestlineEvent.OnEventRaised();
		}
		_isDone = true;
	}

	public void SetQuestlineId(int id)
	{
		_idQuestLine = id;
	}
}

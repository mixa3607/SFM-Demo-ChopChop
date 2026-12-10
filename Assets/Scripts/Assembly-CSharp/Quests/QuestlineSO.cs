using System.Collections.Generic;
using UnityEngine;

/// <summary>ScriptableObject asset holding an ordered list of quests whose completion marks the whole questline as done.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class QuestlineSO : SerializableScriptableObject
{
	/// <summary>Runtime questline identifier; only mutated through SetQuestlineId rather than serialized authoring.</summary>
	[SerializeField]
	private int _idQuestLine;

	[SerializeField]
	private List<QuestSO> _quests = new List<QuestSO>();

	[SerializeField]
	private bool _isDone;

	/// <summary>Event channel whose OnEventRaised is invoked by FinishQuestline to signal questline completion.</summary>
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

	/// <summary>Raises the end-questline event if a listener is wired, then flags the questline as done.</summary>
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

using UnityEngine;

/// <summary>Droppable reward config that gates its special DropGroup behind an incrementing counter, only yielding it once the current count reaches the configured maximum.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class SpecialDroppableRewardConfigSO : DroppableRewardConfigSO
{
	/// <summary>Running counter of special-drop attempts, incremented on every DropSpecialItem call.</summary>
	[SerializeField]
	private int _specialDroppableCurrentCount;

	/// <summary>Attempt threshold at which DropSpecialItem starts returning the special DropGroup.</summary>
	[SerializeField]
	private int _specialDroppableMaxCount;

	/// <summary>DropGroup returned once the attempt counter reaches _specialDroppableMaxCount; created empty in the constructor for serialization.</summary>
	[SerializeField]
	private DropGroup _specialItem;

	/// <summary>Increments the special-drop counter and returns _specialItem only when the new count is at least _specialDroppableMaxCount, otherwise null.</summary>
	public override DropGroup DropSpecialItem()
	{
		if (++_specialDroppableCurrentCount < _specialDroppableMaxCount)
		{
			return null;
		}
		return _specialItem;
	}

	public SpecialDroppableRewardConfigSO()
	{
		_specialItem = new DropGroup();
	}
}

using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class SpecialDroppableRewardConfigSO : DroppableRewardConfigSO
{
	[SerializeField]
	private int _specialDroppableCurrentCount;

	[SerializeField]
	private int _specialDroppableMaxCount;

	[SerializeField]
	private DropGroup _specialItem;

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

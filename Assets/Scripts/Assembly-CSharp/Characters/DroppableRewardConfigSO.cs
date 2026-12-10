using System.Collections.Generic;
using UnityEngine;

/// <summary>ScriptableObject drop table consumed by DropReward, defining how far items scatter and which ordered drop groups are evaluated on death.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class DroppableRewardConfigSO : ScriptableObject
{
	/// <summary>Maximum radial distance an instantiated drop is offset from the death position in DropReward.DropOneReward.</summary>
	[SerializeField]
	private float _scatteringDistance;

	/// <summary>Ordered groups evaluated one by one, stopping at the first group whose DropRate roll fails.</summary>
	[SerializeField]
	private List<DropGroup> _dropGroups;

	public float ScatteringDistance => _scatteringDistance;

	public List<DropGroup> DropGroups => _dropGroups;

	/// <summary>Returns an extra group to drop before the regular groups; the base config never drops a special item, subclasses override this.</summary>
	public virtual DropGroup DropSpecialItem()
	{
		return null;
	}

	public DroppableRewardConfigSO()
	{
		_dropGroups = new List<DropGroup>();
	}
}

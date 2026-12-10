using System;
using UnityEngine;

/// <summary>Serializable weighted entry inside a DropGroup, pairing an item definition with its drop chance for DropReward's reward selection.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[Serializable]
public class DropItem
{
	/// <summary>Item definition whose Prefab is instantiated when this entry wins the weighted roll.</summary>
	[SerializeField]
	private ItemSO _item;

	/// <summary>Weight accumulated by DropReward and compared against a random value to pick one drop from the group.</summary>
	[SerializeField]
	private float _itemDropRate;

	public ItemSO Item => _item;

	public float ItemDropRate => _itemDropRate;
}

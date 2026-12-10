using System;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[Serializable]
public class DropItem
{
	[SerializeField]
	private ItemSO _item;

	[SerializeField]
	private float _itemDropRate;

	public ItemSO Item => _item;

	public float ItemDropRate => _itemDropRate;
}

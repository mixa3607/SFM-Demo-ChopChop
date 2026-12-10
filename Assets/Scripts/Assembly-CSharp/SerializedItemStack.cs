using System;

/// <summary>JSON-serializable inventory entry mapping an item's Addressables GUID to its stack amount, stored in Save._itemStacks and replayed into the player inventory by SaveSystem.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[Serializable]
public class SerializedItemStack
{
	public string itemGuid;

	public int amount;

	public SerializedItemStack(string itemGuid, int amount)
	{
		this.itemGuid = itemGuid;
		this.amount = amount;
	}
}

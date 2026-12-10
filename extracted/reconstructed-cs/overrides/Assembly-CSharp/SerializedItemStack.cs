using System;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[Serializable]
public class SerializedItemStack(string itemGuid, int amount)
{
	public string itemGuid = itemGuid;

	public int amount = amount;
}

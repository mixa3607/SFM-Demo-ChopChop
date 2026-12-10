using UnityEngine;

/// <summary>Scene-level MonoBehaviour that binds a world object to its ItemSO definition, exposed via Item.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
public class ItemInstance : MonoBehaviour
{
	/// <summary>Serialized item definition backing the Item property; set in the inspector for this placed instance.</summary>
	[SerializeField]
	private ItemSO _item;

	public ItemSO Item => _item;
}

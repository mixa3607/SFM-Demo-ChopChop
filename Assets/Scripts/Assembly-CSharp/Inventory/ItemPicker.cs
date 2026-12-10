using UnityEngine;

/// <summary>Unity component that broadcasts a picked ItemSO through a shared ItemEventChannelSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class ItemPicker : MonoBehaviour
{
	/// <summary>Channel the picked item is raised on; listeners receive it via ItemEventChannelSO.OnEventRaised.</summary>
	[SerializeField]
	private ItemEventChannelSO _addItemEvent;

	/// <summary>Raises the assigned add-item channel with the picked item when a channel is wired.</summary>
	public void PickItem(ItemSO pickedItem)
	{
		if (_addItemEvent != null)
		{
			_addItemEvent.RaiseEvent(pickedItem);
		}
	}
}

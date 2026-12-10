using UnityEngine;
using UnityEngine.UI;

/// <summary>Inspector panel that displays the preview sprite of a selected ItemSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class UIInspectorPreview : MonoBehaviour
{
	[SerializeField]
	private Image _previewImage;

	/// <summary>Shows the preview image and assigns the inspected item's preview sprite to it.</summary>
	public void FillPreview(ItemSO ItemToInspect)
	{
		GameObject gameObject = _previewImage.gameObject;
		gameObject.SetActive(value: true);
		_previewImage.sprite = ItemToInspect.PreviewImage;
	}
}

using UnityEngine;
using UnityEngine.UI;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class UIInspectorPreview : MonoBehaviour
{
	[SerializeField]
	private Image _previewImage;

	public void FillPreview(ItemSO ItemToInspect)
	{
		GameObject gameObject = _previewImage.gameObject;
		gameObject.SetActive(value: true);
		_previewImage.sprite = ItemToInspect.PreviewImage;
	}
}

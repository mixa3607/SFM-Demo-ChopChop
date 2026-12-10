using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class UIItemForAnimation : MonoBehaviour
{
	[SerializeField]
	private LocalizeSpriteEvent _bgLocalizedImage;

	[SerializeField]
	private Image _itemPreviewImage;

	[SerializeField]
	private Image _bgImage;

	public event UnityAction AnimationEnded;

	public void SetItem(ItemSO item)
	{
		if (!item.IsLocalized)
		{
			_bgLocalizedImage.enabled = false;
			_itemPreviewImage.sprite = item.PreviewImage;
		}
		else
		{
			_bgLocalizedImage.enabled = true;
			_bgLocalizedImage.AssetReference = item.LocalizePreviewImage;
		}
		_bgImage.color = item.ItemType.TypeColor;
	}

	public void OnAnimationEnded()
	{
		AnimationEnded();
	}
}

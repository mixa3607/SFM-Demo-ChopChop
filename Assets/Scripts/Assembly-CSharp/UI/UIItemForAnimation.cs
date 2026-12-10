using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

/// <summary>Cooking-result animation panel that shows the selected item's preview and tints its background with the item type color.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class UIItemForAnimation : MonoBehaviour
{
	/// <summary>Background sprite event used when the item supplies a localized preview image.</summary>
	[SerializeField]
	private LocalizeSpriteEvent _bgLocalizedImage;

	/// <summary>Preview image assigned directly when the item's preview is not localized.</summary>
	[SerializeField]
	private Image _itemPreviewImage;

	/// <summary>Background tinted with the item type's color on every SetItem call.</summary>
	[SerializeField]
	private Image _bgImage;

	public event UnityAction AnimationEnded;

	/// <summary>Configures the panel for the given item, picking its localized or direct preview and applying the item type color.</summary>
	public void SetItem(ItemSO itemToDisplay)
	{
		if (!itemToDisplay.IsLocalized)
		{
			_bgLocalizedImage.enabled = false;
			_itemPreviewImage.sprite = itemToDisplay.PreviewImage;
		}
		else
		{
			_bgLocalizedImage.enabled = true;
			_bgLocalizedImage.AssetReference = itemToDisplay.LocalizePreviewImage;
		}
		_bgImage.color = itemToDisplay.ItemType.TypeColor;
	}

	public void OnAnimationEnded()
	{
		AnimationEnded();
	}
}

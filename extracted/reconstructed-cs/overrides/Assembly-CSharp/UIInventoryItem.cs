using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class UIInventoryItem : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI _itemCount;

	[SerializeField]
	private Image _itemPreviewImage;

	[SerializeField]
	private Image _bgImage;

	[SerializeField]
	private Image _imgHover;

	[SerializeField]
	private Image _imgSelected;

	[SerializeField]
	private Image _bgInactiveImage;

	[SerializeField]
	private Button _itemButton;

	[SerializeField]
	private LocalizeSpriteEvent _bgLocalizedImage;

	public UnityAction<ItemSO> ItemSelected;

	[HideInInspector]
	public ItemStack currentItem;

	private bool _isSelected;

	public void SetItem(ItemStack itemStack, bool isSelected)
	{
		_isSelected = isSelected;
		_itemPreviewImage.gameObject.SetActive(value: true);
		_itemCount.gameObject.SetActive(value: true);
		_bgImage.gameObject.SetActive(value: true);
		_imgHover.gameObject.SetActive(value: true);
		_imgSelected.gameObject.SetActive(value: true);
		_itemButton.gameObject.SetActive(value: true);
		_bgInactiveImage.gameObject.SetActive(value: false);
		UnhoverItem();
		currentItem = itemStack;
		_imgSelected.gameObject.SetActive(isSelected);
		if (!itemStack.Item.IsLocalized)
		{
			_bgLocalizedImage.enabled = false;
			_itemPreviewImage.sprite = itemStack.Item.PreviewImage;
		}
		else
		{
			_bgLocalizedImage.enabled = true;
			_bgLocalizedImage.AssetReference = itemStack.Item.LocalizePreviewImage;
		}
		_itemCount.text = itemStack.Amount.ToString();
		_bgImage.color = itemStack.Item.ItemType.TypeColor;
	}

	public void SetInactiveItem()
	{
		UnhoverItem();
		currentItem = null;
		_itemPreviewImage.gameObject.SetActive(value: false);
		_itemCount.gameObject.SetActive(value: false);
		_bgImage.gameObject.SetActive(value: false);
		_imgHover.gameObject.SetActive(value: false);
		_imgSelected.gameObject.SetActive(value: false);
		_itemButton.gameObject.SetActive(value: false);
		_bgInactiveImage.gameObject.SetActive(value: true);
	}

	public void SelectFirstElement()
	{
		_isSelected = true;
		_itemButton.Select();
		SelectItem();
	}

	private void OnEnable()
	{
		if (_isSelected)
		{
			SelectItem();
		}
	}

	public void HoverItem()
	{
		_imgHover.gameObject.SetActive(value: true);
	}

	public void UnhoverItem()
	{
		_imgHover.gameObject.SetActive(value: false);
	}

	public void SelectItem()
	{
		_isSelected = true;
		if (ItemSelected != null && currentItem != null && currentItem.Item != null)
		{
			_imgSelected.gameObject.SetActive(value: true);
			ItemSelected(currentItem.Item);
			return;
		}
		_imgSelected.gameObject.SetActive(value: false);
	}

	public void UnselectItem()
	{
		_isSelected = false;
		_imgSelected.gameObject.SetActive(value: false);
	}
}

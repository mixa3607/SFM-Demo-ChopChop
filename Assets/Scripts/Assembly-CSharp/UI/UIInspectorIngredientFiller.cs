using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

/// <summary>Per-ingredient row in the UI inspector; populated by UIInspectorIngredients.FillIngredients to show amount, icon, and available/unavailable state.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class UIInspectorIngredientFiller : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI _ingredientAmount;

	[SerializeField]
	private GameObject _availableCheckMark;

	[SerializeField]
	private GameObject _unavailableCheckMark;

	[SerializeField]
	private GameObject _tooltip;

	/// <summary>Localized tooltip template bound to the ingredient item's name with an Amount smart-string argument.</summary>
	[SerializeField]
	private LocalizeStringEvent _tooltipMessage;

	[SerializeField]
	private Image _ingredientIcon;

	[SerializeField]
	private Color _textColorAvailable;

	[SerializeField]
	private Color _textColorUnavailable;

	/// <summary>Applies the given ingredient stack and availability flag to the amount text color, icon, tooltip, and check marks.</summary>
	public void FillIngredient(ItemStack ingredient, bool isAvailable)
	{
		_ingredientAmount.color = (isAvailable ? _textColorAvailable : _textColorUnavailable);
		_ingredientAmount.text = ingredient.Amount.ToString();
		_tooltipMessage.StringReference = ingredient.Item.Name;
		_tooltipMessage.StringReference.Arguments = new[]
		{
			new
			{
				Amount = ingredient.Amount
			}
		};
		_ingredientIcon.sprite = ingredient.Item.PreviewImage;
		_availableCheckMark.SetActive(isAvailable);
		_unavailableCheckMark.SetActive(!isAvailable);
	}

	/// <summary>Shows the tooltip while the pointer hovers this ingredient row.</summary>
	public void HoveredItem()
	{
		_tooltip.SetActive(value: true);
	}

	/// <summary>Hides the tooltip when the pointer leaves this ingredient row.</summary>
	public void UnHoveredItem()
	{
		_tooltip.SetActive(value: false);
	}
}

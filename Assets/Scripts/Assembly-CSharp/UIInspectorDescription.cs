using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;

/// <summary>Fills the name, description, and health-restoration labels of the inventory inspector panel from an inspected ItemSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class UIInspectorDescription : MonoBehaviour
{
	/// <summary>Localized description label bound to the inspected item's Description.</summary>
	[SerializeField]
	private LocalizeStringEvent _textDescription;

	/// <summary>Text label rendering the item's health restoration as "+N", or left empty when the value is zero.</summary>
	[SerializeField]
	private TextMeshProUGUI _textHealthRestoration;

	/// <summary>Localized name label; its StringReference receives a single formatting argument (Purpose 0, Amount 1).</summary>
	[SerializeField]
	private LocalizeStringEvent _textName;

	/// <summary>Binds all three labels from itemToInspect and ensures the name and description objects are set active.</summary>
	public void FillDescription(ItemSO itemToInspect)
	{
		_textName.StringReference = itemToInspect.Name;
		_textName.StringReference.Arguments = new[]
		{
			new
			{
				Purpose = 0,
				Amount = 1
			}
		};
		_textDescription.StringReference = itemToInspect.Description;
		if (itemToInspect.HealthResorationValue > 0)
		{
			_textHealthRestoration.text = "+" + itemToInspect.HealthResorationValue.ToString();
		}
		else
		{
			_textHealthRestoration.text = "";
		}
		_textName.gameObject.SetActive(value: true);
		_textDescription.gameObject.SetActive(value: true);
	}
}

using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class UIInspectorDescription : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _textDescription;

	[SerializeField]
	private TextMeshProUGUI _textHealthRestoration;

	[SerializeField]
	private LocalizeStringEvent _textName;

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

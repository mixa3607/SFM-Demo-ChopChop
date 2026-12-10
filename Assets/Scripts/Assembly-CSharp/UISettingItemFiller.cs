using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

/// <summary>A single settings row that shows a localized title, a paginated option value, and next/previous buttons whose OnNextOption/OnPreviousOption events are subscribed by the owning settings component (audio, graphics, language).</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UISettingItemFiller : MonoBehaviour
{
	/// <summary>Setting kind used as the localization table entry key for the title and option label.</summary>
	[SerializeField]
	private SettingFieldType _fieldType;

	/// <summary>Dot indicator showing how many options exist and which one is selected.</summary>
	[SerializeField]
	private UIPaginationFiller _pagination;

	/// <summary>Localized label for options whose display text comes from the string table.</summary>
	[SerializeField]
	private LocalizeStringEvent _currentSelectedOption_LocalizedEvent;

	[SerializeField]
	private LocalizeStringEvent _title;

	[SerializeField]
	private TextMeshProUGUI _currentSelectedOption_Text;

	[SerializeField]
	private Image _bg;

	[SerializeField]
	private Color _colorSelected;

	[SerializeField]
	private Color _colorUnselected;

	[SerializeField]
	private Sprite _bgSelected;

	[SerializeField]
	private Sprite _bgUnselected;

	[SerializeField]
	private MultiInputButton _buttonNext;

	[SerializeField]
	private MultiInputButton _buttonPrevious;

	public event UnityAction OnNextOption = delegate
	{
	};

	public event UnityAction OnPreviousOption = delegate
	{
	};

	/// <summary>Fills the row for a localized option, resolving the label from the "{fieldType}_{selectedOption}" string table entry.</summary>
	public void FillSettingField_Localized(int paginationCount, int selectedPaginationIndex, string selectedOption)
	{
		_pagination.SetPagination(paginationCount, selectedPaginationIndex);
		_title.StringReference.TableEntryReference = _fieldType.ToString();
		_currentSelectedOption_LocalizedEvent.StringReference.TableEntryReference = _fieldType.ToString() + "_" + selectedOption;
		_currentSelectedOption_LocalizedEvent.enabled = true;
		_buttonNext.interactable = selectedPaginationIndex < paginationCount - 1;
		_buttonPrevious.interactable = selectedPaginationIndex > 0;
	}

	/// <summary>Fills the row with a plain (non-localized) option label such as a volume number or On/Off.</summary>
	public void FillSettingField(int paginationCount, int selectedPaginationIndex, string selectedOption_int)
	{
		_pagination.SetPagination(paginationCount, selectedPaginationIndex);
		_title.StringReference.TableEntryReference = _fieldType.ToString();
		_currentSelectedOption_LocalizedEvent.enabled = false;
		_currentSelectedOption_Text.text = selectedOption_int.ToString();
		_buttonNext.interactable = selectedPaginationIndex < paginationCount - 1;
		_buttonPrevious.interactable = selectedPaginationIndex > 0;
	}

	/// <summary>Applies the highlighted background and text color when the row gains focus.</summary>
	public void SelectItem()
	{
		_bg.sprite = _bgSelected;
		_title.GetComponent<TextMeshProUGUI>().color = _colorSelected;
		_currentSelectedOption_Text.color = _colorSelected;
	}

	/// <summary>Restores the unselected background and text color when the row loses focus.</summary>
	public void UnselectItem()
	{
		_bg.sprite = _bgUnselected;
		_title.GetComponent<TextMeshProUGUI>().color = _colorUnselected;
		_currentSelectedOption_Text.color = _colorUnselected;
	}

	public void NextOption()
	{
		OnNextOption();
	}

	public void PreviousOption()
	{
		OnPreviousOption();
	}

	/// <summary>Wires explicit up/down navigation for every MultiInputButton in the row while preserving its left/right links, used by UISetButtonNavigation to chain rows vertically.</summary>
	public void SetNavigation(MultiInputButton buttonToSelectOnDown, MultiInputButton buttonToSelectOnUp)
	{
		MultiInputButton[] componentsInChildren = GetComponentsInChildren<MultiInputButton>(includeInactive: false);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			MultiInputButton multiInputButton = componentsInChildren[i];
			Navigation navigation = default(Navigation);
			navigation.mode = Navigation.Mode.Explicit;
			if (buttonToSelectOnDown != null)
			{
				navigation.selectOnDown = buttonToSelectOnDown;
				navigation.selectOnUp = buttonToSelectOnUp;
			}
			navigation.selectOnLeft = multiInputButton.navigation.selectOnLeft;
			navigation.selectOnRight = multiInputButton.navigation.selectOnRight;
			multiInputButton.navigation = navigation;
		}
	}
}

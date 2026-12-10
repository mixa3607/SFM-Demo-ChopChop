using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UISettingItemFiller : MonoBehaviour
{
	[SerializeField]
	private SettingFieldType _fieldType;

	[SerializeField]
	private UIPaginationFiller _pagination;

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

	public void FillSettingField_Localized(int paginationCount, int selectedPaginationIndex, string selectedOption)
	{
		_pagination.SetPagination(paginationCount, selectedPaginationIndex);
		_title.StringReference.TableEntryReference = _fieldType.ToString();
		_currentSelectedOption_LocalizedEvent.StringReference.TableEntryReference = _fieldType.ToString() + "_" + selectedOption;
		_currentSelectedOption_LocalizedEvent.enabled = true;
		_buttonNext.interactable = selectedPaginationIndex < paginationCount - 1;
		_buttonPrevious.interactable = selectedPaginationIndex > 0;
	}

	public void FillSettingField(int paginationCount, int selectedPaginationIndex, string selectedOption_int)
	{
		_pagination.SetPagination(paginationCount, selectedPaginationIndex);
		_title.StringReference.TableEntryReference = _fieldType.ToString();
		_currentSelectedOption_LocalizedEvent.enabled = false;
		_currentSelectedOption_Text.text = selectedOption_int.ToString();
		_buttonNext.interactable = selectedPaginationIndex < paginationCount - 1;
		_buttonPrevious.interactable = selectedPaginationIndex > 0;
	}

	public void SelectItem()
	{
		_bg.sprite = _bgSelected;
		_title.GetComponent<TextMeshProUGUI>().color = _colorSelected;
		_currentSelectedOption_Text.color = _colorSelected;
	}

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

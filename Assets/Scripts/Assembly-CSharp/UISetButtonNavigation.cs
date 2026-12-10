using UnityEngine;
using UnityEngine.UI;

/// <summary>Builds explicit uGUI Navigation chains among child UISettingItemFiller items and trailing UIGenericButton rows so controller/keyboard focus moves vertically through the settings list.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UISetButtonNavigation : MonoBehaviour
{
	private UIGenericButton[] _genericButtons;

	private UISettingItemFiller[] _listSettingItems;

	/// <summary>Caches the setting items if needed and gives initial focus to the first item's MultiInputButton.</summary>
	private void OnEnable()
	{
		if (_listSettingItems == null)
		{
			_listSettingItems = GetComponentsInChildren<UISettingItemFiller>(includeInactive: false);
		}
		if (_listSettingItems.Length == 0)
		{
			return;
		}
		MultiInputButton button = _listSettingItems[0].GetComponent<MultiInputButton>();
		if (button != null)
		{
			_listSettingItems[0].GetComponent<MultiInputButton>().Select();
		}
	}

	/// <summary>Links each setting item's MultiInputButton up/down to its neighbors, the last item down to the first generic button, and preserves existing left/right navigation.</summary>
	private void Start()
	{
		_listSettingItems = GetComponentsInChildren<UISettingItemFiller>(includeInactive: false);
		_genericButtons = GetComponentsInChildren<UIGenericButton>(includeInactive: false);

		MultiInputButton buttonToSelectOnUp = null;
		MultiInputButton buttonToSelectOnDown = null;
		for (int i = 0; i < _listSettingItems.Length; i++)
		{
			Navigation navigation = default(Navigation);
			navigation.mode = Navigation.Mode.Explicit;
			navigation.selectOnLeft = _listSettingItems[i].gameObject.GetComponent<MultiInputButton>().navigation.selectOnLeft;
			navigation.selectOnRight = _listSettingItems[i].gameObject.GetComponent<MultiInputButton>().navigation.selectOnRight;

			if (i + 1 < _listSettingItems.Length)
			{
				buttonToSelectOnDown = _listSettingItems[i + 1].gameObject.GetComponent<MultiInputButton>();
			}
			else if (_genericButtons.Length != 0)
			{
				buttonToSelectOnDown = _genericButtons[0].gameObject.GetComponent<MultiInputButton>();
				SetGenericButtonsNavigations(_listSettingItems[i].gameObject.GetComponent<MultiInputButton>());
			}

			if (i - 1 >= 0)
			{
				buttonToSelectOnUp = _listSettingItems[i - 1].gameObject.GetComponent<MultiInputButton>();
			}

			navigation.selectOnDown = buttonToSelectOnDown;
			navigation.selectOnUp = buttonToSelectOnUp;

			_listSettingItems[i].gameObject.GetComponent<MultiInputButton>().navigation = navigation;
			_listSettingItems[i].SetNavigation(buttonToSelectOnDown, buttonToSelectOnUp);
		}
	}

	/// <summary>Intended to wire the generic button row horizontally, with its first button pointing up to the last setting item's MultiInputButton.</summary>
	private void SetGenericButtonsNavigations(MultiInputButton itemUp)
	{
		for (int i = 0; i < _genericButtons.Length; i++)
		{
			Navigation navigation = default(Navigation);
			navigation.mode = Navigation.Mode.Explicit;

			if (i + 1 < _genericButtons.Length)
			{
				navigation.selectOnRight = _genericButtons[i + 1].gameObject.GetComponent<MultiInputButton>();
			}
			if (i - 1 > 0)
			{
				navigation.selectOnLeft = _genericButtons[i - 1].gameObject.GetComponent<MultiInputButton>();
			}
			navigation.selectOnUp = itemUp;
		}
	}
}

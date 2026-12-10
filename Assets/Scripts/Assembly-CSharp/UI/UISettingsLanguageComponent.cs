using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

/// <summary>Settings tab that paginates the available localization locales, previews the selected locale live, and raises _save with the chosen Locale for UISettingsController to persist.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UISettingsLanguageComponent : MonoBehaviour
{
	[SerializeField]
	private UISettingItemFiller _languageField;

	[SerializeField]
	private UIGenericButton _saveButton;

	[SerializeField]
	private UIGenericButton _resetButton;

	/// <summary>Index into the available-locales list currently being previewed; may diverge from the saved index until SaveSettings is called.</summary>
	private int _currentSelectedOption;

	/// <summary>Index of the locale that was last confirmed; restored on OnDisable/ResetSettings to discard unconfirmed previews.</summary>
	private int _savedSelectedOption;

	private AsyncOperationHandle _initializeOperation;

	private List<string> _languagesList = new List<string>();

	public event UnityAction<Locale> _save = delegate { };

	private void OnEnable()
	{
		_initializeOperation = LocalizationSettings.Instance.GetSelectedLocaleAsync();
		if (_initializeOperation.IsDone)
		{
			InitializeCompleted(_initializeOperation);
		}
		else
		{
			_initializeOperation.Completed += InitializeCompleted;
		}
		_saveButton.Clicked += SaveSettings;
		_resetButton.Clicked += ResetSettings;
		_languageField.OnNextOption += NextOption;
		_languageField.OnPreviousOption += PreviousOption;
	}

	private void OnDisable()
	{
		_currentSelectedOption = _savedSelectedOption;
		OnSelectionChanged();
		_saveButton.Clicked -= SaveSettings;
		_resetButton.Clicked -= ResetSettings;
		_languageField.OnNextOption -= NextOption;
		_languageField.OnPreviousOption -= PreviousOption;
		LocalizationSettings.SelectedLocaleChanged -= LocalizationSettings_SelectedLocaleChanged;
	}

	private void InitializeCompleted(AsyncOperationHandle completedOperation)
	{
		_initializeOperation.Completed -= InitializeCompleted;
		_languagesList = new List<string>();
		List<Locale> locales = LocalizationSettings.Instance.GetAvailableLocales().Locales;
		for (int i = 0; i < locales.Count; i++)
		{
			if (locales[i] == LocalizationSettings.Instance.GetSelectedLocale())
			{
				_currentSelectedOption = i;
			}
			CultureInfo cultureInfo = locales[i].Identifier.CultureInfo;
			_languagesList.Add((cultureInfo != null) ? cultureInfo.NativeName : locales[i].ToString());
		}
		_languageField.FillSettingField(_languagesList.Count, _currentSelectedOption, _languagesList[_currentSelectedOption]);
		_savedSelectedOption = _currentSelectedOption;
		LocalizationSettings.SelectedLocaleChanged += LocalizationSettings_SelectedLocaleChanged;
	}

	private void NextOption()
	{
		_currentSelectedOption = Mathf.Clamp(_currentSelectedOption + 1, 0, _languagesList.Count - 1);
		OnSelectionChanged();
	}

	private void PreviousOption()
	{
		_currentSelectedOption = Mathf.Clamp(_currentSelectedOption - 1, 0, _languagesList.Count - 1);
		OnSelectionChanged();
	}

	private void OnSelectionChanged()
	{
		LocalizationSettings.SelectedLocaleChanged -= LocalizationSettings_SelectedLocaleChanged;
		Locale locale = LocalizationSettings.Instance.GetAvailableLocales().Locales[_currentSelectedOption];
		LocalizationSettings.Instance.SetSelectedLocale(locale);
		LocalizationSettings.SelectedLocaleChanged += LocalizationSettings_SelectedLocaleChanged;
	}

	private void LocalizationSettings_SelectedLocaleChanged(Locale locale)
	{
		int index = LocalizationSettings.Instance.GetAvailableLocales().Locales.IndexOf(locale);
		_languageField.FillSettingField(_languagesList.Count, index, _languagesList[index]);
	}

	/// <summary>Commits the current preview index and raises _save with the selected Locale.</summary>
	public void SaveSettings()
	{
		Locale locale = LocalizationSettings.Instance.GetAvailableLocales().Locales[_currentSelectedOption];
		_savedSelectedOption = _currentSelectedOption;
		_save(locale);
	}

	public void ResetSettings()
	{
		_currentSelectedOption = _savedSelectedOption;
		OnSelectionChanged();
	}
}

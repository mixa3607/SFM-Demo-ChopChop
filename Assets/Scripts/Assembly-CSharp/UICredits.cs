using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Credits screen that loads contributor entries from a text asset into the rolling credits view and raises OnCloseCredits when the roll ends or the menu-close input fires.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class UICredits : MonoBehaviour
{
	public UnityAction OnCloseCredits;

	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private TextAsset _creditsAsset;

	[SerializeField]
	private TextMeshProUGUI _creditsText;

	[SerializeField]
	private UICreditsRoller _creditsRoller;

	/// <summary>Raised when the credit roll finishes so listeners can react to the end of the credits sequence.</summary>
	[SerializeField]
	private VoidEventChannelSO _creditsRollEndEvent;

	private CreditsList _creditsList;

	private void OnEnable()
	{
		_inputReader.MenuCloseEvent += CloseCreditsScreen;
		SetCreditsScreen();
	}

	private void OnDisable()
	{
		_inputReader.MenuCloseEvent -= CloseCreditsScreen;
	}

	private void SetCreditsScreen()
	{
		_creditsRoller.OnRollingEnded += EndRolling;
		FillCreditsRoller();
		_creditsRoller.StartRolling();
	}

	private void CloseCreditsScreen()
	{
		_creditsRoller.OnRollingEnded -= EndRolling;
		OnCloseCredits?.Invoke();
	}

	private void FillCreditsRoller()
	{
		_creditsList = new CreditsList();
		string json = _creditsAsset.text;
		_creditsList = JsonUtility.FromJson<CreditsList>(json);

		string contributorsText = string.Empty;
		for (int i = 0; i < _creditsList.Contributors.Count; i++)
		{
			string contributor = _creditsList.Contributors[i].ToString();
			if (i > 0)
			{
				contributorsText = contributorsText + "\n" + contributor;
			}
			else
			{
				contributorsText += contributor;
			}
		}
		_creditsText.text = contributorsText;
	}

	private void SetCreditsText()
	{
		string contributorsText = string.Empty;
		for (int i = 0; i < _creditsList.Contributors.Count; i++)
		{
			string contributor = _creditsList.Contributors[i].ToString();
			if (i > 0)
			{
				contributorsText = contributorsText + "\n" + contributor;
			}
			else
			{
				contributorsText += contributor;
			}
		}
		_creditsText.text = contributorsText;
	}

	private void EndRolling()
	{
		if (_creditsRollEndEvent != null)
		{
			_creditsRollEndEvent.OnEventRaised?.Invoke();
		}
	}
}

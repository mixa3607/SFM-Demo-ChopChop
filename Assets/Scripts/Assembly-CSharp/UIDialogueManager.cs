using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

/// <summary>Dialogue panel view that renders the active speaker's name and line, and shows the choice buttons when DialogueChoicesChannelSO raises an event.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class UIDialogueManager : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _lineText;

	[SerializeField]
	private LocalizeStringEvent _actorNameText;

	[SerializeField]
	private GameObject _actorNamePanel;

	/// <summary>Shown instead of the actor name panel when the speaking actor is the main protagonist.</summary>
	[SerializeField]
	private GameObject _mainProtagonistNamePanel;

	[SerializeField]
	private UIDialogueChoicesManager _choicesManager;

	/// <summary>Channel whose OnEventRaised event supplies the list of choices to display.</summary>
	[SerializeField]
	private DialogueChoicesChannelSO _showChoicesEvent;

	private void OnEnable()
	{
		_showChoicesEvent.OnEventRaised += ShowChoices;
	}

	private void OnDisable()
	{
		_showChoicesEvent.OnEventRaised -= ShowChoices;
	}

	/// <summary>Displays a single dialogue line, hiding any existing choices and showing only the applicable name panel.</summary>
	public void SetDialogue(LocalizedString dialogueLine, ActorSO actor, bool isMainProtagonist)
	{
		_choicesManager.gameObject.SetActive(false);
		_lineText.StringReference = dialogueLine;
		_actorNamePanel.SetActive(!isMainProtagonist);
		_mainProtagonistNamePanel.SetActive(isMainProtagonist);
		if (!isMainProtagonist)
		{
			_actorNameText.StringReference = actor.ActorName;
		}
	}

	/// <summary>Fills and activates the choice buttons when the choices channel fires.</summary>
	private void ShowChoices(List<Choice> choices)
	{
		_choicesManager.FillChoices(choices);
		_choicesManager.gameObject.SetActive(true);
	}

	/// <summary>Deactivates the choice buttons container.</summary>
	private void HideChoices()
	{
		_choicesManager.gameObject.SetActive(false);
	}
}

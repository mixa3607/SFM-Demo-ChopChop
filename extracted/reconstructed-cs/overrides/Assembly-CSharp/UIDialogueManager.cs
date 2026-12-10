using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class UIDialogueManager : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _lineText;

	[SerializeField]
	private LocalizeStringEvent _actorNameText;

	[SerializeField]
	private GameObject _actorNamePanel;

	[SerializeField]
	private GameObject _mainProtagonistNamePanel;

	[SerializeField]
	private UIDialogueChoicesManager _choicesManager;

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

	private void ShowChoices(List<Choice> choices)
	{
		_choicesManager.FillChoices(choices);
		_choicesManager.gameObject.SetActive(true);
	}

	private void HideChoices()
	{
		_choicesManager.gameObject.SetActive(false);
	}
}

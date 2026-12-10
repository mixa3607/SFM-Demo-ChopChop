using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Owns the pooled dialogue choice buttons and fills them on demand for UIDialogueManager when a DialogueChoicesChannelSO raises a choice list.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class UIDialogueChoicesManager : MonoBehaviour
{
	[SerializeField]
	private UIDialogueChoiceFiller[] _choiceButtons;

	/// <summary>Shows one button per choice (marking the first as selected), hides surplus buttons, and logs an error when the choices outnumber the available buttons.</summary>
	public void FillChoices(List<Choice> choices)
	{
		if (choices == null)
		{
			return;
		}
		int maxCount = Math.Max(choices.Count, _choiceButtons.Length);
		for (int i = 0; i < maxCount; i++)
		{
			if (i >= _choiceButtons.Length)
			{
				Debug.LogError("There are more choices than buttons");
			}
			else if (i >= choices.Count)
			{
				_choiceButtons[i].gameObject.SetActive(value: false);
			}
			else
			{
				_choiceButtons[i].gameObject.SetActive(value: true);
				_choiceButtons[i].FillChoice(choices[i], i == 0);
			}
		}
	}
}

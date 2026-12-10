using System;
using System.Collections.Generic;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class UIDialogueChoicesManager : MonoBehaviour
{
	[SerializeField]
	private UIDialogueChoiceFiller[] _choiceButtons;

	public void FillChoices(List<Choice> choices)
	{
		if (choices == null)
		{
			return;
		}
		int num = Math.Max(choices.Count, _choiceButtons.Length);
		for (int i = 0; i < num; i++)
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

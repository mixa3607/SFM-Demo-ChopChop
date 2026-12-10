using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class DialogueChoicesChannelSO : DescriptionBaseSO
{
	public UnityAction<List<Choice>> OnEventRaised;

	public void RaiseEvent(List<Choice> choices)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(choices);
		}
	}
}

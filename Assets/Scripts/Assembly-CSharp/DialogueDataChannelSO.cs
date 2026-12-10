using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that starts a dialogue; DialogueManager subscribes to OnEventRaised in Start to display the raised DialogueDataSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class DialogueDataChannelSO : DescriptionBaseSO
{
	public UnityAction<DialogueDataSO> OnEventRaised;

	public void RaiseEvent(DialogueDataSO dialogue)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(dialogue);
		}
	}
}

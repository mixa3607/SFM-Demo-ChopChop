using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class PlayableDirectorChannelSO : DescriptionBaseSO
{
	public UnityAction<PlayableDirector> OnEventRaised;

	public void RaiseEvent(PlayableDirector playable)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(playable);
		}
	}
}

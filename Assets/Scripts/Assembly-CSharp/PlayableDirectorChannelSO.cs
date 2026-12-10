using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

/// <summary>ScriptableObject event channel that broadcasts a PlayableDirector to subscribers, used to start cutscenes (e.g. by CutsceneTrigger and CutsceneManager).</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class PlayableDirectorChannelSO : DescriptionBaseSO
{
	/// <summary>Subscribers (such as CutsceneManager.PlayCutscene) receive the PlayableDirector to play when a cutscene is requested.</summary>
	public UnityAction<PlayableDirector> OnEventRaised;

	/// <summary>Invokes OnEventRaised with the given director so all registered listeners begin the cutscene.</summary>
	public void RaiseEvent(PlayableDirector playable)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(playable);
		}
	}
}

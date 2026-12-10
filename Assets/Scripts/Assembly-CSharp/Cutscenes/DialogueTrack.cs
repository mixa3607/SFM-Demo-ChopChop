using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

/// <summary>Timeline track that copies its dialogue and pause event channels onto every DialogueClip asset when the track mixer is created.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class DialogueTrack : PlayableTrack
{
	/// <summary>Channel raised with the localized line and actor to start each dialogue clip.</summary>
	[SerializeField]
	public DialogueLineChannelSO PlayDialogueEvent;

	/// <summary>Channel raised by dialogue clips to pause this timeline while a line is shown.</summary>
	[SerializeField]
	public VoidEventChannelSO PauseTimelineEvent;

	/// <summary>Propagates the track's event channels to each clip asset so the clips can raise them at playback time.</summary>
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		foreach (TimelineClip clip in GetClips())
		{
			DialogueClip dialogueClip = (DialogueClip)clip.asset;
			dialogueClip.PauseTimelineEvent = PauseTimelineEvent;
			dialogueClip.PlayDialogueEvent = PlayDialogueEvent;
		}

		return Playable.Create(graph, inputCount);
	}
}

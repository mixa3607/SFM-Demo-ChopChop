using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class DialogueTrack : PlayableTrack
{
	[SerializeField]
	public DialogueLineChannelSO PlayDialogueEvent;

	[SerializeField]
	public VoidEventChannelSO PauseTimelineEvent;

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

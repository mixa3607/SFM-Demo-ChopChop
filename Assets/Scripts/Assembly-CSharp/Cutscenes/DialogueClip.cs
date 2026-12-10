using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

/// <summary>Timeline clip asset whose playable DialogueBehaviour fires a dialogue line; DialogueTrack injects the event channels into each clip.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class DialogueClip : PlayableAsset, ITimelineClipAsset
{
	/// <summary>Serialized DialogueBehaviour template cloned into the playable by CreatePlayable, carrying the dialogue line, actor and pause settings.</summary>
	[SerializeField]
	private DialogueBehaviour _template;

	/// <summary>Dialogue-line event channel assigned from the owning DialogueTrack and forwarded to the template behaviour.</summary>
	[HideInInspector]
	public DialogueLineChannelSO PlayDialogueEvent;

	/// <summary>Pause-timeline event channel assigned from the owning DialogueTrack and forwarded to the template behaviour.</summary>
	[HideInInspector]
	public VoidEventChannelSO PauseTimelineEvent;

	public ClipCaps clipCaps => ClipCaps.None;

	/// <summary>Creates the DialogueBehaviour playable from the template and copies this clip's event channels onto it.</summary>
	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<DialogueBehaviour> playable = ScriptPlayable<DialogueBehaviour>.Create(graph, _template, 0);

		_template.PlayDialogueEvent = PlayDialogueEvent;
		_template.PauseTimelineEvent = PauseTimelineEvent;

		return playable;
	}
}

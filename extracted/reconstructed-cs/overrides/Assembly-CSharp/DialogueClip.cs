using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class DialogueClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	private DialogueBehaviour _template;

	[HideInInspector]
	public DialogueLineChannelSO PlayDialogueEvent;

	[HideInInspector]
	public VoidEventChannelSO PauseTimelineEvent;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<DialogueBehaviour> playable = ScriptPlayable<DialogueBehaviour>.Create(graph, _template, 0);

		_template.PlayDialogueEvent = PlayDialogueEvent;
		_template.PauseTimelineEvent = PauseTimelineEvent;

		return playable;
	}
}

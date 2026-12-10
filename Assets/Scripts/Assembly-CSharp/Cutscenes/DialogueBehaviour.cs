using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Playables;

/// <summary>Timeline playable behaviour that raises its dialogue channel once per clip, then signals pause or line-end when the clip finishes.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
[Serializable]
public class DialogueBehaviour : PlayableBehaviour
{
	[SerializeField]
	private LocalizedString _dialogueLine;

	[SerializeField]
	private ActorSO _actor;

	/// <summary>When true, firing PauseTimelineEvent halts the timeline instead of signalling LineEndedEvent.</summary>
	[SerializeField]
	private bool _pauseWhenClipEnds;

	[SerializeField]
	public VoidEventChannelSO LineEndedEvent;

	/// <summary>Injected by DialogueClip.CreatePlayable to broadcast the line and speaker.</summary>
	[HideInInspector]
	public DialogueLineChannelSO PlayDialogueEvent;

	[HideInInspector]
	public VoidEventChannelSO PauseTimelineEvent;

	/// <summary>Guards against re-raising the dialogue channel on subsequent frames.</summary>
	private bool _dialoguePlayed;

	/// <summary>Raises PlayDialogueEvent with the configured line and actor at most once while the graph plays.</summary>
	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (_dialoguePlayed || !Application.isPlaying)
		{
			return;
		}
		if (!playable.GetGraph().IsPlaying())
		{
			return;
		}
		if (_dialogueLine != null && _actor != null)
		{
			if (PlayDialogueEvent != null)
			{
				PlayDialogueEvent.RaiseEvent(_dialogueLine, _actor);
			}
			_dialoguePlayed = true;
			return;
		}
		Debug.LogWarning("This clip contains no DialogueLine");
	}

	/// <summary>Fires the pause or line-ended event only after dialogue played and before the root playable completes.</summary>
	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (!playable.GetGraph().IsPlaying())
		{
			return;
		}
		if (playable.GetGraph().GetRootPlayable(0).IsDone() || !_dialoguePlayed)
		{
			return;
		}
		if (_pauseWhenClipEnds)
		{
			if (PauseTimelineEvent != null)
			{
				PauseTimelineEvent.OnEventRaised();
			}
		}
		else
		{
			LineEndedEvent.OnEventRaised?.Invoke();
		}
	}
}

using UnityEngine;
using UnityEngine.Playables;

/// <summary>Scene trigger that forwards its PlayableDirector to a director event channel when the attached void cutscene channel fires, either on Start or on trigger entry.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class CutsceneTrigger : MonoBehaviour
{
	/// <summary>If set, the cached PlayableDirector is raised on the cutscene channel during Start.</summary>
	[SerializeField]
	private bool _playOnStart;

	/// <summary>If set, this component destroys itself after handling one specific-cutscene request.</summary>
	[SerializeField]
	private bool _playOnce;

	/// <summary>Optional quest manager; on Start the director plays automatically when it reports a new game.</summary>
	[SerializeField]
	private QuestManagerSO _questManager;

	/// <summary>Void channel both requested by OnTriggerEnter and subscribed to for handling cutscene playbacks.</summary>
	[SerializeField]
	private VoidEventChannelSO _playSpeceficCutscene;

	/// <summary>Director event channel raised with the cached PlayableDirector so listeners can start playback.</summary>
	[SerializeField]
	private PlayableDirectorChannelSO _playCutsceneEvent;

	/// <summary>PlayableDirector cached from this GameObject in Start and passed to the director channel.</summary>
	private PlayableDirector _playableDirector;

	private void Start()
	{
		_playableDirector = GetComponent<PlayableDirector>();
		if (_playOnStart && _playCutsceneEvent != null)
		{
			_playCutsceneEvent.OnEventRaised?.Invoke(_playableDirector);
		}
		if ((bool)_questManager && _questManager.IsNewGame())
		{
			_playableDirector.Play();
		}
	}

	private void OnEnable()
	{
		_playSpeceficCutscene.OnEventRaised += PlaySpecificCutscene;
	}

	private void OnDisable()
	{
		_playSpeceficCutscene.OnEventRaised -= PlaySpecificCutscene;
	}

	/// <summary>Raises the director channel with the cached director, then removes this trigger when play-once is enabled.</summary>
	private void PlaySpecificCutscene()
	{
		if (_playCutsceneEvent != null)
		{
			_playCutsceneEvent.OnEventRaised?.Invoke(_playableDirector);
		}
		if (_playOnce)
		{
			Destroy(this);
		}
	}

	/// <summary>Requests a specific cutscene by raising the void cutscene channel; the collider argument is unused.</summary>
	private void OnTriggerEnter(Collider other)
	{
		_playSpeceficCutscene.OnEventRaised?.Invoke();
	}
}

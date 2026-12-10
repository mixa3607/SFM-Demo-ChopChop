using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Playables;

/// <summary>Drives timeline cutscenes and their dialogue, toggling GameState between Cutscene and Gameplay and pausing the active PlayableDirector while a dialogue line is shown.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class CutsceneManager : MonoBehaviour
{
	[SerializeField]
	private DialogueManager _dialogueManager;

	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private GameStateSO _gameState;

	/// <summary>Channel that supplies the PlayableDirector to start when a cutscene is requested.</summary>
	[SerializeField]
	private PlayableDirectorChannelSO _playCutsceneEvent;

	/// <summary>Channel carrying a localized dialogue line and speaker to display during a cutscene.</summary>
	[SerializeField]
	public DialogueLineChannelSO _playDialogueEvent;

	/// <summary>Channel that freezes the active timeline at speed 0 until the player advances input.</summary>
	[SerializeField]
	public VoidEventChannelSO _pauseTimelineEvent;

	/// <summary>Channel raised when a dialogue line finishes, closing the current cutscene dialogue.</summary>
	[SerializeField]
	public VoidEventChannelSO _onLineEndedEvent;

	private PlayableDirector _activePlayableDirector;

	/// <summary>Whether the active timeline was paused awaiting the next player advance input.</summary>
	private bool _isPaused;

	private bool IsCutscenePlaying
	{
		get
		{
			return _activePlayableDirector.playableGraph.GetRootPlayable(0).GetSpeed() != 0.0;
		}
	}

	private void OnEnable()
	{
		_inputReader.AdvanceDialogueEvent += OnAdvance;
	}

	private void OnDisable()
	{
		_inputReader.AdvanceDialogueEvent -= OnAdvance;
	}

	private void Start()
	{
		_playCutsceneEvent.OnEventRaised += PlayCutscene;
		_playDialogueEvent.OnEventRaised += PlayDialogueFromClip;
		_pauseTimelineEvent.OnEventRaised += PauseTimeline;
		_onLineEndedEvent.OnEventRaised += LineEnded;
	}

	/// <summary>Enables dialogue input, switches to the Cutscene state, and plays the given director while subscribing to its stopped event.</summary>
	private void PlayCutscene(PlayableDirector activePlayableDirector)
	{
		_inputReader.EnableDialogueInput();
		_gameState.UpdateGameState(GameState.Cutscene);
		_activePlayableDirector = activePlayableDirector;
		_isPaused = false;
		_activePlayableDirector.Play();
		_activePlayableDirector.stopped += HandleDirectorStopped;
	}

	private void CutsceneEnded()
	{
		if (_activePlayableDirector != null)
		{
			_activePlayableDirector.stopped -= HandleDirectorStopped;
		}
		_gameState.UpdateGameState(GameState.Gameplay);
		_inputReader.EnableGameplayInput();
		_dialogueManager.CutsceneDialogueEnded();
	}

	public void LineEnded()
	{
		_dialogueManager.CutsceneDialogueEnded();
	}

	private void HandleDirectorStopped(PlayableDirector director)
	{
		CutsceneEnded();
	}

	private void PlayDialogueFromClip(LocalizedString dialogueLine, ActorSO actor)
	{
		_dialogueManager.DisplayDialogueLine(dialogueLine, actor);
	}

	/// <summary>When paused, restores timeline speed to 1 and ends the cutscene dialogue on player advance input.</summary>
	private void OnAdvance()
	{
		if (_isPaused)
		{
			_isPaused = false;
			_activePlayableDirector.playableGraph.GetRootPlayable(0).SetSpeed(1.0);
			_dialogueManager.CutsceneDialogueEnded();
		}
	}

	/// <summary>Freezes the active timeline at speed 0 so the pending dialogue line stays visible.</summary>
	private void PauseTimeline()
	{
		_isPaused = true;
		_activePlayableDirector.playableGraph.GetRootPlayable(0).SetSpeed(0.0);
	}

	private void ResumeTimeline()
	{
		_isPaused = false;
		_activePlayableDirector.playableGraph.GetRootPlayable(0).SetSpeed(1.0);
	}
}

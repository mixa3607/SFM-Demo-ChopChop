using UnityEngine;
using UnityEngine.Playables;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class CutsceneTrigger : MonoBehaviour
{
	[SerializeField]
	private bool _playOnStart;

	[SerializeField]
	private bool _playOnce;

	[SerializeField]
	private QuestManagerSO _questManager;

	[SerializeField]
	private VoidEventChannelSO _playSpeceficCutscene;

	[SerializeField]
	private PlayableDirectorChannelSO _playCutsceneEvent;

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

	private void OnTriggerEnter(Collider other)
	{
		_playSpeceficCutscene.OnEventRaised?.Invoke();
	}
}

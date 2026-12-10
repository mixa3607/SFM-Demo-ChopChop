using UnityEngine;

/// <summary>Applies the configured AudioConfigurationSO volume to the sibling AudioSource whenever the onCutsceneStart channel fires.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class CutsceneAudioConfigSetter : MonoBehaviour
{
	/// <summary>Audio configuration whose Volume is copied onto this object's AudioSource at cutscene start.</summary>
	[SerializeField]
	private AudioConfigurationSO _audioConfig;

	/// <summary>Event channel raised when a cutscene begins; SetVolume is subscribed while this component is enabled.</summary>
	[SerializeField]
	private VoidEventChannelSO onCutsceneStart;

	private void OnEnable()
	{
		onCutsceneStart.OnEventRaised += SetVolume;
	}

	private void OnDestroy()
	{
		onCutsceneStart.OnEventRaised -= SetVolume;
	}

	private void SetVolume()
	{
		AudioSource audioSource = GetComponent<AudioSource>();
		audioSource.volume = _audioConfig.Volume;
	}
}

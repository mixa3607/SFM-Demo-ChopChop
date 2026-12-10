using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class CutsceneAudioConfigSetter : MonoBehaviour
{
	[SerializeField]
	private AudioConfigurationSO _audioConfig;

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

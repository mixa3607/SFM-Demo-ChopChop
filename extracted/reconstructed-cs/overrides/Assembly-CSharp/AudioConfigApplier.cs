using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class AudioConfigApplier : MonoBehaviour
{
	public AudioConfigurationSO config;

	private void OnValidate()
	{
		ConfigureAudioSource();
	}

	private void Start()
	{
		ConfigureAudioSource();
	}

	private void ConfigureAudioSource()
	{
		if (config != null)
		{
			AudioSource component = GetComponent<AudioSource>();
			config.ApplyTo(component);
		}
	}
}

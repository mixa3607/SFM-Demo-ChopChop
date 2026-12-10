using UnityEngine;

/// <summary>Copies an AudioConfigurationSO onto the AudioSource on the same GameObject, both in the editor and at runtime.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class AudioConfigApplier : MonoBehaviour
{
	/// <summary>Audio settings asset whose values are pushed to the sibling AudioSource; nothing is applied when null.</summary>
	public AudioConfigurationSO config;

	/// <summary>Re-applies the configuration in the editor whenever this component or its config changes.</summary>
	private void OnValidate()
	{
		ConfigureAudioSource();
	}

	private void Start()
	{
		ConfigureAudioSource();
	}

	/// <summary>Applies the config to the AudioSource on this GameObject, if one exists.</summary>
	private void ConfigureAudioSource()
	{
		if (config != null)
		{
			AudioSource component = GetComponent<AudioSource>();
			config.ApplyTo(component);
		}
	}
}

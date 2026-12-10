using UnityEngine;
using UnityEngine.Audio;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 1)]
[CreateAssetMenu]
public class AudioConfigurationSO : ScriptableObject
{
	private enum PriorityLevel
	{
		Highest = 0,
		High = 64,
		Standard = 128,
		Low = 194,
		VeryLow = 256
	}

	public AudioMixerGroup OutputAudioMixerGroup;

	[SerializeField]
	private PriorityLevel _priorityLevel = PriorityLevel.Standard;

	public bool Mute;

	public float Volume = 1f;

	public float Pitch = 1f;

	public float PanStereo;

	public float ReverbZoneMix = 1f;

	public float SpatialBlend = 1f;

	public AudioRolloffMode RolloffMode;

	public float MinDistance = 0.1f;

	public float MaxDistance = 50f;

	public int Spread;

	public float DopplerLevel = 1f;

	public bool BypassEffects;

	public bool BypassListenerEffects;

	public bool BypassReverbZones;

	public bool IgnoreListenerVolume;

	public bool IgnoreListenerPause;

	[HideInInspector]
	public int Priority
	{
		get
		{
			return (int)_priorityLevel;
		}
		set
		{
			_priorityLevel = (PriorityLevel)value;
		}
	}

	public void ApplyTo(AudioSource audioSource)
	{
		audioSource.outputAudioMixerGroup = OutputAudioMixerGroup;
		audioSource.mute = Mute;
		audioSource.bypassEffects = BypassEffects;
		audioSource.bypassListenerEffects = BypassListenerEffects;
		audioSource.bypassReverbZones = BypassReverbZones;
		audioSource.priority = (int)_priorityLevel;
		audioSource.volume = Volume;
		audioSource.pitch = Pitch;
		audioSource.panStereo = PanStereo;
		audioSource.spatialBlend = SpatialBlend;
		audioSource.reverbZoneMix = ReverbZoneMix;
		audioSource.dopplerLevel = DopplerLevel;
		audioSource.spread = Spread;
		audioSource.rolloffMode = RolloffMode;
		audioSource.minDistance = MinDistance;
		audioSource.maxDistance = MaxDistance;
		audioSource.ignoreListenerVolume = IgnoreListenerVolume;
		audioSource.ignoreListenerPause = IgnoreListenerPause;
	}
}

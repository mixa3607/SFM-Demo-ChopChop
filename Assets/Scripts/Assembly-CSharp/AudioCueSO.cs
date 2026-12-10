using UnityEngine;

/// <summary>ScriptableObject audio cue that resolves one clip per clip group and is raised through audio event channels such as AudioCueEventChannelSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
[CreateAssetMenu]
public class AudioCueSO : ScriptableObject
{
	/// <summary>When true, the played clip should loop while the sound emitter remains active.</summary>
	public bool looping;

	/// <summary>Parallel clip groups, each contributing one clip per playback to form the cue's layered result.</summary>
	[SerializeField]
	private AudioClipsGroup[] _audioClipGroups;

	/// <summary>Advances every clip group's sequence and returns one selected clip per group; allocation length matches the group count.</summary>
	public AudioClip[] GetClips()
	{
		AudioClipsGroup[] audioClipGroups = _audioClipGroups;
		AudioClip[] clips = new AudioClip[audioClipGroups.Length];
		for (int i = 0; i < audioClipGroups.Length; i++)
		{
			clips[i] = audioClipGroups[i].GetNextClip();
		}
		return clips;
	}
}

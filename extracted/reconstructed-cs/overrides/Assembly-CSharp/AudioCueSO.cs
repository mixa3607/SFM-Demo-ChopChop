using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
[CreateAssetMenu]
public class AudioCueSO : ScriptableObject
{
	public bool looping;

	[SerializeField]
	private AudioClipsGroup[] _audioClipGroups;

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

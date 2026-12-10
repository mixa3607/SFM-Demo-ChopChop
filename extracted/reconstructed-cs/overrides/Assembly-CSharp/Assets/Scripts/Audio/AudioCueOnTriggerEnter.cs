using UnityEngine;

namespace Assets.Scripts.Audio;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class AudioCueOnTriggerEnter : MonoBehaviour
{
	[SerializeField]
	private string _tagToDetect = "Player";

	private void OnTriggerEnter(Collider other)
	{
		GameObject gameObject = other.gameObject;
		if (gameObject.CompareTag(_tagToDetect))
		{
			AudioCue component = GetComponent<AudioCue>();
			component.PlayAudioCue();
		}
	}
}

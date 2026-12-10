using UnityEngine;

namespace Assets.Scripts.Audio
{
	/// <summary>Plays the sibling AudioCue when a Collider whose GameObject matches the configured tag enters this trigger volume.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
	public class AudioCueOnTriggerEnter : MonoBehaviour
	{
		/// <summary>Tag required on the entering collider's GameObject for the cue to play; defaults to "Player".</summary>
		[SerializeField]
		private string _tagToDetect = "Player";
	
		/// <summary>Plays the attached AudioCue once when a collider bearing the configured tag enters the trigger.</summary>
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
	
}
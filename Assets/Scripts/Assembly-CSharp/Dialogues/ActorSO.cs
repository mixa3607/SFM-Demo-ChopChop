using UnityEngine;
using UnityEngine.Localization;

/// <summary>ScriptableObject identifying a dialogue actor by ActorID and its localized display name, used to resolve the speaker for each dialogue line.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class ActorSO : ScriptableObject
{
	/// <summary>Identifier matched against Line.Actor to look up the speaking actor in DialogueManager.</summary>
	[SerializeField]
	private ActorID _actorId;

	/// <summary>Localized display name shown for this actor in the dialogue UI.</summary>
	[SerializeField]
	private LocalizedString _actorName;

	public ActorID ActorId => _actorId;

	public LocalizedString ActorName => _actorName;
}

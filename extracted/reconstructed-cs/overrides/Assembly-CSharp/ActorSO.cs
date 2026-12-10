using UnityEngine;
using UnityEngine.Localization;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class ActorSO : ScriptableObject
{
	[SerializeField]
	private ActorID _actorId;

	[SerializeField]
	private LocalizedString _actorName;

	public ActorID ActorId => _actorId;

	public LocalizedString ActorName => _actorName;
}

using UnityEngine;

/// <summary>Base ScriptableObject for game data assets (items, quests, steps) that carries a serialized GUID for stable asset identity.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
public class SerializableScriptableObject : ScriptableObject
{
	/// <summary>Persistent asset identifier, hidden from the inspector and exposed read-only through Guid.</summary>
	[SerializeField]
	[HideInInspector]
	private string _guid;

	public string Guid => _guid;
}

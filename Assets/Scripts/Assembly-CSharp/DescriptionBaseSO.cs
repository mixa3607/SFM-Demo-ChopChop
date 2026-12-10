using UnityEngine;

/// <summary>ScriptableObject base for assets that carry an inspector-editable designer description; extended by data assets such as GameSceneSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
public class DescriptionBaseSO : SerializableScriptableObject
{
	/// <summary>Free-form designer note shown in the inspector via a multi-line text area.</summary>
	[TextArea]
	public string description;
}

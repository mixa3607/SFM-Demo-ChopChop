using UnityEngine;

/// <summary>Scene-persistent ScriptableObject holding the most recently traversed path so location entrances can pick the matching transition camera.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
public class PathStorageSO : DescriptionBaseSO
{
	/// <summary>Last PathSO traversed, written by LocationExit and FallCatcher and compared by LocationEntrance in Awake to select its camera shot.</summary>
	[Space]
	[ReadOnly]
	public PathSO lastPathTaken;
}

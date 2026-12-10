using UnityEngine;

/// <summary>NPC movement config consumed by RoamingMovementAction to pick roaming targets within a radius around either the spawn point or a custom center.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class RoamingAroundCenterConfigSO : NPCMovementConfigSO
{
	/// <summary>When true the roaming center is the NPC's spawn position; otherwise _customCenter is used.</summary>
	[SerializeField]
	private bool _fromSpawningPoint = true;

	/// <summary>World-space center for roaming targets, used only when FromSpawningPoint is false.</summary>
	[SerializeField]
	private Vector3 _customCenter;

	/// <summary>Maximum roam distance from the center; targets are chosen between half and the full radius.</summary>
	[SerializeField]
	private float _radius;

	public bool FromSpawningPoint => _fromSpawningPoint;

	public Vector3 CustomCenter => _customCenter;

	public float Radius => _radius;
}

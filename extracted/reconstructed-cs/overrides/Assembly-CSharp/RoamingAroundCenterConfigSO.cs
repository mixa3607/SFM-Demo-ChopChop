using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class RoamingAroundCenterConfigSO : NPCMovementConfigSO
{
	[SerializeField]
	private bool _fromSpawningPoint = true;

	[SerializeField]
	private Vector3 _customCenter;

	[SerializeField]
	private float _radius;

	public bool FromSpawningPoint => _fromSpawningPoint;

	public Vector3 CustomCenter => _customCenter;

	public float Radius => _radius;
}

using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class NPCMovementConfigSO : ScriptableObject
{
	[SerializeField]
	private float _stopDuration;

	[SerializeField]
	private float _speed;

	public float Speed => _speed;

	public float StopDuration => _stopDuration;
}

using UnityEngine;

/// <summary>Base ScriptableObject asset holding the shared speed and stop duration for an NPC movement strategy, consumed via NPCMovement.NPCMovementConfig.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class NPCMovementConfigSO : ScriptableObject
{
	/// <summary>Seconds the NPC pauses at a destination before moving on.</summary>
	[SerializeField]
	private float _stopDuration;

	/// <summary>Movement speed in units per second used by the NPC's NavMeshAgent.</summary>
	[SerializeField]
	private float _speed;

	public float Speed => _speed;

	public float StopDuration => _stopDuration;
}

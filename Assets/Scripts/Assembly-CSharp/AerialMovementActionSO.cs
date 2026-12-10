using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject holding the tuning values used by AerialMovementAction to move the protagonist horizontally while airborne.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class AerialMovementActionSO : StateActionSO
{
	/// <summary>Maximum horizontal speed reached along a movement axis when input is fully applied.</summary>
	[SerializeField]
	private float _speed = 10f;

	/// <summary>Per-frame rate at which horizontal velocity approaches the target speed.</summary>
	[SerializeField]
	private float _acceleration = 20f;

	public float Speed => _speed;

	public float Acceleration => _acceleration;

	protected override StateAction CreateAction()
	{
		return new AerialMovementAction();
	}
}

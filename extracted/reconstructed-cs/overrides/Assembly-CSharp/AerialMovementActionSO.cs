using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class AerialMovementActionSO : StateActionSO
{
	[SerializeField]
	private float _speed = 10f;

	[SerializeField]
	private float _acceleration = 20f;

	public float Speed => _speed;

	public float Acceleration => _acceleration;

	protected override StateAction CreateAction()
	{
		return new AerialMovementAction();
	}
}

using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class ChasingTargetActionSO : StateActionSO
{
	[SerializeField]
	private TransformAnchor _targetTransform;

	[SerializeField]
	private float _chasingSpeed;

	public Vector3 TargetPosition => _targetTransform.Value.position;

	public float ChasingSpeed => _chasingSpeed;

	protected override StateAction CreateAction()
	{
		return new ChasingTargetAction();
	}
}

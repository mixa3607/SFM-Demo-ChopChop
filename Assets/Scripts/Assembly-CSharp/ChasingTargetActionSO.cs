using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject configuration consumed by ChasingTargetAction, supplying the anchor whose position to pursue and the NavMeshAgent speed to use while chasing.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class ChasingTargetActionSO : StateActionSO
{
	/// <summary>Runtime anchor whose current Value.position is set as the NavMeshAgent destination each update.</summary>
	[SerializeField]
	private TransformAnchor _targetTransform;

	/// <summary>Agent speed applied on state entry while the chase action is active.</summary>
	[SerializeField]
	private float _chasingSpeed;

	public Vector3 TargetPosition => _targetTransform.Value.position;

	public float ChasingSpeed => _chasingSpeed;

	protected override StateAction CreateAction()
	{
		return new ChasingTargetAction();
	}
}

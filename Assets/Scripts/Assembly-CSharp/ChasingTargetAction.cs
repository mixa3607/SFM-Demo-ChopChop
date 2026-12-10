using UOP1.StateMachine;
using UnityEngine;
using UnityEngine.AI;

/// <summary>State action that drives a NavMeshAgent toward the target tracked by its ChasingTargetActionSO config.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class ChasingTargetAction : StateAction
{
	private Critter _critter;

	private ChasingTargetActionSO _config;

	private NavMeshAgent _agent;

	/// <summary>Cached at Awake: whether the agent exists, is enabled, and is placed on a NavMesh, gating all steering per frame.</summary>
	private bool _isActiveAgent;

	public override void Awake(StateMachine stateMachine)
	{
		_config = (ChasingTargetActionSO)OriginSO;
		_agent = stateMachine.gameObject.GetComponent<NavMeshAgent>();
		_isActiveAgent = _agent != null && _agent.isActiveAndEnabled && _agent.isOnNavMesh;
	}

	public override void OnUpdate()
	{
		if (_isActiveAgent)
		{
			_agent.isStopped = false;
			_agent.SetDestination(_config.TargetPosition);
		}
	}

	public override void OnStateEnter()
	{
		if (_isActiveAgent)
		{
			_agent.speed = _config.ChasingSpeed;
		}
	}
}

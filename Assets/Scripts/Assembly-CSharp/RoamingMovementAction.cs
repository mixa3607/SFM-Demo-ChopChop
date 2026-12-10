using UnityEngine;
using UnityEngine.AI;

/// <summary>Movement strategy that sends an NPC to random NavMesh destinations within a radius around its spawn point or a configured center.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class RoamingMovementAction : NPCMovementAction
{
	private NavMeshAgent _agent;

	/// <summary>Cached check that the NavMeshAgent is valid and on the NavMesh before any roaming commands are issued.</summary>
	private bool _isActiveAgent;

	private Vector3 _startPosition;

	private float _roamingSpeed;

	/// <summary>Maximum roam radius; each destination is chosen between half this value and the full radius from the center.</summary>
	private float _roamingDistance;

	private Vector3 _roamingTargetPosition;

	public RoamingMovementAction(RoamingAroundCenterConfigSO config, NavMeshAgent agent, Vector3 startPosition)
	{
		_agent = agent;
		_isActiveAgent = _agent != null && _agent.isActiveAndEnabled && _agent.isOnNavMesh;
		_startPosition = (config.FromSpawningPoint ? startPosition : config.CustomCenter);
		_roamingSpeed = config.Speed;
		_roamingDistance = config.Radius;
	}

	public override void OnUpdate()
	{
	}

	public override void OnStateEnter()
	{
		if (_isActiveAgent)
		{
			_roamingTargetPosition = GetRoamingPositionAroundPosition(_startPosition);
			_agent.speed = _roamingSpeed;
			_agent.isStopped = false;
			_agent.SetDestination(_roamingTargetPosition);
		}
	}

	public override void OnStateExit()
	{
	}

	/// <summary>Returns a random point 50%-100% of the roam radius away from the given center on the horizontal plane.</summary>
	private Vector3 GetRoamingPositionAroundPosition(Vector3 position)
	{
		Vector3 value = new Vector3
		{
			x = Random.Range(-1, 1),
			y = 0f,
			z = Random.Range(-1, 1)
		};
		Vector3 direction = Vector3.Normalize(value);
		float distance = Random.Range(_roamingDistance * 0.5f, _roamingDistance);
		return position + direction * distance;
	}
}

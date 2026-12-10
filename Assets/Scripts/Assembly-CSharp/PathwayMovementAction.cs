using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>NPC movement strategy that drives a NavMeshAgent around a looping route of waypoints from a PathwayConfigSO, advancing one waypoint per state entry.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class PathwayMovementAction : NPCMovementAction
{
	private NavMeshAgent _agent;

	/// <summary>Whether the agent was active and positioned on the NavMesh when constructed; when false the movement methods are no-ops.</summary>
	private bool _isActiveAgent;

	private List<WaypointData> _wayppoints;

	private int _wayPointIndex;

	private float _roamingSpeed;

	public PathwayMovementAction(PathwayConfigSO config, NavMeshAgent agent)
	{
		_agent = agent;
		_isActiveAgent = _agent != null && _agent.isActiveAndEnabled && _agent.isOnNavMesh;
		_wayPointIndex = -1;
		_roamingSpeed = config.Speed;
		_wayppoints = config.Waypoints;
	}

	public override void OnUpdate()
	{
	}

	public override void OnStateEnter()
	{
		if (!_isActiveAgent)
		{
			return;
		}
		_agent.speed = _roamingSpeed;
		_agent.isStopped = false;
		_agent.SetDestination(GetNextDestination());
	}

	public override void OnStateExit()
	{
	}

	/// <summary>Advances the waypoint index cyclically and returns the next waypoint position, falling back to the agent's current position when no waypoints are configured.</summary>
	private Vector3 GetNextDestination()
	{
		Vector3 result = _agent.transform.position;
		if (_wayppoints.Count > 0)
		{
			int index = (_wayPointIndex + 1) % _wayppoints.Count;
			_wayPointIndex = index;
			result = _wayppoints[index].waypoint;
		}
		return result;
	}
}

using UOP1.StateMachine;
using UnityEngine.AI;

/// <summary>State-machine condition that evaluates true once the NavMeshAgent has arrived at or exhausted its current path.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class HasReachedWaypoint : Condition
{
	/// <summary>NavMeshAgent pulled from the state machine's GameObject and inspected for path progress.</summary>
	private NavMeshAgent _agent;

	public override void Awake(StateMachine stateMachine)
	{
		_agent = stateMachine.gameObject.GetComponent<NavMeshAgent>();
	}

	/// <summary>Returns true when the agent is not path-pending and is within stopping distance (defaulting a zero stoppingDistance to 0.1) or has finished its path while stationary.</summary>
	protected override bool Statement()
	{
		if (_agent.pathPending)
		{
			return false;
		}
		if (_agent.stoppingDistance == 0f)
		{
			_agent.stoppingDistance = 0.1f;
		}
		float remainingDistance = _agent.remainingDistance;
		if (_agent.stoppingDistance < remainingDistance)
		{
			return false;
		}
		if (!_agent.hasPath)
		{
			return true;
		}
		return _agent.velocity.sqrMagnitude == 0f;
	}
}

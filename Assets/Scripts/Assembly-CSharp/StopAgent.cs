using UOP1.StateMachine;
using UnityEngine.AI;

/// <summary>State action, instantiated by StopAgentSO, that stops the NavMeshAgent when its state is entered.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class StopAgent : StateAction
{
	private NavMeshAgent _agent;

	/// <summary>Caches whether the state machine's GameObject has a NavMeshAgent, guarding the stop call.</summary>
	private bool _agentDefined;

	public override void Awake(StateMachine stateMachine)
	{
		_agent = stateMachine.gameObject.GetComponent<NavMeshAgent>();
		_agentDefined = _agent != null;
	}

	public override void OnUpdate()
	{
	}

	public override void OnStateEnter()
	{
		if (_agentDefined)
		{
			_agent.isStopped = true;
		}
	}
}

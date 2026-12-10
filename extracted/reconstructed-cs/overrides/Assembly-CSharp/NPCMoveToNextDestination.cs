using UOP1.StateMachine;
using UnityEngine;
using UnityEngine.AI;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class NPCMoveToNextDestination : StateAction
{
	private NPCMovement _npcMovement;

	private NPCMovementConfigSO _config;

	private NPCMovementAction _action;

	private NavMeshAgent _agent;

	public override void Awake(StateMachine stateMachine)
	{
		_agent = stateMachine.GetComponent<NavMeshAgent>();
		_npcMovement = stateMachine.GetComponent<NPCMovement>();
		InitMovementStrategy(_npcMovement.NPCMovementConfig);
	}

	public override void OnStateEnter()
	{
		if (_config != _npcMovement.NPCMovementConfig)
		{
			InitMovementStrategy(_npcMovement.NPCMovementConfig);
		}
		_action.OnStateEnter();
	}

	public override void OnUpdate()
	{
		_action.OnUpdate();
	}

	public override void OnStateExit()
	{
		_action.OnStateExit();
	}

	private void InitMovementStrategy(NPCMovementConfigSO config)
	{
		_config = config;

		NPCMovementConfigSO npcMovementConfig = _npcMovement.NPCMovementConfig;
		if (npcMovementConfig is RoamingAroundCenterConfigSO roamingConfig)
		{
			_action = new RoamingMovementAction(roamingConfig, _agent, _npcMovement.transform.position);
		}
		else if (npcMovementConfig is PathwayConfigSO pathwayConfig)
		{
			_action = new PathwayMovementAction(pathwayConfig, _agent);
		}
	}
}

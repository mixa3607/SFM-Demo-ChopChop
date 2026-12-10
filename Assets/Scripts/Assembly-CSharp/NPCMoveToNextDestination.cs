using UOP1.StateMachine;
using UnityEngine;
using UnityEngine.AI;

/// <summary>State action that picks a roaming or pathway movement strategy from the NPC's current NPCMovementConfig and forwards state lifecycle calls to it.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class NPCMoveToNextDestination : StateAction
{
	private NPCMovement _npcMovement;

	/// <summary>Config the active movement strategy was built from; OnStateEnter rebuilds the strategy when the NPC's config changes.</summary>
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

	/// <summary>Creates the roaming or pathway movement action matching the config subtype, passing the NavMeshAgent and spawn position for roaming.</summary>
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

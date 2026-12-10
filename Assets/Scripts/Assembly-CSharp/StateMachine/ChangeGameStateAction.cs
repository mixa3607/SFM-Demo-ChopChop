using UOP1.StateMachine;
using UnityEngine;

/// <summary>State-machine action that transitions the shared GameStateSO, registering or clearing the owning state machine's transform as a combat alert enemy.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class ChangeGameStateAction : StateAction
{
	private GameState _newGameState;

	private GameStateSO _gameStateSO;

	private SpecificMoment _whenToRun;

	private Transform _transform;

	public ChangeGameStateAction(GameState newGameState, GameStateSO gameStateSO, StateAction.SpecificMoment whenToRun)
	{
		_newGameState = newGameState;
		_gameStateSO = gameStateSO;
		_whenToRun = whenToRun;
	}

	public override void Awake(StateMachine stateMachine)
	{
		_transform = stateMachine.transform;
	}

	/// <summary>For Combat adds this transform as an alert enemy, for Gameplay removes it, and otherwise delegates to GameStateSO.UpdateGameState.</summary>
	private void ChangeState()
	{
		if (_newGameState == GameState.Gameplay)
		{
			_gameStateSO.RemoveAlertEnemy(_transform);
		}
		else if (_newGameState == GameState.Combat)
		{
			_gameStateSO.AddAlertEnemy(_transform);
		}
		else
		{
			_gameStateSO.UpdateGameState(_newGameState);
		}
	}

	public override void OnStateEnter()
	{
		if (_whenToRun == SpecificMoment.OnStateEnter)
		{
			ChangeState();
		}
	}

	public override void OnStateExit()
	{
		if (_whenToRun == SpecificMoment.OnStateExit)
		{
			ChangeState();
		}
	}

	public override void OnUpdate()
	{
	}
}

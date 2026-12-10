using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class ChangeGameStateAction(GameState newGameState, GameStateSO gameStateSO, StateAction.SpecificMoment whenToRun) : StateAction
{
	private GameState _newGameState = newGameState;

	private GameStateSO _gameStateSO = gameStateSO;

	private SpecificMoment _whenToRun = whenToRun;

	private Transform _transform;

	public override void Awake(StateMachine stateMachine)
	{
		_transform = stateMachine.transform;
	}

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

using System.Collections.Generic;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class GameStateSO : DescriptionBaseSO
{
	[ReadOnly]
	[SerializeField]
	private GameState _currentGameState;

	[ReadOnly]
	[SerializeField]
	private GameState _previousGameState;

	[SerializeField]
	private BoolEventChannelSO _onCombatStateEvent;

	private List<Transform> _alertEnemies;

	public GameState CurrentGameState => _currentGameState;

	private void Start()
	{
		_alertEnemies = new List<Transform>();
	}

	public void AddAlertEnemy(Transform enemy)
	{
		if (!_alertEnemies.Contains(enemy))
		{
			_alertEnemies.Add(enemy);
		}
		if (_currentGameState == GameState.Combat)
		{
			return;
		}
		_onCombatStateEvent.RaiseEvent(value: true);
		_previousGameState = _currentGameState;
		_currentGameState = GameState.Combat;
	}

	public void RemoveAlertEnemy(Transform enemy)
	{
		if (!_alertEnemies.Contains(enemy))
		{
			return;
		}
		_alertEnemies.Remove(enemy);
		if (_alertEnemies.Count == 0 && _currentGameState != GameState.Gameplay)
		{
			_onCombatStateEvent.RaiseEvent(value: false);
			_previousGameState = _currentGameState;
			_currentGameState = GameState.Gameplay;
		}
	}

	public void UpdateGameState(GameState newGameState)
	{
		if (newGameState == _currentGameState)
		{
			return;
		}
		_onCombatStateEvent.RaiseEvent(newGameState == GameState.Combat);
		_previousGameState = _currentGameState;
		_currentGameState = newGameState;
	}

	public void ResetToPreviousGameState()
	{
		if (_previousGameState == _currentGameState)
		{
			return;
		}
		if (_previousGameState != GameState.Combat)
		{
			if (_currentGameState == GameState.Combat)
			{
				_onCombatStateEvent.RaiseEvent(value: true);
			}
		}
		else
		{
			_onCombatStateEvent.RaiseEvent(value: false);
		}
		GameState previousGameState = _previousGameState;
		_previousGameState = _currentGameState;
		_currentGameState = previousGameState;
	}
}

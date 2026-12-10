using System.Collections.Generic;
using UnityEngine;

/// <summary>ScriptableObject holding the active and previous GameState, deriving Combat from the set of alert enemies and broadcasting combat changes through _onCombatStateEvent.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class GameStateSO : DescriptionBaseSO
{
	/// <summary>GameState currently in effect; exposed read-only via CurrentGameState.</summary>
	[ReadOnly]
	[SerializeField]
	private GameState _currentGameState;

	/// <summary>GameState captured before the most recent transition so it can be restored by ResetToPreviousGameState.</summary>
	[ReadOnly]
	[SerializeField]
	private GameState _previousGameState;

	/// <summary>Bool event channel raised with true on entering Combat and false on leaving it.</summary>
	[SerializeField]
	private BoolEventChannelSO _onCombatStateEvent;

	/// <summary>Transforms of enemies currently alerted; the state flips into Combat while this list is non-empty.</summary>
	private List<Transform> _alertEnemies;

	public GameState CurrentGameState => _currentGameState;

	private void Start()
	{
		_alertEnemies = new List<Transform>();
	}

	/// <summary>Registers an enemy as alerted and switches to Combat (raising the combat event) if not already in Combat.</summary>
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

	/// <summary>Unregisters an alerted enemy and returns to Gameplay once no alerted enemies remain.</summary>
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

	/// <summary>Transitions to the given state, remembering the previous one and raising the combat event according to whether the new state is Combat.</summary>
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

	/// <summary>Swaps back to the previously recorded state, raising the combat event so listeners stay in sync.</summary>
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

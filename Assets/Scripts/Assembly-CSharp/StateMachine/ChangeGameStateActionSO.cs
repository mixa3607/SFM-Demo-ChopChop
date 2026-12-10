using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject authoring asset that spawns a ChangeGameStateAction to switch the shared GameStateSO to _newGameState at the configured transition moment.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
[CreateAssetMenu]
public class ChangeGameStateActionSO : StateActionSO
{
	/// <summary>Target state; Gameplay and Combat are routed through GameStateSO's alert-enemy removal/addition instead of UpdateGameState.</summary>
	[SerializeField]
	private GameState _newGameState;

	/// <summary>State-machine moment (enter or exit) at which the spawned action performs the switch.</summary>
	[SerializeField]
	private StateAction.SpecificMoment _whenToRun;

	/// <summary>Shared runtime game-state holder mutated by the spawned action.</summary>
	[SerializeField]
	private GameStateSO _gameState;

	protected override StateAction CreateAction()
	{
		return new ChangeGameStateAction(_newGameState, _gameState, _whenToRun);
	}
}

using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject condition that succeeds when GameStateSO.CurrentGameState matches the configured target state.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class IsInSpecificGameStateSO : StateConditionSO<IsInSpecificGameStateCondition>
{
	/// <summary>Target state compared against the live current state by IsInSpecificGameStateCondition.Statement.</summary>
	public GameState gameStateToCheck;

	/// <summary>Shared game-state asset whose CurrentGameState is read at condition evaluation time.</summary>
	public GameStateSO gameStateSO;

	protected override Condition CreateCondition()
	{
		return new IsInSpecificGameStateCondition();
	}
}

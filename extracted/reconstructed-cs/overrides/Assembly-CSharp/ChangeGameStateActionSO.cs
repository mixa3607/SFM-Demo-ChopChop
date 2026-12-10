using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
[CreateAssetMenu]
public class ChangeGameStateActionSO : StateActionSO
{
	[SerializeField]
	private GameState _newGameState;

	[SerializeField]
	private StateAction.SpecificMoment _whenToRun;

	[SerializeField]
	private GameStateSO _gameState;

	protected override StateAction CreateAction()
	{
		return new ChangeGameStateAction(_newGameState, _gameState, _whenToRun);
	}
}

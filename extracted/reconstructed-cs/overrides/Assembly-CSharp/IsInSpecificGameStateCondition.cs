using UOP1.StateMachine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class IsInSpecificGameStateCondition : Condition
{
	private IsInSpecificGameStateSO _originSO => (IsInSpecificGameStateSO)base.OriginSO;

	protected override bool Statement()
	{
		return _originSO.gameStateToCheck == _originSO.gameStateSO.CurrentGameState;
	}
}

using UOP1.StateMachine;

/// <summary>State machine condition that passes while the referenced GameStateSO's current state matches the configured gameStateToCheck.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class IsInSpecificGameStateCondition : Condition
{
	private IsInSpecificGameStateSO _originSO => (IsInSpecificGameStateSO)base.OriginSO;

	protected override bool Statement()
	{
		return _originSO.gameStateToCheck == _originSO.gameStateSO.CurrentGameState;
	}
}

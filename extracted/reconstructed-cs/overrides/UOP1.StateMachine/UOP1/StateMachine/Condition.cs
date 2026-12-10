using UOP1.StateMachine.ScriptableObjects;

namespace UOP1.StateMachine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-01-024Z-af443118", Notes = 0)]
public abstract class Condition : IStateComponent
{
	private bool _isCached;

	private bool _cachedStatement;

	internal StateConditionSO _originSO;

	protected StateConditionSO OriginSO => _originSO;

	protected abstract bool Statement();

	internal bool GetStatement()
	{
		if (!_isCached)
		{
			_isCached = true;
			return _cachedStatement = Statement();
		}
		return _cachedStatement;
	}

	internal void ClearStatementCache()
	{
		_isCached = false;
	}

	public virtual void Awake(StateMachine stateMachine)
	{
	}

	public virtual void OnStateEnter()
	{
	}

	public virtual void OnStateExit()
	{
	}
}

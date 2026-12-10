using UOP1.StateMachine.ScriptableObjects;

namespace UOP1.StateMachine
{
	/// <summary>Base class for per-asset condition instances created by StateConditionSO; caches the result of Statement() between cache clears.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-01-024Z-af443118", Notes = 0)]
	public abstract class Condition : IStateComponent
	{
		/// <summary>Whether Statement() has already been evaluated, making _cachedStatement the authoritative result.</summary>
		private bool _isCached;
	
		private bool _cachedStatement;
	
		/// <summary>ScriptableObject asset that created this instance; assigned by StateConditionSO.GetCondition and exposed as OriginSO.</summary>
		internal StateConditionSO _originSO;
	
		protected StateConditionSO OriginSO => _originSO;
	
		/// <summary>Evaluates the condition's raw boolean result; implemented by concrete condition subclasses.</summary>
		protected abstract bool Statement();
	
		/// <summary>Returns the cached result, evaluating Statement() only on the first call after the cache is cleared.</summary>
		internal bool GetStatement()
		{
			if (!_isCached)
			{
				_isCached = true;
				return _cachedStatement = Statement();
			}
			return _cachedStatement;
		}
	
		/// <summary>Invalidates the cached result so the next GetStatement re-evaluates Statement().</summary>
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
	
}
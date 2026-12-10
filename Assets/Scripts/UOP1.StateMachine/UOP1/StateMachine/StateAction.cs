using UOP1.StateMachine.ScriptableObjects;

namespace UOP1.StateMachine
{
	/// <summary>Abstract runtime behavior attached to a state; StateActionSO creates and caches these instances, and State invokes them on enter, update, and exit.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-01-024Z-af443118", Notes = 0)]
	public abstract class StateAction : IStateComponent
	{
		public enum SpecificMoment
		{
			OnStateEnter,
			OnStateExit,
			OnUpdate
		}
	
		/// <summary>Asset that created this runtime instance, exposed to subclasses through the OriginSO property.</summary>
		internal StateActionSO _originSO;
	
		protected StateActionSO OriginSO => _originSO;
	
		public abstract void OnUpdate();
	
		/// <summary>Invoked once right after StateActionSO creates the instance, giving the action access to its owning state machine.</summary>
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
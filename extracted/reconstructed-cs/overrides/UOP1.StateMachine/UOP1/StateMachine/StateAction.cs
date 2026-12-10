using UOP1.StateMachine.ScriptableObjects;

namespace UOP1.StateMachine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-01-024Z-af443118", Notes = 0)]
public abstract class StateAction : IStateComponent
{
	public enum SpecificMoment
	{
		OnStateEnter,
		OnStateExit,
		OnUpdate
	}

	internal StateActionSO _originSO;

	protected StateActionSO OriginSO => _originSO;

	public abstract void OnUpdate();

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

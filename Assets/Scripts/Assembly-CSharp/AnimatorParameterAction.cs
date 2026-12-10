using UOP1.StateMachine;
using UnityEngine;

/// <summary>Runtime state action that writes a configured Animator parameter when the owning state is entered or exited, as directed by its AnimatorParameterActionSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class AnimatorParameterAction : StateAction
{
	private Animator _animator;

	/// <summary>Cached Animator.StringToHash of the SO's parameterName, used for all parameter writes.</summary>
	private int _parameterHash;

	private AnimatorParameterActionSO _originSO => (AnimatorParameterActionSO)OriginSO;

	public AnimatorParameterAction(int parameterHash)
	{
		_parameterHash = parameterHash;
	}

	public override void Awake(StateMachine stateMachine)
	{
		_animator = stateMachine.GetComponent<Animator>();
	}

	public override void OnStateEnter()
	{
		if (_originSO.whenToRun == SpecificMoment.OnStateEnter)
		{
			SetParameter();
		}
	}

	public override void OnStateExit()
	{
		if (_originSO.whenToRun == SpecificMoment.OnStateExit)
		{
			SetParameter();
		}
	}

	private void SetParameter()
	{
		AnimatorParameterActionSO originSO = _originSO;
		switch (originSO.parameterType)
		{
		case AnimatorParameterActionSO.ParameterType.Bool:
			_animator.SetBool(_parameterHash, originSO.boolValue);
			break;
		case AnimatorParameterActionSO.ParameterType.Int:
			_animator.SetInteger(_parameterHash, originSO.intValue);
			break;
		case AnimatorParameterActionSO.ParameterType.Float:
			_animator.SetFloat(_parameterHash, originSO.floatValue);
			break;
		case AnimatorParameterActionSO.ParameterType.Trigger:
			_animator.SetTrigger(_parameterHash);
			break;
		}
	}

	public override void OnUpdate()
	{
	}
}

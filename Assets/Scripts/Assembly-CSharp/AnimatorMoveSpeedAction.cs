using UOP1.StateMachine;
using UnityEngine;

/// <summary>State action that drives an animator float parameter from the protagonist's movement-input magnitude each update, wired by AnimatorMoveSpeedActionSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class AnimatorMoveSpeedAction : StateAction
{
	private Animator _animator;

	private Protagonist _protagonist;

	private int _parameterHash;

	private AnimatorParameterActionSO _originSO
	{
		get
		{
			return (AnimatorParameterActionSO)base.OriginSO;
		}
	}

	public AnimatorMoveSpeedAction(int parameterHash)
	{
		_parameterHash = parameterHash;
	}

	public override void Awake(StateMachine stateMachine)
	{
		_animator = stateMachine.GetComponent<Animator>();
		_protagonist = stateMachine.GetComponent<Protagonist>();
	}

	/// <summary>Feeds the current movement-input magnitude into the hashed animator float parameter so the locomotion blend reflects input intensity.</summary>
	public override void OnUpdate()
	{
		float magnitude = _protagonist.movementInput.magnitude;
		_animator.SetFloat(_parameterHash, magnitude);
	}
}

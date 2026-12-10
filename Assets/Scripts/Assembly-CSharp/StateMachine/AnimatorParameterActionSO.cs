using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject action that writes a configured Animator parameter when its owning state is entered or exited.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
[CreateAssetMenu]
public class AnimatorParameterActionSO : StateActionSO
{
	public enum ParameterType
	{
		Bool,
		Int,
		Float,
		Trigger
	}

	/// <summary>Selects which Animator setter (bool, int, float, or trigger) is used; trigger ignores the stored value fields.</summary>
	public ParameterType parameterType;

	/// <summary>Animator parameter name, hashed once in CreateAction and forwarded to the runtime action.</summary>
	public string parameterName;

	public bool boolValue;

	public int intValue;

	public float floatValue;

	/// <summary>State lifecycle moment at which the runtime action applies the parameter.</summary>
	public StateAction.SpecificMoment whenToRun;

	protected override StateAction CreateAction()
	{
		return new AnimatorParameterAction(Animator.StringToHash(parameterName));
	}
}

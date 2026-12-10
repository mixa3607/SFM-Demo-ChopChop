using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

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

	public ParameterType parameterType;

	public string parameterName;

	public bool boolValue;

	public int intValue;

	public float floatValue;

	public StateAction.SpecificMoment whenToRun;

	protected override StateAction CreateAction()
	{
		return new AnimatorParameterAction(Animator.StringToHash(parameterName));
	}
}

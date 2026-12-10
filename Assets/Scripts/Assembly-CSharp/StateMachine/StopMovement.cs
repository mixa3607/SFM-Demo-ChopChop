using UOP1.StateMachine;
using UnityEngine;

/// <summary>State action that zeroes the protagonist's movement vector at the moment configured on its owning StopMovementActionSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class StopMovement : StateAction
{
	private Protagonist _protagonist;

	/// <summary>Typed view of the base origin SO, exposing the Moment that selects which state callback applies the stop.</summary>
	private new StopMovementActionSO OriginSO => (StopMovementActionSO)base.OriginSO;

	public override void Awake(StateMachine stateMachine)
	{
		_protagonist = stateMachine.GetComponent<Protagonist>();
	}

	public override void OnUpdate()
	{
		if (OriginSO.Moment == SpecificMoment.OnUpdate)
		{
			_protagonist.movementVector = Vector3.zero;
		}
	}

	public override void OnStateEnter()
	{
		if (OriginSO.Moment == SpecificMoment.OnStateEnter)
		{
			_protagonist.movementVector = Vector3.zero;
		}
	}

	public override void OnStateExit()
	{
		if (OriginSO.Moment == SpecificMoment.OnStateExit)
		{
			_protagonist.movementVector = Vector3.zero;
		}
	}
}

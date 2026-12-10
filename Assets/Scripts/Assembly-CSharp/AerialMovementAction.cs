using UOP1.StateMachine;
using UnityEngine;

/// <summary>State action that drives the Protagonist's airborne velocity: accelerates each horizontal axis toward the input-scaled target speed from AerialMovementActionSO and decays it with air resistance when input stops.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class AerialMovementAction : StateAction
{
	private Protagonist _protagonist;

	private new AerialMovementActionSO OriginSO => (AerialMovementActionSO)base.OriginSO;

	public override void Awake(StateMachine stateMachine)
	{
		_protagonist = stateMachine.GetComponent<Protagonist>();
	}

	public override void OnUpdate()
	{
		Vector3 movementVector = _protagonist.movementVector;
		float xAxisInput = _protagonist.movementInput.x;
		float zAxisInput = _protagonist.movementInput.z;
		float speed = OriginSO.Speed;
		float acceleration = OriginSO.Acceleration;

		SetVelocityPerAxis(ref movementVector.x, xAxisInput, acceleration, speed);
		SetVelocityPerAxis(ref movementVector.z, zAxisInput, acceleration, speed);

		_protagonist.movementVector = movementVector;
	}

	/// <summary>Accelerates a single velocity axis toward the input-scaled target speed, clamping the result to that magnitude; applies air resistance instead when there is no input or the axis is already decelerating.</summary>
	private void SetVelocityPerAxis(ref float currentAxisSpeed, float axisInput, float acceleration, float targetSpeed)
	{
		if (axisInput == 0f)
		{
			if (currentAxisSpeed != 0f)
			{
				ApplyAirResistance(ref currentAxisSpeed);
			}
			return;
		}

		float currentSpeedSign = currentAxisSpeed >= 0f ? 1f : -1f;
		float inputSign = axisInput >= 0f ? 1f : -1f;
		float targetAxisSpeed = targetSpeed * Mathf.Abs(axisInput);

		if (currentSpeedSign == inputSign && targetAxisSpeed <= Mathf.Abs(currentAxisSpeed))
		{
			ApplyAirResistance(ref currentAxisSpeed);
			return;
		}

		float newAxisSpeed = currentAxisSpeed + axisInput * acceleration;
		if (-targetAxisSpeed > newAxisSpeed)
		{
			newAxisSpeed = -targetAxisSpeed;
		}
		else if (newAxisSpeed > targetAxisSpeed)
		{
			newAxisSpeed = targetAxisSpeed;
		}
		currentAxisSpeed = newAxisSpeed;
	}

	/// <summary>Decays an axis speed by Protagonist.AIR_RESISTANCE per second, snapping it to zero when the decay would cross the sign.</summary>
	private void ApplyAirResistance(ref float value)
	{
		float sign = value >= 0f ? 1f : -1f;
		value -= Time.deltaTime * (sign * Protagonist.AIR_RESISTANCE);
		float newSign = value >= 0f ? 1f : -1f;
		if (newSign != sign)
		{
			value = 0f;
		}
	}
}

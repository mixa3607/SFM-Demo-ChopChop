using UOP1.StateMachine;
using UnityEngine;

/// <summary>State action that steers the protagonist's transform toward its horizontal movement direction, using the turn smoothing time configured on the paired RotateActionSO.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 1)]
public class RotateAction : StateAction
{
	/// <summary>Squared horizontal movement magnitude below which the protagonist keeps its current facing.</summary>
	private const float ROTATION_TRESHOLD = 0.02f;

	private Protagonist _protagonistScript;

	private Transform _transform;

	/// <summary>SmoothDamp velocity state for yaw rotation, carried across frames to keep turning continuous.</summary>
	private float _turnSmoothSpeed;

	private RotateActionSO _originSO => (RotateActionSO)OriginSO;

	public override void Awake(StateMachine stateMachine)
	{
		_protagonistScript = stateMachine.GetComponent<Protagonist>();
		_transform = stateMachine.GetComponent<Transform>();
	}

	/// <summary>Wraps the signed yaw error into [-180, 180] degrees and applies a SmoothDamp-rotated yaw scaled by the world up axis.</summary>
	public override void OnUpdate()
	{
		Protagonist protagonist = _protagonistScript;
		float movementSqrMagnitude = protagonist.movementVector.x * protagonist.movementVector.x + protagonist.movementVector.z * protagonist.movementVector.z;
		if (movementSqrMagnitude < ROTATION_TRESHOLD)
		{
			return;
		}

		float targetAngle = Mathf.Atan2(protagonist.movementVector.x, protagonist.movementVector.z);
		Transform transform = _transform;
		Vector3 up = Vector3.up;
		float currentAngle = transform.rotation.eulerAngles.y;
		RotateActionSO originSO = _originSO;

		float deltaTime = Time.deltaTime;
		float angleDifference = targetAngle * 57.29578f - currentAngle;
		angleDifference -= Mathf.Floor(angleDifference / 360f) * 360f;
		if (angleDifference < 0f)
		{
			angleDifference = 0f;
		}
		else if (angleDifference > 360f)
		{
			angleDifference = 360f;
		}
		if (angleDifference > 180f)
		{
			angleDifference -= 360f;
		}

		float smoothedAngle = Mathf.SmoothDamp(currentAngle, angleDifference + currentAngle, ref _turnSmoothSpeed, originSO.turnSmoothTime, float.PositiveInfinity, deltaTime);
		transform.eulerAngles = new Vector3(up.x * smoothedAngle, up.y * smoothedAngle, up.z * smoothedAngle);
	}
}

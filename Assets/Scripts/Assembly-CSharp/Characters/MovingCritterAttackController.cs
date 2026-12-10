using UnityEngine;

/// <summary>Drives a critter's attack lunge by steering it toward a TransformAnchor-provided player transform for a fixed duration.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class MovingCritterAttackController : MonoBehaviour
{
	/// <summary>Runtime anchor supplying the player transform whose position is the attack target.</summary>
	[SerializeField]
	private TransformAnchor _playerTransform;

	/// <summary>Multiplier applied to the player-to-critter offset to scale lunge speed.</summary>
	[SerializeField]
	private float _propelFactor = 1f;

	/// <summary>Lunge duration in seconds; also the divisor that converts distance into velocity.</summary>
	[SerializeField]
	private float _propelDuration = 0.2f;

	/// <summary>Remaining lunge time; the critter moves while this is above zero.</summary>
	private float _innerTime;

	/// <summary>Velocity applied each frame during the lunge, recomputed by SetAttackTarget.</summary>
	private Vector3 _propelTargetVector;

	/// <summary>Computes the lunge velocity toward the player, scaled by factor and inversely by duration.</summary>
	public void SetAttackTarget()
	{
		Vector3 playerPosition = _playerTransform.Value.position;
		Vector3 position = base.transform.position;
		_propelTargetVector.x = (playerPosition.x - position.x) * _propelFactor / _propelDuration;
		_propelTargetVector.y = (playerPosition.y - position.y) * _propelFactor / _propelDuration;
		_propelTargetVector.z = (playerPosition.z - position.z) * _propelFactor / _propelDuration;
	}

	/// <summary>Starts (or restarts) the lunge by resetting the remaining time to the full duration.</summary>
	public void AttackPropelTrigger()
	{
		_innerTime = _propelDuration;
	}

	/// <summary>Integrates the lunge velocity into the transform position and counts down the remaining lunge time.</summary>
	private void Update()
	{
		if (_innerTime > 0f)
		{
			Transform transform = base.transform;
			Vector3 position = transform.position;
			float deltaTime = Time.deltaTime;
			position.x += _propelTargetVector.x * deltaTime;
			position.y += _propelTargetVector.y * deltaTime;
			position.z += _propelTargetVector.z * deltaTime;
			transform.position = position;
			_innerTime -= Time.deltaTime;
		}
	}
}

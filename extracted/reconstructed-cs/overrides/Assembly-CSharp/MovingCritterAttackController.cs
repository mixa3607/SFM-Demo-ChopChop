using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class MovingCritterAttackController : MonoBehaviour
{
	[SerializeField]
	private TransformAnchor _playerTransform;

	[SerializeField]
	private float _propelFactor = 1f;

	[SerializeField]
	private float _propelDuration = 0.2f;

	private float _innerTime;

	private Vector3 _propelTargetVector;

	public void SetAttackTarget()
	{
		Vector3 playerPosition = _playerTransform.Value.position;
		Vector3 position = base.transform.position;
		_propelTargetVector.x = (playerPosition.x - position.x) * _propelFactor / _propelDuration;
		_propelTargetVector.y = (playerPosition.y - position.y) * _propelFactor / _propelDuration;
		_propelTargetVector.z = (playerPosition.z - position.z) * _propelFactor / _propelDuration;
	}

	public void AttackPropelTrigger()
	{
		_innerTime = _propelDuration;
	}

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

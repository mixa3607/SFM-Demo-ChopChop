using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class PlayLandParticlesAction : StateAction
{
	private PlayerEffectController _dustController;

	private Transform _transform;

	private CharacterController _characterController;

	private float _coolDown = 0.3f;

	private float t;

	private float _fallStartY;

	private float _fallEndY;

	private float _maxFallDistance = 4f;

	public override void Awake(StateMachine stateMachine)
	{
		_dustController = stateMachine.GetComponent<PlayerEffectController>();
		_transform = stateMachine.transform;
		_characterController = stateMachine.GetComponent<CharacterController>();
	}

	public override void OnStateEnter()
	{
		_fallStartY = _transform.position.y;
	}

	public override void OnStateExit()
	{
		float endY = _transform.position.y;
		float fallDistance = Mathf.Abs(_fallStartY - endY);
		_fallEndY = endY;
		float intensity = 0f;
		if (_maxFallDistance != 0f)
		{
			float normalizedDistance = fallDistance / _maxFallDistance;
			if (normalizedDistance >= 0f)
			{
				intensity = Mathf.Min(normalizedDistance, 1f);
			}
		}
		if (Time.time >= t + _coolDown && _characterController.isGrounded)
		{
			_dustController.PlayLandParticles(intensity);
			t = Time.time;
		}
	}

	public override void OnUpdate()
	{
	}
}

using UOP1.StateMachine;
using UnityEngine;

/// <summary>State action that, on exiting a falling state while grounded, scales the player's land-dust particle intensity by fall distance and plays it through PlayerEffectController.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class PlayLandParticlesAction : StateAction
{
	private PlayerEffectController _dustController;

	private Transform _transform;

	private CharacterController _characterController;

	/// <summary>Minimum seconds between land-particle bursts, preventing repeated triggers during rapid state exits.</summary>
	private float _coolDown = 0.3f;

	/// <summary>Timestamp of the last land-particle burst, compared against the cooldown.</summary>
	private float t;

	private float _fallStartY;

	private float _fallEndY;

	/// <summary>Fall distance in world units that maps to full (clamped to 1) land-particle intensity.</summary>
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

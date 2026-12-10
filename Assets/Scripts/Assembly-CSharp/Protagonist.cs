using System;
using UnityEngine;

/// <summary>Player avatar MonoBehaviour that translates InputReader events into camera-relative movement input and per-frame action input flags consumed by the state-machine actions.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class Protagonist : MonoBehaviour
{
	public const float GRAVITY_MULTIPLIER = 5f;

	public const float MAX_FALL_SPEED = -50f;

	public const float MAX_RISE_SPEED = 100f;

	public const float GRAVITY_COMEBACK_MULTIPLIER = 0.03f;

	public const float GRAVITY_DIVIDER = 0.6f;

	public const float AIR_RESISTANCE = 5f;

	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private TransformAnchor _gameplayCameraTransform;

	private Vector2 _inputVector;

	private float _previousSpeed;

	/// <summary>Latched jump request set on JumpEvent and cleared by jump/descend actions after consumption.</summary>
	[NonSerialized]
	public bool jumpInput;

	[NonSerialized]
	public bool extraActionInput;

	/// <summary>True while attack is held; caps movement speed to 0.05 and is cleared by ConsumeAttackInput.</summary>
	[NonSerialized]
	public bool attackInput;

	/// <summary>Camera-relative direction scaled by the smoothed target speed each frame; read by HorizontalMoveAction.</summary>
	[NonSerialized]
	public Vector3 movementInput;

	/// <summary>World-space velocity accumulated by state actions (e.g. horizontal move, descend) for the CharacterController.</summary>
	[NonSerialized]
	public Vector3 movementVector;

	/// <summary>Most recent CharacterController collision, inspected by head-hit and sliding conditions.</summary>
	[NonSerialized]
	public ControllerColliderHit lastHit;

	/// <summary>Tracks InputReader run start/stop events and forces movement to full speed while active.</summary>
	[NonSerialized]
	public bool isRunning;

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		lastHit = hit;
	}

	private void OnEnable()
	{
		_inputReader.JumpEvent += OnJumpInitiated;
		_inputReader.JumpCanceledEvent += OnJumpCanceled;
		_inputReader.MoveEvent += OnMove;
		_inputReader.StartedRunning += OnStartedRunning;
		_inputReader.StoppedRunning += OnStoppedRunning;
		_inputReader.AttackEvent += OnStartedAttack;
	}

	private void OnDisable()
	{
		_inputReader.JumpEvent -= OnJumpInitiated;
		_inputReader.JumpCanceledEvent -= OnJumpCanceled;
		_inputReader.MoveEvent -= OnMove;
		_inputReader.StartedRunning -= OnStartedRunning;
		_inputReader.StoppedRunning -= OnStoppedRunning;
		_inputReader.AttackEvent -= OnStartedAttack;
	}

	private void Update()
	{
		RecalculateMovement();
	}

	private void RecalculateMovement()
	{
		Vector3 moveDirection;
		if (!_gameplayCameraTransform.isSet)
		{
			Debug.LogWarning("No gameplay camera in the scene. Movement orientation will not be correct.");
			moveDirection = new Vector3(_inputVector.x, 0f, _inputVector.y);
		}
		else
		{
			Vector3 cameraForward = _gameplayCameraTransform.Value.forward;
			Vector3 cameraRight = _gameplayCameraTransform.Value.right;
			Vector3 flatRight = Vector3.Normalize(new Vector3(cameraRight.x, 0f, cameraRight.z));
			Vector3 flatForward = Vector3.Normalize(new Vector3(cameraForward.x, 0f, cameraForward.z));
			moveDirection = flatRight * _inputVector.x + flatForward * _inputVector.y;
		}

		if (_inputVector.y * _inputVector.y + _inputVector.x * _inputVector.x == 0f)
		{
			moveDirection = base.transform.forward * (moveDirection.magnitude + 0.01f);
		}

		float targetSpeed = _inputVector.magnitude;
		if (targetSpeed < 0f)
		{
			targetSpeed = 0f;
		}
		else if (targetSpeed > 1f)
		{
			targetSpeed = 1f;
		}

		if (targetSpeed > 0f)
		{
			if (isRunning)
			{
				targetSpeed = 1f;
			}
			if (attackInput)
			{
				targetSpeed = 0.05f;
			}
		}

		float speedBlend = Time.deltaTime * 4f;
		if (speedBlend < 0f)
		{
			speedBlend = 0f;
		}
		else if (speedBlend > 1f)
		{
			speedBlend = 1f;
		}

		float speed = (targetSpeed - _previousSpeed) * speedBlend + _previousSpeed;
		movementInput = Vector3.Normalize(moveDirection) * speed;
		_previousSpeed = speed;
	}

	private void OnMove(Vector2 movement)
	{
		_inputVector = movement;
	}

	private void OnJumpInitiated()
	{
		jumpInput = true;
	}

	private void OnJumpCanceled()
	{
		jumpInput = false;
	}

	private void OnStoppedRunning()
	{
		isRunning = false;
	}

	private void OnStartedRunning()
	{
		isRunning = true;
	}

	private void OnStartedAttack()
	{
		attackInput = true;
	}

	/// <summary>Clears the held attack flag once an attack action has been triggered.</summary>
	public void ConsumeAttackInput()
	{
		attackInput = false;
	}
}

using System.Collections;
using Cinemachine;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Drives the Cinemachine free-look camera from InputReader events, publishes the camera transform anchor, and routes camera-shake requests through an impulse source.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class CameraManager : MonoBehaviour
{
	public InputReader inputReader;

	public Camera mainCamera;

	public CinemachineFreeLook freeLookVCam;

	public CinemachineImpulseSource impulseSource;

	private bool _isRMBPressed;

	/// <summary>Scales the raw camera input applied to the free-look axes.</summary>
	[SerializeField]
	private float _speedMultiplier = 1f;

	[SerializeField]
	private TransformAnchor _cameraTransformAnchor;

	[SerializeField]
	private TransformAnchor _protagonistTransformAnchor;

	[SerializeField]
	private VoidEventChannelSO _camShakeEvent;

	/// <summary>Suppresses camera input for the frame right after right-mouse control is engaged, avoiding a jump on the first mouse delta.</summary>
	private bool _cameraMovementLock;

	private void OnEnable()
	{
		inputReader.CameraMoveEvent += OnCameraMove;
		inputReader.EnableMouseControlCameraEvent += OnEnableMouseControlCamera;
		inputReader.DisableMouseControlCameraEvent += OnDisableMouseControlCamera;
		_protagonistTransformAnchor.OnAnchorProvided += SetupProtagonistVirtualCamera;
		_camShakeEvent.OnEventRaised += impulseSource.GenerateImpulse;
		_cameraTransformAnchor.Provide(mainCamera.transform);
	}

	private void OnDisable()
	{
		inputReader.CameraMoveEvent -= OnCameraMove;
		inputReader.EnableMouseControlCameraEvent -= OnEnableMouseControlCamera;
		inputReader.DisableMouseControlCameraEvent -= OnDisableMouseControlCamera;
		_protagonistTransformAnchor.OnAnchorProvided -= SetupProtagonistVirtualCamera;
		_camShakeEvent.OnEventRaised -= impulseSource.GenerateImpulse;
		_cameraTransformAnchor.Unset();
	}

	private void Start()
	{
		if (_protagonistTransformAnchor.isSet)
		{
			SetupProtagonistVirtualCamera();
		}
	}

	/// <summary>Locks and hides the cursor when right-mouse camera control starts, then locks movement for the current frame.</summary>
	private void OnEnableMouseControlCamera()
	{
		_isRMBPressed = true;
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		StartCoroutine(DisableMouseControlForFrame());
	}

	private IEnumerator DisableMouseControlForFrame()
	{
		_cameraMovementLock = true;
		yield return new WaitForEndOfFrame();
		_cameraMovementLock = false;
	}

	/// <summary>Restores the cursor and zeroes the free-look axis values when right-mouse camera control ends.</summary>
	private void OnDisableMouseControlCamera()
	{
		_isRMBPressed = false;
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		freeLookVCam.m_XAxis.m_InputAxisValue = 0f;
		freeLookVCam.m_YAxis.m_InputAxisValue = 0f;
	}

	/// <summary>Applies camera input using a fixed 0.02 mouse sensitivity (only while RMB is held) or a deltaTime-scaled gamepad value.</summary>
	private void OnCameraMove(Vector2 cameraMovement, bool isDeviceMouse)
	{
		if (_cameraMovementLock)
		{
			return;
		}
		float speedFactor;
		if (isDeviceMouse)
		{
			if (!_isRMBPressed)
			{
				return;
			}
			speedFactor = 0.02f;
		}
		else
		{
			speedFactor = Time.deltaTime;
		}
		freeLookVCam.m_XAxis.m_InputAxisValue = cameraMovement.x * speedFactor * _speedMultiplier;
		freeLookVCam.m_YAxis.m_InputAxisValue = cameraMovement.y * speedFactor * _speedMultiplier;
	}

	/// <summary>Binds the free-look camera's Follow/LookAt to the supplied protagonist anchor and rewarps its target.</summary>
	public void SetupProtagonistVirtualCamera()
	{
		Transform target = _protagonistTransformAnchor.Value;
		freeLookVCam.Follow = target;
		freeLookVCam.LookAt = target;
		freeLookVCam.OnTargetObjectWarped(target, target.position - freeLookVCam.transform.position - Vector3.forward);
	}
}

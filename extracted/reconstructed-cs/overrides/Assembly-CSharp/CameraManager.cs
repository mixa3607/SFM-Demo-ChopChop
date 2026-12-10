using System.Collections;
using Cinemachine;
using UnityEngine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class CameraManager : MonoBehaviour
{
	public InputReader inputReader;

	public Camera mainCamera;

	public CinemachineFreeLook freeLookVCam;

	public CinemachineImpulseSource impulseSource;

	private bool _isRMBPressed;

	[SerializeField]
	private float _speedMultiplier = 1f;

	[SerializeField]
	private TransformAnchor _cameraTransformAnchor;

	[SerializeField]
	private TransformAnchor _protagonistTransformAnchor;

	[SerializeField]
	private VoidEventChannelSO _camShakeEvent;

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

	private void OnDisableMouseControlCamera()
	{
		_isRMBPressed = false;
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		freeLookVCam.m_XAxis.m_InputAxisValue = 0f;
		freeLookVCam.m_YAxis.m_InputAxisValue = 0f;
	}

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

	public void SetupProtagonistVirtualCamera()
	{
		Transform target = _protagonistTransformAnchor.Value;
		freeLookVCam.Follow = target;
		freeLookVCam.LookAt = target;
		freeLookVCam.OnTargetObjectWarped(target, target.position - freeLookVCam.transform.position - Vector3.forward);
	}
}

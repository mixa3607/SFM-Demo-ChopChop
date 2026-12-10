using UnityEngine;

/// <summary>Continuously spins its RectTransform around the local Z axis each frame to animate a loading spinners.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class UISpinner : MonoBehaviour
{
	/// <summary>Rotation speed in degrees per second; the negative default spins clockwise.</summary>
	[SerializeField]
	private float _rotateSpeed = -150f;

	private RectTransform _rectComponent;

	private void Start()
	{
		_rectComponent = GetComponent<RectTransform>();
	}

	private void Update()
	{
		float z = Time.deltaTime * _rotateSpeed;
		_rectComponent.Rotate(new Vector3(0f, 0f, z), Space.Self);
	}
}

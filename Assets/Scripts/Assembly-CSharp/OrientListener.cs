using UnityEngine;

/// <summary>Keeps this transform facing the camera on the horizontal plane, using the camera Transform supplied through a shared TransformAnchor.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class OrientListener : MonoBehaviour
{
	/// <summary>Runtime anchor providing the camera transform to look toward; orientation is skipped until a value is provided.</summary>
	[SerializeField]
	private TransformAnchor _cameraTransform;

	/// <summary>Aligns rotation to the camera's forward direction about world up, discarding pitch and roll so the object stays upright.</summary>
	private void LateUpdate()
	{
		if (_cameraTransform.isSet)
		{
			base.transform.rotation = Quaternion.LookRotation(_cameraTransform.Value.forward, Vector3.up);
		}
	}
}

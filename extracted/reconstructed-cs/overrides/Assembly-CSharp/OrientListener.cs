using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class OrientListener : MonoBehaviour
{
	[SerializeField]
	private TransformAnchor _cameraTransform;

	private void LateUpdate()
	{
		if (_cameraTransform.isSet)
		{
			base.transform.rotation = Quaternion.LookRotation(_cameraTransform.Value.forward, Vector3.up);
		}
	}
}

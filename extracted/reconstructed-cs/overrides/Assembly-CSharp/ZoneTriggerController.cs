using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class ZoneTriggerController : MonoBehaviour
{
	[SerializeField]
	private BoolEvent _enterZone;

	[SerializeField]
	private LayerMask _layers;

	private void OnTriggerEnter(Collider other)
	{
		if (((1 << (other.gameObject.layer & 0x1F)) & (int)_layers) != 0)
		{
			_enterZone.Invoke(true, other.gameObject);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (((1 << (other.gameObject.layer & 0x1F)) & (int)_layers) != 0)
		{
			_enterZone.Invoke(false, other.gameObject);
		}
	}
}

using UnityEngine;

/// <summary>Forwards trigger enter/exit of colliders on the configured layers to a BoolEvent carrying an enter flag and the other GameObject.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class ZoneTriggerController : MonoBehaviour
{
	/// <summary>Invoked with true on trigger enter and false on trigger exit, passing the colliding GameObject.</summary>
	[SerializeField]
	private BoolEvent _enterZone;

	/// <summary>Layer mask filter; only colliders on these layers raise events.</summary>
	[SerializeField]
	private LayerMask _layers;

	/// <summary>Raises the enter event when the collider's layer is in the mask.</summary>
	private void OnTriggerEnter(Collider other)
	{
		if (((1 << (other.gameObject.layer & 0x1F)) & (int)_layers) != 0)
		{
			_enterZone.Invoke(true, other.gameObject);
		}
	}

	/// <summary>Raises the exit event when the collider's layer is in the mask.</summary>
	private void OnTriggerExit(Collider other)
	{
		if (((1 << (other.gameObject.layer & 0x1F)) & (int)_layers) != 0)
		{
			_enterZone.Invoke(false, other.gameObject);
		}
	}
}

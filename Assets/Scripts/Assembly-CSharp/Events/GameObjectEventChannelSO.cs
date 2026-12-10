using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that broadcasts a GameObject payload to all subscribed listeners when RaiseEvent is called.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class GameObjectEventChannelSO : DescriptionBaseSO
{
	/// <summary>Listener callback invoked with the raised GameObject; publishers expose this for subscribers to register on.</summary>
	public UnityAction<GameObject> OnEventRaised;

	/// <summary>Notifies all registered listeners with the given GameObject, if any are subscribed.</summary>
	public void RaiseEvent(GameObject value)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(value);
		}
	}
}

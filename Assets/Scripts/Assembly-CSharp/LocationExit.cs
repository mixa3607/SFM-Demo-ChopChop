using UnityEngine;

/// <summary>Scene-transition trigger that records the path taken and requests loading the linked location when the player enters it.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
public class LocationExit : MonoBehaviour
{
	/// <summary>Destination scene requested through the load event channel when the player exits.</summary>
	[SerializeField]
	private GameSceneSO _locationToLoad;

	/// <summary>Path stamped into the path storage as the last path taken, so it survives the scene transition.</summary>
	[SerializeField]
	private PathSO _leadsToPath;

	/// <summary>Persistent asset that records the most recently traversed path across scene loads.</summary>
	[SerializeField]
	private PathStorageSO _pathStorage;

	/// <summary>Load event channel that dispatches the scene transition request to the scene loader.</summary>
	[SerializeField]
	private LoadEventChannelSO _locationExitLoadChannel;

	/// <summary>On player entry, records the taken path and requests the destination scene with a fade and no loading screen.</summary>
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			PathStorageSO pathStorage = _pathStorage;
			pathStorage.lastPathTaken = _leadsToPath;
			_locationExitLoadChannel.RaiseEvent(_locationToLoad, showLoadingScreen: false, fadeScreen: true);
		}
	}
}

using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
public class LocationExit : MonoBehaviour
{
	[SerializeField]
	private GameSceneSO _locationToLoad;

	[SerializeField]
	private PathSO _leadsToPath;

	[SerializeField]
	private PathStorageSO _pathStorage;

	[SerializeField]
	private LoadEventChannelSO _locationExitLoadChannel;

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

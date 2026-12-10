using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 1)]
public class FallCatcher : MonoBehaviour
{
	[SerializeField]
	private PathSO _leadsToPath;

	[SerializeField]
	private PathStorageSO _pathStorage;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			_pathStorage.lastPathTaken = _leadsToPath;
			other.GetComponent<Damageable>().Kill();
		}
	}
}

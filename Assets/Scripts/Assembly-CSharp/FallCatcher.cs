using UnityEngine;

/// <summary>Trigger volume that records the adjacent path for respawn and kills the player on entry.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 1)]
public class FallCatcher : MonoBehaviour
{
	/// <summary>Path recorded into the shared path storage so the player respawns past this fall.</summary>
	[SerializeField]
	private PathSO _leadsToPath;

	/// <summary>Shared save-state asset whose lastPathTaken is overwritten when the player falls in.</summary>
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

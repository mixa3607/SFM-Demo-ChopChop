using System;
using UnityEngine;

/// <summary>Places the protagonist at the location matching the last path taken when the scene becomes ready, then re-broadcasts the spawned transform.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class SpawnSystem : MonoBehaviour
{
	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private Protagonist _playerPrefab;

	/// <summary>Shared runtime anchor that downstream systems read to locate the active player.</summary>
	[SerializeField]
	private TransformAnchor _playerTransformAnchor;

	/// <summary>Raised with the spawned protagonist's transform so other listeners can bind to the new player instance.</summary>
	[SerializeField]
	private TransformEventChannelSO _playerInstantiatedChannel;

	/// <summary>Stores the last entrance path; null falls back to the default spawn point.</summary>
	[SerializeField]
	private PathStorageSO _pathTaken;

	/// <summary>Signals that the scene is fully loaded, triggering player spawning.</summary>
	[SerializeField]
	private VoidEventChannelSO _onSceneReady;

	/// <summary>All entrances discovered in the scene, matched against the stored path on respawn.</summary>
	private LocationEntrance[] _spawnLocations;

	private Transform _defaultSpawnPoint;

	private void Awake()
	{
		_spawnLocations = FindObjectsOfType<LocationEntrance>();
		_defaultSpawnPoint = transform.GetChild(0);
	}

	private void OnEnable()
	{
		_onSceneReady.OnEventRaised += SpawnPlayer;
	}

	private void OnDisable()
	{
		_onSceneReady.OnEventRaised -= SpawnPlayer;
		_playerTransformAnchor.Unset();
	}

	/// <summary>Returns the entrance transform whose path equals the last path taken, or the first child transform as fallback.</summary>
	private Transform GetSpawnLocation()
	{
		if (_pathTaken != null)
		{
			LocationEntrance[] spawnLocations = _spawnLocations;
			if (spawnLocations == null)
			{
				throw new ArgumentNullException("array");
			}
			int index = Array.FindIndex(spawnLocations, (LocationEntrance element) => element.EntrancePath == _pathTaken.lastPathTaken);
			if (index != -1)
			{
				return _spawnLocations[index].transform;
			}
			Debug.LogWarning("The player tried to spawn in an LocationEntry that doesn't exist, returning the default one.");
		}
		return _defaultSpawnPoint;
	}

	/// <summary>Instantiates the player prefab at the resolved spawn point, then publishes the transform and enables gameplay input.</summary>
	private void SpawnPlayer()
	{
		Transform spawnLocation = GetSpawnLocation();
		Protagonist protagonist = Instantiate(_playerPrefab, spawnLocation.position, spawnLocation.rotation);
		_playerInstantiatedChannel.RaiseEvent(protagonist.transform);
		_playerTransformAnchor.Provide(protagonist.transform);
		_inputReader.EnableGameplayInput();
	}
}

using System;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class SpawnSystem : MonoBehaviour
{
	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private Protagonist _playerPrefab;

	[SerializeField]
	private TransformAnchor _playerTransformAnchor;

	[SerializeField]
	private TransformEventChannelSO _playerInstantiatedChannel;

	[SerializeField]
	private PathStorageSO _pathTaken;

	[SerializeField]
	private VoidEventChannelSO _onSceneReady;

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

	private void SpawnPlayer()
	{
		Transform spawnLocation = GetSpawnLocation();
		Protagonist protagonist = Instantiate(_playerPrefab, spawnLocation.position, spawnLocation.rotation);
		_playerInstantiatedChannel.RaiseEvent(protagonist.transform);
		_playerTransformAnchor.Provide(protagonist.transform);
		_inputReader.EnableGameplayInput();
	}
}

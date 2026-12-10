using System.Collections;
using Cinemachine;
using UnityEngine;

/// <summary>Spawn entrance that claims the camera when the stored path matches its own, until the scene-ready event fires; SpawnSystem locates entrances by matching EntrancePath against PathStorageSO.lastPathTaken.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class LocationEntrance : MonoBehaviour
{
	[SerializeField]
	private PathSO _entrancePath;

	[SerializeField]
	private PathStorageSO _pathStorage;

	/// <summary>Virtual camera promoted to priority 100 on activation and dropped to -1 once the transition coroutine fades back to the gameplay camera.</summary>
	[SerializeField]
	private CinemachineVirtualCamera entranceShot;

	/// <summary>Scene-loaded event used to schedule the hand-off from this entrance shot to the gameplay camera.</summary>
	[SerializeField]
	private VoidEventChannelSO _onSceneReady;

	public PathSO EntrancePath => _entrancePath;

	/// <summary>Activates this entrance only when no path was stored and no entrance path is set, or when the stored path equals this entrance's path.</summary>
	private void Awake()
	{
		if (!(_pathStorage.lastPathTaken == null && _entrancePath == null) && _pathStorage.lastPathTaken != _entrancePath)
		{
			return;
		}
		entranceShot.m_Priority = 100;
		_onSceneReady.OnEventRaised += PlanTransition;
	}

	/// <summary>Scene-ready handler that starts the delayed camera transition coroutine.</summary>
	private void PlanTransition()
	{
		StartCoroutine(TransitionToGameCamera());
	}

	/// <summary>Waits 0.1 seconds for the camera blend, then resets the entrance shot priority and unsubscribes from the scene-ready event.</summary>
	private IEnumerator TransitionToGameCamera()
	{
		yield return new WaitForSeconds(0.1f);
		entranceShot.m_Priority = -1;
		_onSceneReady.OnEventRaised -= PlanTransition;
	}
}

using System.Collections;
using Cinemachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class LocationEntrance : MonoBehaviour
{
	[SerializeField]
	private PathSO _entrancePath;

	[SerializeField]
	private PathStorageSO _pathStorage;

	[SerializeField]
	private CinemachineVirtualCamera entranceShot;

	[SerializeField]
	private VoidEventChannelSO _onSceneReady;

	public PathSO EntrancePath => _entrancePath;

	private void Awake()
	{
		if (!(_pathStorage.lastPathTaken == null && _entrancePath == null) && _pathStorage.lastPathTaken != _entrancePath)
		{
			return;
		}
		entranceShot.m_Priority = 100;
		_onSceneReady.OnEventRaised += PlanTransition;
	}

	private void PlanTransition()
	{
		StartCoroutine(TransitionToGameCamera());
	}

	private IEnumerator TransitionToGameCamera()
	{
		yield return new WaitForSeconds(0.1f);
		entranceShot.m_Priority = -1;
		_onSceneReady.OnEventRaised -= PlanTransition;
	}
}

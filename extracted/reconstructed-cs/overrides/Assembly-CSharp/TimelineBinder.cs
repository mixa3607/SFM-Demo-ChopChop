using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class TimelineBinder : MonoBehaviour
{
	[SerializeField]
	private PlayableDirector _playableDirector;

	[SerializeField]
	private GameObject[] _objectsToBind;

	public string[] objectsToBindTags;

	public string[] trackNames;

	[SerializeField]
	private TransformEventChannelSO _playerInstantiatedChannel;

	private void OnEnable()
	{
		_playerInstantiatedChannel.OnEventRaised += BindObjects;
	}

	private void OnDisable()
	{
		_playerInstantiatedChannel.OnEventRaised -= BindObjects;
	}

	private void BindObjects(Transform playerTransform)
	{
		_objectsToBind = new GameObject[objectsToBindTags.Length];
		for (int i = 0; i < objectsToBindTags.Length; i++)
		{
			_objectsToBind[i] = GameObject.FindGameObjectWithTag(objectsToBindTags[i]);
		}
		foreach (PlayableBinding output in _playableDirector.playableAsset.outputs)
		{
			for (int j = 0; j < objectsToBindTags.Length; j++)
			{
				if (output.streamName == trackNames[j])
				{
					_playableDirector.SetGenericBinding(output.sourceObject, _objectsToBind[j]);
				}
			}
		}
	}
}

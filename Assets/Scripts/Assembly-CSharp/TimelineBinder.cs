using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

/// <summary>Rebinds the playable director's track outputs to scene objects by matching each output's stream name against trackNames, triggered whenever the player is instantiated on _playerInstantiatedChannel.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class TimelineBinder : MonoBehaviour
{
	[SerializeField]
	private PlayableDirector _playableDirector;

	[SerializeField]
	private GameObject[] _objectsToBind;

	/// <summary>Tags looked up via GameObject.FindGameObjectWithTag; index-aligned with trackNames and the resulting bound objects.</summary>
	public string[] objectsToBindTags;

	/// <summary>Playable output stream names; each entry at the same index matches an object tag in objectsToBindTags.</summary>
	public string[] trackNames;

	/// <summary>Event channel raised when the player is instantiated; its Transform payload triggers BindObjects.</summary>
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

	/// <summary>Resolves objects by tag and binds each playable output whose stream name matches its tag's track name; the player transform is unused.</summary>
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

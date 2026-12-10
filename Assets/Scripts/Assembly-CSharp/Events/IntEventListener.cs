using UnityEngine;
using UnityEngine.Events;

/// <summary>MonoBehaviour bridge that subscribes to an IntEventChannelSO while enabled and forwards raised integer values to an inspector-wired IntEvent.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class IntEventListener : MonoBehaviour
{
	/// <summary>Channel subscribed to in OnEnable and unsubscribed in OnDisable so listeners only react while active.</summary>
	[SerializeField]
	private IntEventChannelSO _channel;

	/// <summary>Inspector-wired response invoked with the channel's integer payload whenever the channel fires.</summary>
	public IntEvent OnEventRaised;

	private void OnEnable()
	{
		if (_channel != null)
		{
			_channel.OnEventRaised += Respond;
		}
	}

	private void OnDisable()
	{
		if (_channel != null)
		{
			_channel.OnEventRaised -= Respond;
		}
	}

	private void Respond(int value)
	{
		OnEventRaised?.Invoke(value);
	}
}

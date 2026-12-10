using UnityEngine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class VoidEventListener : MonoBehaviour
{
	[SerializeField]
	private VoidEventChannelSO _channel;

	public UnityEvent OnEventRaised;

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

	private void Respond()
	{
		OnEventRaised?.Invoke();
	}
}

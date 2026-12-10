using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class NPCMovement : MonoBehaviour
{
	[SerializeField]
	private NPCMovementConfigSO _npcMovementConfig;

	[SerializeField]
	private NPCMovementEventChannelSO _channel;

	public NPCMovementConfigSO NPCMovementConfig => _npcMovementConfig;

	private void OnEnable()
	{
		if (_channel != null)
		{
			_channel.OnEventRaised += Respond;
		}
	}

	private void Respond(NPCMovementConfigSO value)
	{
		_npcMovementConfig = value;
	}
}

using UnityEngine;

/// <summary>Holds the NPC's active movement config, which it swaps when the movement event channel raises a new config.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class NPCMovement : MonoBehaviour
{
	/// <summary>Selects the movement strategy (roaming or pathway) consumed by NPCMoveToNextDestination.</summary>
	[SerializeField]
	private NPCMovementConfigSO _npcMovementConfig;

	/// <summary>Event channel that broadcasts config changes so movement can be retargeted at runtime.</summary>
	[SerializeField]
	private NPCMovementEventChannelSO _channel;

	public NPCMovementConfigSO NPCMovementConfig => _npcMovementConfig;

	/// <summary>Subscribes to the movement event channel so raised configs replace the active one.</summary>
	private void OnEnable()
	{
		if (_channel != null)
		{
			_channel.OnEventRaised += Respond;
		}
	}

	/// <summary>Applies a config broadcast on the event channel as the new active movement config.</summary>
	private void Respond(NPCMovementConfigSO value)
	{
		_npcMovementConfig = value;
	}
}

using UnityEngine;

/// <summary>Broadcasts the assigned NPC movement profile on the serialized event channel when SwitchMovement is invoked.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class NPCMovementSwitcher : MonoBehaviour
{
	[SerializeField]
	private NPCMovementEventChannelSO _movementChannel;

	[SerializeField]
	private NPCMovementConfigSO _movementConfig;

	/// <summary>Raises the movement channel event with the configured profile, no-op if either serialized reference is unassigned.</summary>
	public void SwitchMovement()
	{
		if (_movementChannel == null || _movementConfig == null)
		{
			return;
		}
		_movementChannel.OnEventRaised?.Invoke(_movementConfig);
	}
}

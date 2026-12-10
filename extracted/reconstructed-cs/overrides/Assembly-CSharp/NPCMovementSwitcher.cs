using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class NPCMovementSwitcher : MonoBehaviour
{
	[SerializeField]
	private NPCMovementEventChannelSO _movementChannel;

	[SerializeField]
	private NPCMovementConfigSO _movementConfig;

	public void SwitchMovement()
	{
		if (_movementChannel == null || _movementConfig == null)
		{
			return;
		}
		_movementChannel.OnEventRaised?.Invoke(_movementConfig);
	}
}

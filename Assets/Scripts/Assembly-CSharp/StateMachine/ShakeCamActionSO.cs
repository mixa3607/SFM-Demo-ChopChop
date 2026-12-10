using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>State action asset whose event channel is raised on state enter, triggering a camera shake via ShakeCamAction.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class ShakeCamActionSO : StateActionSO
{
	/// <summary>Event channel raised by ShakeCamAction.OnStateEnter to request a camera shake.</summary>
	public VoidEventChannelSO camShakeEvent;

	protected override StateAction CreateAction()
	{
		return new ShakeCamAction();
	}
}

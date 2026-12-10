using UOP1.StateMachine;

/// <summary>State action that triggers the camera shake by raising the VoidEventChannelSO supplied by its ShakeCamActionSO origin.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class ShakeCamAction : StateAction
{
	protected new ShakeCamActionSO OriginSO => (ShakeCamActionSO)base.OriginSO;

	public override void Awake(StateMachine stateMachine)
	{
	}

	public override void OnUpdate()
	{
	}

	/// <summary>Fires the origin SO's camera shake event channel when the state is entered.</summary>
	public override void OnStateEnter()
	{
		VoidEventChannelSO camShakeEvent = OriginSO.camShakeEvent;
		if (camShakeEvent.OnEventRaised != null)
		{
			camShakeEvent.OnEventRaised();
		}
	}

	public override void OnStateExit()
	{
	}
}

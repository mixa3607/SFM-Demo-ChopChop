using UOP1.StateMachine;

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

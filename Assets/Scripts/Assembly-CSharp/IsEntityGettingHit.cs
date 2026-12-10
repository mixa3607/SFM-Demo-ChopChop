using UOP1.StateMachine;

/// <summary>State-machine condition that is satisfied while the owner's Damageable reports it is currently being hit.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class IsEntityGettingHit : Condition
{
	private Damageable _damageableEntity;

	public override void Awake(StateMachine stateMachine)
	{
		_damageableEntity = stateMachine.GetComponent<Damageable>();
	}

	/// <summary>Returns true when the cached Damageable exists and its GetHit flag is set.</summary>
	protected override bool Statement()
	{
		return _damageableEntity != null && _damageableEntity.GetHit;
	}
}

using UOP1.StateMachine;
using UnityEngine;

/// <summary>State action driving the protagonist's vertical velocity during a jump ascent, applying gravity accumulation and writing the result into Protagonist.movementVector.y.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class AscendAction : StateAction
{
	private Protagonist _protagonistScript;

	/// <summary>Current vertical velocity; seeded from initialJumpForce on state entry and integrated each update.</summary>
	private float _verticalMovement;

	/// <summary>Ramped gravity weighting (accumulated by 0.03 then scaled by 0.6 per update) that eases in falling acceleration.</summary>
	private float _gravityContributionMultiplier;

	private AscendActionSO _originSO => (AscendActionSO)OriginSO;

	public override void Awake(StateMachine stateMachine)
	{
		_protagonistScript = stateMachine.GetComponent<Protagonist>();
	}

	public override void OnStateEnter()
	{
		_verticalMovement = _originSO.initialJumpForce;
	}

	/// <summary>Advances the vertical velocity using Physics.gravity.y scaled by 5 and the ramped multiplier, then publishes it to Protagonist.movementVector.y.</summary>
	public override void OnUpdate()
	{
		float verticalMovement = _verticalMovement;
		_gravityContributionMultiplier = (_gravityContributionMultiplier + 0.03f) * 0.6f;
		float gravityY = Physics.gravity.y;
		_verticalMovement = verticalMovement + Time.deltaTime * (gravityY * 5f * _gravityContributionMultiplier);
		_protagonistScript.movementVector.y = _verticalMovement;
	}
}

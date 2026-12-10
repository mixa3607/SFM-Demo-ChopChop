using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class AscendAction : StateAction
{
	private Protagonist _protagonistScript;

	private float _verticalMovement;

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

	public override void OnUpdate()
	{
		float verticalMovement = _verticalMovement;
		_gravityContributionMultiplier = (_gravityContributionMultiplier + 0.03f) * 0.6f;
		float gravityY = Physics.gravity.y;
		_verticalMovement = verticalMovement + Time.deltaTime * (gravityY * 5f * _gravityContributionMultiplier);
		_protagonistScript.movementVector.y = _verticalMovement;
	}
}

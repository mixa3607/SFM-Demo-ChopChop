using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class SlideAction : StateAction
{
	private Protagonist _protagonist;

	public override void Awake(StateMachine stateMachine)
	{
		_protagonist = stateMachine.GetComponent<Protagonist>();
	}

	public override void OnUpdate()
	{
		Vector3 gravity = Physics.gravity;
		float slideSpeed = -gravity.y * 5f * 0.4f;

		Vector3 normal = _protagonist.lastHit.normal;
		Vector3 tangent = new Vector3(normal.x, -normal.y, normal.z);
		Vector3.OrthoNormalize(ref normal, ref tangent);

		_protagonist.movementVector = tangent * slideSpeed;
	}
}

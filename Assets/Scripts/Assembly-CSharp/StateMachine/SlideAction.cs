using UOP1.StateMachine;
using UnityEngine;

/// <summary>State action that makes the protagonist slide down the surface recorded in lastHit by overriding movementVector each frame.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class SlideAction : StateAction
{
	private Protagonist _protagonist;

	public override void Awake(StateMachine stateMachine)
	{
		_protagonist = stateMachine.GetComponent<Protagonist>();
	}

	/// <summary>Projects the contact normal onto the XZ plane (5f gravity multiplier times 0.4f factor) and sets movementVector along the resulting downhill tangent.</summary>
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

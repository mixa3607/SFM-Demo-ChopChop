using UOP1.StateMachine;
using UnityEngine;

/// <summary>State machine condition that is true when the last controller hit is on a slope steeper than the character's slope limit and above the step offset, indicating the protagonist is sliding.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class IsSlidingCondition : Condition
{
	private CharacterController _characterController;

	private Protagonist _protagonistScript;

	public override void Awake(StateMachine stateMachine)
	{
		_characterController = stateMachine.GetComponent<CharacterController>();
		_protagonistScript = stateMachine.GetComponent<Protagonist>();
	}

	/// <summary>Compares the last hit surface angle and height difference against the character controller's slope limit and step offset to detect sliding.</summary>
	protected override bool Statement()
	{
		if (_protagonistScript.lastHit == null)
		{
			return false;
		}
		float heightDifference = _protagonistScript.lastHit.point.y - _protagonistScript.transform.position.y;
		float angle = Vector3.Angle(Vector3.up, _protagonistScript.lastHit.normal);
		if (angle >= _characterController.slopeLimit)
		{
			return _characterController.stepOffset < heightDifference;
		}
		return false;
	}
}

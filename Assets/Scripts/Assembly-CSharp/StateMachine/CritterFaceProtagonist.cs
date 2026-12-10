using System;
using UOP1.StateMachine;
using UnityEngine;

/// <summary>State action that turns the critter's transform each frame to face the protagonist's runtime-anchored position, ignoring vertical offset.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class CritterFaceProtagonist : StateAction
{
	/// <summary>Runtime anchor resolved from the CritterFaceProtagonistSO.playerAnchor; may be unset until the protagonist provides itself.</summary>
	private TransformAnchor _protagonist;

	/// <summary>Transform of the state machine owner (the critter) whose rotation is driven.</summary>
	private Transform _actor;

	public override void Awake(StateMachine stateMachine)
	{
		_actor = stateMachine.transform;
		if (base.OriginSO is CritterFaceProtagonistSO critterFaceProtagonistSO)
		{
			_protagonist = critterFaceProtagonistSO.playerAnchor;
			return;
		}
		throw new InvalidCastException();
	}

	/// <summary>Computes a horizontal direction from the critter to the protagonist and applies LookRotation so the critter always faces the player.</summary>
	public override void OnUpdate()
	{
		TransformAnchor protagonist = _protagonist;
		if (protagonist.isSet)
		{
			Vector3 position = protagonist.Value.position;
			Vector3 position2 = _actor.position;
			Vector3 forward = new Vector3(position.x - position2.x, 0f, position.z - position2.z);
			_actor.rotation = Quaternion.LookRotation(forward, Vector3.up);
		}
	}

	public override void OnStateEnter()
	{
	}
}

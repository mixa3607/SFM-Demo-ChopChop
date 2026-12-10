using System;
using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class CritterFaceProtagonist : StateAction
{
	private TransformAnchor _protagonist;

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

using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class NPCFaceProtagonist : StateAction
{
	private TransformAnchor _protagonist;

	private Transform _actor;

	private Quaternion rotationOnEnter;

	public override void Awake(StateMachine stateMachine)
	{
		_actor = stateMachine.transform;
		_protagonist = ((NPCFaceProtagonistSO)OriginSO).playerAnchor;
		rotationOnEnter = _actor.rotation;
	}

	public override void OnUpdate()
	{
		TransformAnchor protagonist = _protagonist;
		if (protagonist.isSet)
		{
			Vector3 protagonistPosition = protagonist.Value.position;
			Vector3 actorPosition = _actor.position;
			Vector3 forward = new Vector3(protagonistPosition.x - actorPosition.x, 0f, protagonistPosition.z - actorPosition.z);
			_actor.rotation = Quaternion.LookRotation(forward, Vector3.up);
		}
	}

	public override void OnStateEnter()
	{
	}

	public override void OnStateExit()
	{
		_actor.rotation = rotationOnEnter;
	}
}

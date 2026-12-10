using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public class DestroyEntity : StateAction
{
	private GameObject _gameObject;

	public override void Awake(StateMachine stateMachine)
	{
		GameObject gameObject = stateMachine.gameObject;
		_gameObject = gameObject;
	}

	public override void OnUpdate()
	{
	}

	public override void OnStateEnter()
	{
		Object.Destroy(_gameObject);
	}
}

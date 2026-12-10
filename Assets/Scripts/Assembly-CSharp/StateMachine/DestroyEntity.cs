using UOP1.StateMachine;
using UnityEngine;

/// <summary>State action that destroys the owning StateMachine's GameObject when the state is entered (e.g. on prey death); instantiated by DestroyEntitySO.</summary>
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

	/// <summary>Destroys the GameObject captured from the StateMachine in Awake, removing the entity from the scene.</summary>
	public override void OnStateEnter()
	{
		Object.Destroy(_gameObject);
	}
}

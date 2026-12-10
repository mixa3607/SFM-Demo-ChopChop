using UOP1.StateMachine;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>ScriptableObject asset that instantiates the HasReachedWaypoint nav-agent condition for state-machine transitions.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class HasReachedWaypointSO : StateConditionSO
{
	protected override Condition CreateCondition()
	{
		return new HasReachedWaypoint();
	}
}

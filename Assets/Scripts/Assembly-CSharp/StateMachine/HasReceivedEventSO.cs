using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

/// <summary>State condition asset whose HasReceivedEventCondition succeeds once the assigned event channel raises during the current state.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
[CreateAssetMenu]
public class HasReceivedEventSO : StateConditionSO<HasReceivedEventCondition>
{
	/// <summary>Event channel subscribed by HasReceivedEventCondition in Awake; raising it marks the condition as satisfied.</summary>
	public VoidEventChannelSO voidEvent;
}

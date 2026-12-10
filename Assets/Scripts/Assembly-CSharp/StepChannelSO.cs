using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that broadcasts a StepSO to registered listeners, letting game systems signal that a step should begin.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-28-30-685Z-e0d9e489", Notes = 0)]
[CreateAssetMenu]
public class StepChannelSO : DescriptionBaseSO
{
	/// <summary>Listeners invoked by RaiseEvent with the step being started; null when nothing is subscribed.</summary>
	public UnityAction<StepSO> OnEventRaised;

	/// <summary>Notifies all subscribers of OnEventRaised with the given step, guarded against a null listener list.</summary>
	public void RaiseEvent(StepSO step)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(step);
		}
	}
}

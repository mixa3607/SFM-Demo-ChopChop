using System;
using UOP1.StateMachine;
using UnityEngine;

/// <summary>State-machine condition that becomes true once timerLength seconds (from TimeElapsedConditionSO) have elapsed since the state was entered.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class TimeElapsedCondition : Condition
{
	private float _startTime;

	private TimeElapsedConditionSO _originSO
	{
		get
		{
			return (TimeElapsedConditionSO)OriginSO;
		}
	}

	/// <summary>Records the state entry time so the elapsed duration can be measured on each evaluation.</summary>
	public override void OnStateEnter()
	{
		_startTime = Time.time;
	}

	/// <summary>Returns true when the elapsed time since state entry reaches the configured timerLength, throwing on an incompatible OriginSO type.</summary>
	protected override bool Statement()
	{
		float time = Time.time;
		if (OriginSO is TimeElapsedConditionSO timeElapsedConditionSO)
		{
			return time >= _startTime + timeElapsedConditionSO.timerLength;
		}
		throw new InvalidCastException();
	}
}

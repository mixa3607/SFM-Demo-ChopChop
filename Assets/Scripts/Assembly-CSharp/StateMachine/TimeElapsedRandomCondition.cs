using System;
using UOP1.StateMachine;
using UnityEngine;

/// <summary>State condition that passes once a random duration chosen from the origin SO's min/max timer lengths has elapsed since state entry.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 1)]
public class TimeElapsedRandomCondition : Condition
{
	private float _startTime;

	/// <summary>Randomly sampled at state entry from the origin SO's min/max range and added to the start time.</summary>
	private float timerLength = 0.5f;

	private TimeElapsedRandomConditionSO _originSO
	{
		get
		{
			TimeElapsedRandomConditionSO originSO = OriginSO as TimeElapsedRandomConditionSO;
			if (OriginSO != null && originSO == null)
			{
				throw new InvalidCastException();
			}
			return originSO;
		}
	}

	/// <summary>Records the current time and rolls a fresh random timer length for this state instance.</summary>
	public override void OnStateEnter()
	{
		_startTime = Time.time;
		timerLength = UnityEngine.Random.Range(_originSO.minTimerLength, _originSO.maxTimerLength);
	}

	protected override bool Statement()
	{
		return Time.time >= timerLength + _startTime;
	}
}

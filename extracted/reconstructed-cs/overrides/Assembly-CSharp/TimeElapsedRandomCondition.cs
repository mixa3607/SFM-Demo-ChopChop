using System;
using UOP1.StateMachine;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 1)]
public class TimeElapsedRandomCondition : Condition
{
	private float _startTime;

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

using System;
using UOP1.StateMachine;
using UnityEngine;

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

	public override void OnStateEnter()
	{
		_startTime = Time.time;
	}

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

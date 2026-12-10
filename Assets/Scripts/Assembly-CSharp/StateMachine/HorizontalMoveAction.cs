using System;
using UOP1.StateMachine;
using UnityEngine;

/// <summary>State action that writes the protagonist's horizontal input scaled by HorizontalMoveActionSO.speed into movementVector, leaving vertical movement intact.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class HorizontalMoveAction : StateAction
{
	private Protagonist _protagonistScript;

	private HorizontalMoveActionSO _originSO
	{
		get
		{
			HorizontalMoveActionSO originSO = (HorizontalMoveActionSO)OriginSO;
			if ((object)OriginSO != null)
			{
				HorizontalMoveActionSO horizontalMoveActionSO = OriginSO as HorizontalMoveActionSO;
				if ((object)horizontalMoveActionSO == null)
				{
					throw new InvalidCastException();
				}
			}
			return originSO;
		}
	}

	public override void Awake(StateMachine stateMachine)
	{
		Protagonist component = stateMachine.GetComponent<Protagonist>();
		_protagonistScript = component;
	}

	/// <summary>Scales the X and Z components of movementInput by the action's speed and overwrites those axes of movementVector.</summary>
	public override void OnUpdate()
	{
		Protagonist protagonistScript = _protagonistScript;
		Vector3 movementInput = protagonistScript.movementInput;
		HorizontalMoveActionSO originSO = _originSO;
		float x = movementInput.x * originSO.speed;
		protagonistScript.movementVector.x = x;
		Protagonist protagonistScript2 = _protagonistScript;
		float z = protagonistScript2.movementInput.z;
		HorizontalMoveActionSO originSO2 = _originSO;
		float scaledZ = z * originSO2.speed;
		protagonistScript2.movementVector.z = scaledZ;
	}
}

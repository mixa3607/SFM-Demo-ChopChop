using UnityEngine;

namespace UOP1.StateMachine.ScriptableObjects;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-01-024Z-af443118", Notes = 0)]
public class DescriptionSMActionBaseSO : ScriptableObject
{
	[TextArea]
	public string description;
}

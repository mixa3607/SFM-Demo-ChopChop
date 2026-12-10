using UnityEngine;

namespace UOP1.StateMachine.ScriptableObjects
{
	/// <summary>Base ScriptableObject for state actions, exposing a designer-authored description shown in the inspector.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-01-024Z-af443118", Notes = 0)]
	public class DescriptionSMActionBaseSO : ScriptableObject
	{
		/// <summary>Multi-line designer note describing the action's behavior, inherited by all StateActionSO subtypes.</summary>
		[TextArea]
		public string description;
	}
	
}
namespace UOP1.StateMachine
{
	/// <summary>Shared contract for state actions and transitions so a State can drive their enter/exit callbacks uniformly.</summary>
	internal interface IStateComponent
	{
		void OnStateEnter();
	
		void OnStateExit();
	}
	
}
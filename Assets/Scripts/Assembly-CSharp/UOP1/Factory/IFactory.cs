namespace UOP1.Factory
{
	/// <summary>Generic factory contract for producing instances of T, implemented by ScriptableObject factories and consumed by pools to obtain new items.</summary>
	public interface IFactory<T>
	{
		/// <summary>Creates a fresh instance of T; pools call this when their available stack is empty.</summary>
		T Create();
	}
	
}
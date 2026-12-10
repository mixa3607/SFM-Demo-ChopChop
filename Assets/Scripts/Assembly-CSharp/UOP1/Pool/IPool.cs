namespace UOP1.Pool
{
	/// <summary>Contract for an object pool that can be prewarmed and from which members are requested and returned.</summary>
	public interface IPool<T>
	{
		/// <summary>Fills the pool with the given number of created members, typically a one-time warmup.</summary>
		void Prewarm(int count);
	
		T Request();
	
		void Return(T member);
	}
	
}
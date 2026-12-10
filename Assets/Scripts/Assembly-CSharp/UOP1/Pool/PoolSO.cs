using System.Collections.Generic;
using UOP1.Factory;
using UnityEngine;

namespace UOP1.Pool
{
	/// <summary>ScriptableObject-backed object pool that stacks available members, lazily creating them through its Factory, and prewarms only once until disabled.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-12-33-796Z-d2e7afed", Notes = 0)]
	public abstract class PoolSO<T> : ScriptableObject, IPool<T>
	{
		protected readonly Stack<T> Available = new Stack<T>();
	
		public abstract IFactory<T> Factory { get; set; }
	
		/// <summary>Guards Prewarm against duplicate filling; reset in OnDisable so the pool can be prewarmed again after re-enable.</summary>
		protected bool HasBeenPrewarmed { get; set; }
	
		protected virtual T Create()
		{
			return Factory.Create();
		}
	
		public virtual void Prewarm(int amount)
		{
			if (HasBeenPrewarmed)
			{
				Debug.LogWarning("Pool " + name + " has already been prewarmed.");
				return;
			}
	
			for (int i = 0; i < amount; i++)
			{
				Available.Push(Create());
			}
	
			HasBeenPrewarmed = true;
		}
	
		public virtual T Request()
		{
			if (Available.Count > 0)
			{
				return Available.Pop();
			}
	
			return Create();
		}
	
		/// <summary>Requests the given amount of members at once, popping from the stack before creating new instances.</summary>
		public virtual IEnumerable<T> Request(int amount = 1)
		{
			List<T> members = new List<T>(amount);
			for (int i = 0; i < amount; i++)
			{
				members.Add(Request());
			}
	
			return members;
		}
	
		public virtual void Return(T member)
		{
			Available.Push(member);
		}
	
		public virtual void Return(IEnumerable<T> members)
		{
			foreach (T member in members)
			{
				Return(member);
			}
		}
	
		public virtual void OnDisable()
		{
			Available.Clear();
			HasBeenPrewarmed = false;
		}
	}
	
}
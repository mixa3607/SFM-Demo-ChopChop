using System.Collections.Generic;
using UOP1.Factory;
using UnityEngine;

namespace UOP1.Pool;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-12-33-796Z-d2e7afed", Notes = 0)]
public abstract class PoolSO<T> : ScriptableObject, IPool<T>
{
	protected readonly Stack<T> Available = new Stack<T>();

	public abstract IFactory<T> Factory { get; set; }

	protected bool HasBeenPrewarmed { get; set; }

	protected virtual T Create()
	{
		return Factory.Create();
	}

	public virtual void Prewarm(int num)
	{
		if (HasBeenPrewarmed)
		{
			Debug.LogWarning("Pool " + name + " has already been prewarmed.");
			return;
		}

		for (int i = 0; i < num; i++)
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

	public virtual IEnumerable<T> Request(int num = 1)
	{
		List<T> members = new List<T>(num);
		for (int i = 0; i < num; i++)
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

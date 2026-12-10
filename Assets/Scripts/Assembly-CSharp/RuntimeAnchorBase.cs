using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject anchor that holds a runtime-provided object reference (e.g. a scene Transform) and signals listeners when it becomes available.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-12-33-796Z-d2e7afed", Notes = 0)]
public class RuntimeAnchorBase<T> : DescriptionBaseSO where T : Object
{
	/// <summary>Raised after a non-null value is supplied via Provide so subscribers can react to the anchor becoming ready.</summary>
	public UnityAction OnAnchorProvided;

	/// <summary>True while a non-null value is currently held; reset when the asset is disabled or Unset is called.</summary>
	[ReadOnly]
	public bool isSet;

	[ReadOnly]
	[SerializeField]
	private T _value;

	public T Value => _value;

	/// <summary>Stores a non-null value, marks the anchor as set and fires OnAnchorProvided; logs an error on null input.</summary>
	public void Provide(T value)
	{
		if (value != null)
		{
			_value = value;
			isSet = true;
			OnAnchorProvided?.Invoke();
			return;
		}

		Debug.LogError("A null value was provided to the " + name + " runtime anchor.");
	}

	/// <summary>Clears the stored value and resets the set state, invoked automatically when the asset is disabled.</summary>
	public void Unset()
	{
		_value = null;
		isSet = false;
	}

	private void OnDisable()
	{
		Unset();
	}
}

using UnityEngine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-12-33-796Z-d2e7afed", Notes = 0)]
public class RuntimeAnchorBase<T> : DescriptionBaseSO where T : Object
{
	public UnityAction OnAnchorProvided;

	[ReadOnly]
	public bool isSet;

	[ReadOnly]
	[SerializeField]
	private T _value;

	public T Value => _value;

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

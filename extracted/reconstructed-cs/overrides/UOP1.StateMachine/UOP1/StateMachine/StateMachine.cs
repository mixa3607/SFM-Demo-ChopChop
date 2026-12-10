using System;
using System.Collections.Generic;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

namespace UOP1.StateMachine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-23-43-957Z-b4b1f9c3", Notes = 0)]
public class StateMachine : MonoBehaviour
{
	[SerializeField]
	private TransitionTableSO _transitionTableSO;

	private readonly Dictionary<Type, Component> _cachedComponents = new Dictionary<Type, Component>();

	internal State _currentState;

	private void Awake()
	{
		_currentState = _transitionTableSO.GetInitialState(this);
	}

	private void Start()
	{
		_currentState.OnStateEnter();
	}

	public new bool TryGetComponent<T>(out T component) where T : Component
	{
		if (_cachedComponents.TryGetValue(typeof(T), out Component cachedComponent))
		{
			component = (T)cachedComponent;
			return true;
		}

		if (base.TryGetComponent(out component))
		{
			_cachedComponents.Add(typeof(T), component);
		}

		return component != null;
	}

	public T GetOrAddComponent<T>() where T : Component
	{
		if (TryGetComponent(out T component))
		{
			return component;
		}

		component = gameObject.AddComponent<T>();
		_cachedComponents.Add(typeof(T), component);

		return component;
	}

	public new T GetComponent<T>() where T : Component
	{
		if (TryGetComponent(out T component))
		{
			return component;
		}

		throw new InvalidOperationException($"{typeof(T).Name} not found in {name}.");
	}

	private void Update()
	{
		if (_currentState.TryGetTransition(out var transitionState))
		{
			Transition(transitionState);
		}

		_currentState.OnUpdate();
	}

	private void Transition(State transitionState)
	{
		_currentState.OnStateExit();
		_currentState = transitionState;
		_currentState.OnStateEnter();
	}
}

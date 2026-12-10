using System;
using System.Collections.Generic;
using UOP1.StateMachine.ScriptableObjects;
using UnityEngine;

namespace UOP1.StateMachine
{
	/// <summary>Drives a character's state graph: caches components and re-evaluates the current State's transitions every frame.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-23-43-957Z-b4b1f9c3", Notes = 0)]
	public class StateMachine : MonoBehaviour
	{
		/// <summary>Serialized transition table whose initial state is resolved in Awake.</summary>
		[SerializeField]
		private TransitionTableSO _transitionTableSO;
	
		/// <summary>Component lookup cache keyed by type, shared by TryGetComponent and GetOrAddComponent to avoid repeated Unity lookups.</summary>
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
	
		/// <summary>Returns a cached component instance when available, otherwise caches and stores the result of the base Unity lookup.</summary>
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
	
		/// <summary>Returns a cached component if present, otherwise adds it to the GameObject and caches the new instance.</summary>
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
	
		/// <summary>Evaluates outgoing transitions first so the new state enters before any OnUpdate runs this frame.</summary>
		private void Update()
		{
			if (_currentState.TryGetTransition(out var transitionState))
			{
				Transition(transitionState);
			}
	
			_currentState.OnUpdate();
		}
	
		/// <summary>Exits the current state, swaps in the target state, and enters it while preserving the exit-before-enter ordering.</summary>
		private void Transition(State transitionState)
		{
			_currentState.OnStateExit();
			_currentState = transitionState;
			_currentState.OnStateEnter();
		}
	}
	
}
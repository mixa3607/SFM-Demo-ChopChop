using UnityEngine;

namespace UOP1.Pool
{
	/// <summary>ScriptableObject pool of Components that activates members on request and reparents/deactivates them under a lazily created pool root on return.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-12-33-796Z-d2e7afed", Notes = 0)]
	public abstract class ComponentPoolSO<T> : PoolSO<T> where T : Component
	{
		private Transform _poolRoot;

		/// <summary>Scene transform that the lazily created pool root object is parented to.</summary>
		private Transform _parent;

		private Transform PoolRoot
		{
			get
			{
				if (_poolRoot == null)
				{
					_poolRoot = new GameObject(name).transform;
					_poolRoot.SetParent(_parent);
				}

				return _poolRoot;
			}
		}

		/// <summary>Sets the scene parent for the pool root, creating the root and reparenting it if needed.</summary>
		public void SetParent(Transform parent)
		{
			_parent = parent;
			PoolRoot.SetParent(_parent);
		}

		public override T Request()
		{
			T member = base.Request();
			member.gameObject.SetActive(true);
			return member;
		}

		public override void Return(T member)
		{
			Transform memberTransform = member.transform;
			memberTransform.SetParent(PoolRoot.transform);
			member.gameObject.SetActive(false);
			base.Return(member);
		}

		protected override T Create()
		{
			T member = base.Create();
			Transform memberTransform = member.transform;
			memberTransform.SetParent(PoolRoot.transform);
			member.gameObject.SetActive(false);
			return member;
		}

		public override void OnDisable()
		{
			base.OnDisable();
			if (_poolRoot != null)
			{
				Destroy(_poolRoot.gameObject);
			}
		}
	}
}

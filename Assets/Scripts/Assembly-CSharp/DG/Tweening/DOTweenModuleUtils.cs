using System;
using System.Reflection;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Scripting;

namespace DG.Tweening
{
	/// <summary>Bridges DOTween to Unity: lazily registers the physics orientation hook and exposes transform path-tween helpers.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-12-33-796Z-d2e7afed", Notes = 1)]
	public static class DOTweenModuleUtils
	{
		public static class Physics
		{
			public static void SetOrientationOnPath(PathOptions options, Tween tween, Quaternion newRot, Transform trans)
			{
				trans.rotation = newRot;
			}
	
			public static bool HasRigidbody2D(Component target)
			{
				return false;
			}
	
			[Preserve]
			public static bool HasRigidbody(Component target)
			{
				return false;
			}
	
			[Preserve]
			public static TweenerCore<Vector3, Path, PathOptions> CreateDOTweenPathTween(MonoBehaviour target, bool tweenRigidbody, bool isLocal, Path path, float duration, PathMode pathMode)
			{
				if (isLocal)
				{
					Transform transform = target.transform;
					return transform.DOLocalPath(path, duration, pathMode);
				}
				Transform worldTarget = target.transform;
				return worldTarget.DOPath(path, duration, pathMode);
			}
		}
	
		private static bool _initialized;
	
		[Preserve]
		public static void Init()
		{
			if (_initialized)
			{
				return;
			}
			_initialized = true;
			DOTweenExternalCommand.SetOrientationOnPath += Physics.SetOrientationOnPath;
		}
	
		/// <summary>Forces references to Unity assemblies and stubs so the linker/AOT pass does not strip them.</summary>
		[Preserve]
		private static void Preserver()
		{
			Assembly[] loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();
			typeof(MonoBehaviour).GetMethod("Stub", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, Type.EmptyTypes, null);
		}
	}
	
}
using System.Threading.Tasks;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
	/// <summary>Unity-version DOTween extension helpers that build gradient color sequences and expose coroutine/async waits for Tween completion states.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-12-33-796Z-d2e7afed", Notes = 0)]
	public static class DOTweenModuleUnityVersion
	{
		/// <summary>Appends one linear-eased color tween per gradient color key so Material.color follows the gradient over duration.</summary>
		public static Sequence DOGradientColor(this Material target, Gradient gradient, float duration)
		{
			Sequence sequence = DOTween.Sequence();
			GradientColorKey[] colorKeys = gradient.colorKeys;
			int colorKeyCount = colorKeys.Length;
			for (int i = 0; i < colorKeyCount; i++)
			{
				GradientColorKey gradientColorKey = colorKeys[i];
				if (i == 0 && gradientColorKey.time <= 0f)
				{
					target.color = gradientColorKey.color;
					continue;
				}
				float colorDuration = ((i == colorKeyCount - 1) ? (duration - sequence.Duration(includeLoops: false)) : (duration * ((i == 0) ? gradientColorKey.time : (gradientColorKey.time - colorKeys[i - 1].time))));
				sequence.Append(target.DOColor(gradientColorKey.color, colorDuration).SetEase(Ease.Linear));
			}
			sequence.SetTarget(target);
			return sequence;
		}
	
		/// <summary>Same as the color overload but animates the named shader color property instead of Material.color.</summary>
		public static Sequence DOGradientColor(this Material target, Gradient gradient, string property, float duration)
		{
			Sequence sequence = DOTween.Sequence();
			GradientColorKey[] colorKeys = gradient.colorKeys;
			int colorKeyCount = colorKeys.Length;
			for (int i = 0; i < colorKeyCount; i++)
			{
				GradientColorKey gradientColorKey = colorKeys[i];
				if (i == 0 && gradientColorKey.time <= 0f)
				{
					target.SetColor(property, gradientColorKey.color);
					continue;
				}
				float colorDuration = ((i == colorKeyCount - 1) ? (duration - sequence.Duration(includeLoops: false)) : (duration * ((i == 0) ? gradientColorKey.time : (gradientColorKey.time - colorKeys[i - 1].time))));
				sequence.Append(target.DOColor(gradientColorKey.color, property, colorDuration).SetEase(Ease.Linear));
			}
			sequence.SetTarget(target);
			return sequence;
		}
	
		/// <summary>Returns a yield instruction that keeps waiting until the tween completes, or null when the tween is already inactive; returnCustomYieldInstruction is unused and kept for API compatibility.</summary>
		public static CustomYieldInstruction WaitForCompletion(this Tween tween, bool returnCustomYieldInstruction)
		{
			if (!tween.active)
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogWarning("This Tween has been killed and is now invalid");
				}
				return null;
			}
			return new DOTweenCYInstruction.WaitForCompletion(tween);
		}
	
		public static CustomYieldInstruction WaitForRewind(this Tween tween, bool returnCustomYieldInstruction)
		{
			if (!tween.active)
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogWarning("This Tween has been killed and is now invalid");
				}
				return null;
			}
			return new DOTweenCYInstruction.WaitForRewind(tween);
		}
	
		public static CustomYieldInstruction WaitForKill(this Tween tween, bool returnCustomYieldInstruction)
		{
			if (!tween.active)
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogWarning("This Tween has been killed and is now invalid");
				}
				return null;
			}
			return new DOTweenCYInstruction.WaitForKill(tween);
		}
	
		public static CustomYieldInstruction WaitForElapsedLoops(this Tween tween, int elapsedLoops, bool returnCustomYieldInstruction)
		{
			if (!tween.active)
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogWarning("This Tween has been killed and is now invalid");
				}
				return null;
			}
			return new DOTweenCYInstruction.WaitForElapsedLoops(tween, elapsedLoops);
		}
	
		public static CustomYieldInstruction WaitForPosition(this Tween tween, float position, bool returnCustomYieldInstruction)
		{
			if (!tween.active)
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogWarning("This Tween has been killed and is now invalid");
				}
				return null;
			}
			return new DOTweenCYInstruction.WaitForPosition(tween, position);
		}
	
		public static CustomYieldInstruction WaitForStart(this Tween tween, bool returnCustomYieldInstruction)
		{
			if (!tween.active)
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogWarning("This Tween has been killed and is now invalid");
				}
				return null;
			}
			return new DOTweenCYInstruction.WaitForStart(tween);
		}
	
		/// <summary>Tweens the texture offset of the shader property identified by propertyID, returning null if the material lacks that property.</summary>
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOOffset(this Material target, Vector2 endValue, int propertyID, float duration)
		{
			if (!target.HasProperty(propertyID))
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogMissingMaterialProperty(propertyID);
				}
				return null;
			}
			TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => target.GetTextureOffset(propertyID), delegate(Vector2 x)
			{
				target.SetTextureOffset(propertyID, x);
			}, endValue, duration);
			tweenerCore.SetTarget(target);
			return tweenerCore;
		}
	
		/// <summary>Tweens the texture scale (tiling) of the shader property identified by propertyID, returning null if the material lacks that property.</summary>
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOTiling(this Material target, Vector2 endValue, int propertyID, float duration)
		{
			if (!target.HasProperty(propertyID))
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogMissingMaterialProperty(propertyID);
				}
				return null;
			}
			TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => target.GetTextureScale(propertyID), delegate(Vector2 x)
			{
				target.SetTextureScale(propertyID, x);
			}, endValue, duration);
			tweenerCore.SetTarget(target);
			return tweenerCore;
		}
	
		public static async Task AsyncWaitForCompletion(this Tween tween)
		{
			if (!tween.active)
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogWarning("This Tween has been killed and is now invalid");
				}
				return;
			}
			while (tween.active && !tween.IsComplete())
			{
				await Task.Yield();
			}
		}
	
		/// <summary>Polls once per frame until the tween has played and its total position returns to zero (rewound to start), or until it becomes inactive.</summary>
		public static async Task AsyncWaitForRewind(this Tween tween)
		{
			if (!tween.active)
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogWarning("This Tween has been killed and is now invalid");
				}
				return;
			}
			while (tween.active && (!tween.playedOnce || tween.position * (float)(tween.CompletedLoops() + 1) > 0f))
			{
				await Task.Yield();
			}
		}
	
		public static async Task AsyncWaitForKill(this Tween tween)
		{
			if (!tween.active)
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogWarning("This Tween has been killed and is now invalid");
				}
				return;
			}
			while (tween.active)
			{
				await Task.Yield();
			}
		}
	
		public static async Task AsyncWaitForElapsedLoops(this Tween tween, int elapsedLoops)
		{
			if (!tween.active)
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogWarning("This Tween has been killed and is now invalid");
				}
				return;
			}
			while (tween.active && tween.CompletedLoops() < elapsedLoops)
			{
				await Task.Yield();
			}
		}
	
		/// <summary>Polls once per frame until the tween's loop-adjusted position reaches the target position, or until it becomes inactive.</summary>
		public static async Task AsyncWaitForPosition(this Tween tween, float position)
		{
			if (!tween.active)
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogWarning("This Tween has been killed and is now invalid");
				}
				return;
			}
			while (tween.active && tween.position * (float)(tween.CompletedLoops() + 1) < position)
			{
				await Task.Yield();
			}
		}
	
		public static async Task AsyncWaitForStart(this Tween tween)
		{
			if (!tween.active)
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogWarning("This Tween has been killed and is now invalid");
				}
				return;
			}
			while (tween.active && !tween.playedOnce)
			{
				await Task.Yield();
			}
		}
	}
	
}
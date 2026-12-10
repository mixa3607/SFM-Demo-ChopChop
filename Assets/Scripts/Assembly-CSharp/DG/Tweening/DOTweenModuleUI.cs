using System.Globalization;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace DG.Tweening
{
	/// <summary>Extension methods that create DOTween tweens for Unity UI components and RectTransforms.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-12-33-796Z-d2e7afed", Notes = 0)]
	public static class DOTweenModuleUI
	{
		public static TweenerCore<float, float, FloatOptions> DOFade(this CanvasGroup target, float endValue, float duration)
		{
			TweenerCore<float, float, FloatOptions> tweener = DOTween.To(() => target.alpha, x =>
			{
				target.alpha = x;
			}, endValue, duration);
			tweener.SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Color, Color, ColorOptions> DOColor(this Graphic target, Color endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweener = DOTween.To(() => target.color, x =>
			{
				target.color = x;
			}, endValue, duration);
			tweener.SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Color, Color, ColorOptions> DOFade(this Graphic target, float endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweener = DOTween.ToAlpha(() => target.color, x =>
			{
				target.color = x;
			}, endValue, duration);
			tweener.SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Color, Color, ColorOptions> DOColor(this Image target, Color endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweener = DOTween.To(() => target.color, x =>
			{
				target.color = x;
			}, endValue, duration);
			tweener.SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Color, Color, ColorOptions> DOFade(this Image target, float endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweener = DOTween.ToAlpha(() => target.color, x =>
			{
				target.color = x;
			}, endValue, duration);
			tweener.SetTarget(target);
			return tweener;
		}
	
		/// <summary>Tweens Image.fillAmount after clamping the requested value to the valid 0-1 range.</summary>
		public static TweenerCore<float, float, FloatOptions> DOFillAmount(this Image target, float endValue, float duration)
		{
			if (endValue > 1f)
			{
				endValue = 1f;
			}
			else if (endValue < 0f)
			{
				endValue = 0f;
			}
			TweenerCore<float, float, FloatOptions> tweener = DOTween.To(() => target.fillAmount, x =>
			{
				target.fillAmount = x;
			}, endValue, duration);
			tweener.SetTarget(target);
			return tweener;
		}
	
		/// <summary>Builds a sequence that steps the image color through each gradient key, scaling segment times to the total duration.</summary>
		public static Sequence DOGradientColor(this Image target, Gradient gradient, float duration)
		{
			Sequence sequence = DOTween.Sequence();
			GradientColorKey[] colors = gradient.colorKeys;
			int len = colors.Length;
			for (int i = 0; i < len; i++)
			{
				GradientColorKey colorKey = colors[i];
				if (i == 0 && colorKey.time <= 0f)
				{
					target.color = colorKey.color;
					continue;
				}
				float colorDuration = ((i == len - 1) ? (duration - sequence.Duration(includeLoops: false)) : (duration * ((i == 0) ? colorKey.time : (colorKey.time - colors[i - 1].time))));
				sequence.Append(target.DOColor(colorKey.color, colorDuration).SetEase(Ease.Linear));
			}
			sequence.SetTarget(target);
			return sequence;
		}
	
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOFlexibleSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweener = DOTween.To(() => new Vector2(target.flexibleWidth, target.flexibleHeight), x =>
			{
				target.flexibleWidth = x.x;
				target.flexibleHeight = x.y;
			}, endValue, duration);
			tweener.SetOptions(snapping).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOMinSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweener = DOTween.To(() => new Vector2(target.minWidth, target.minHeight), x =>
			{
				target.minWidth = x.x;
				target.minHeight = x.y;
			}, endValue, duration);
			tweener.SetOptions(snapping).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOPreferredSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweener = DOTween.To(() => new Vector2(target.preferredWidth, target.preferredHeight), x =>
			{
				target.preferredWidth = x.x;
				target.preferredHeight = x.y;
			}, endValue, duration);
			tweener.SetOptions(snapping).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Color, Color, ColorOptions> DOColor(this Outline target, Color endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweener = DOTween.To(() => target.effectColor, x =>
			{
				target.effectColor = x;
			}, endValue, duration);
			tweener.SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Color, Color, ColorOptions> DOFade(this Outline target, float endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweener = DOTween.ToAlpha(() => target.effectColor, x =>
			{
				target.effectColor = x;
			}, endValue, duration);
			tweener.SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOScale(this Outline target, Vector2 endValue, float duration)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweener = DOTween.To(() => target.effectDistance, x =>
			{
				target.effectDistance = x;
			}, endValue, duration);
			tweener.SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPos(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweener = DOTween.To(() => target.anchoredPosition, x =>
			{
				target.anchoredPosition = x;
			}, endValue, duration);
			tweener.SetOptions(snapping).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPosX(this RectTransform target, float endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweener = DOTween.To(() => target.anchoredPosition, x =>
			{
				target.anchoredPosition = x;
			}, new Vector2(endValue, 0f), duration);
			tweener.SetOptions(AxisConstraint.X, snapping).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPosY(this RectTransform target, float endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweener = DOTween.To(() => target.anchoredPosition, x =>
			{
				target.anchoredPosition = x;
			}, new Vector2(0f, endValue), duration);
			tweener.SetOptions(AxisConstraint.Y, snapping).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3D(this RectTransform target, Vector3 endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector3, Vector3, VectorOptions> tweener = DOTween.To(() => target.anchoredPosition3D, x =>
			{
				target.anchoredPosition3D = x;
			}, endValue, duration);
			tweener.SetOptions(snapping).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DX(this RectTransform target, float endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector3, Vector3, VectorOptions> tweener = DOTween.To(() => target.anchoredPosition3D, x =>
			{
				target.anchoredPosition3D = x;
			}, new Vector3(endValue, 0f, 0f), duration);
			tweener.SetOptions(AxisConstraint.X, snapping).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DY(this RectTransform target, float endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector3, Vector3, VectorOptions> tweener = DOTween.To(() => target.anchoredPosition3D, x =>
			{
				target.anchoredPosition3D = x;
			}, new Vector3(0f, endValue, 0f), duration);
			tweener.SetOptions(AxisConstraint.Y, snapping).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DZ(this RectTransform target, float endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector3, Vector3, VectorOptions> tweener = DOTween.To(() => target.anchoredPosition3D, x =>
			{
				target.anchoredPosition3D = x;
			}, new Vector3(0f, 0f, endValue), duration);
			tweener.SetOptions(AxisConstraint.Z, snapping).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorMax(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweener = DOTween.To(() => target.anchorMax, x =>
			{
				target.anchorMax = x;
			}, endValue, duration);
			tweener.SetOptions(snapping).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorMin(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweener = DOTween.To(() => target.anchorMin, x =>
			{
				target.anchorMin = x;
			}, endValue, duration);
			tweener.SetOptions(snapping).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivot(this RectTransform target, Vector2 endValue, float duration)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweener = DOTween.To(() => target.pivot, x =>
			{
				target.pivot = x;
			}, endValue, duration);
			tweener.SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivotX(this RectTransform target, float endValue, float duration)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweener = DOTween.To(() => target.pivot, x =>
			{
				target.pivot = x;
			}, new Vector2(endValue, 0f), duration);
			tweener.SetOptions(AxisConstraint.X).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivotY(this RectTransform target, float endValue, float duration)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweener = DOTween.To(() => target.pivot, x =>
			{
				target.pivot = x;
			}, new Vector2(0f, endValue), duration);
			tweener.SetOptions(AxisConstraint.Y).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOSizeDelta(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweener = DOTween.To(() => target.sizeDelta, x =>
			{
				target.sizeDelta = x;
			}, endValue, duration);
			tweener.SetOptions(snapping).SetTarget(target);
			return tweener;
		}
	
		public static Tweener DOPunchAnchorPos(this RectTransform target, Vector2 punch, float duration, int vibrato = 10, float elasticity = 1f, bool snapping = false)
		{
			return DOTween.Punch(() => target.anchoredPosition, x =>
			{
				target.anchoredPosition = x;
			}, punch, duration, vibrato, elasticity).SetTarget(target).SetOptions(snapping);
		}
	
		public static Tweener DOShakeAnchorPos(this RectTransform target, float duration, float strength = 100f, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true)
		{
			return DOTween.Shake(() => target.anchoredPosition, x =>
			{
				target.anchoredPosition = x;
			}, duration, strength, vibrato, randomness, ignoreZAxis: true, fadeOut).SetTarget(target).SetSpecialStartupMode(SpecialStartupMode.SetShake)
				.SetOptions(snapping);
		}
	
		public static Tweener DOShakeAnchorPos(this RectTransform target, float duration, Vector2 strength, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true)
		{
			return DOTween.Shake(() => target.anchoredPosition, x =>
			{
				target.anchoredPosition = x;
			}, duration, strength, vibrato, randomness, fadeOut).SetTarget(target).SetSpecialStartupMode(SpecialStartupMode.SetShake)
				.SetOptions(snapping);
		}
	
		/// <summary>Animates a horizontal move blended with a looping eased vertical jump arc over the requested number of jumps.</summary>
		public static Sequence DOJumpAnchorPos(this RectTransform target, Vector2 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
		{
			if (numJumps < 1)
			{
				numJumps = 1;
			}
			float startPosY = 0f;
			float offsetY = -1f;
			bool offsetYSet = false;
			Sequence sequence = DOTween.Sequence();
			Tween yTween = DOTween.To(() => target.anchoredPosition, x =>
			{
				target.anchoredPosition = x;
			}, new Vector2(0f, jumpPower), duration / (float)(numJumps * 2)).SetOptions(AxisConstraint.Y, snapping).SetEase(Ease.OutQuad)
				.SetRelative()
				.SetLoops(numJumps * 2, LoopType.Yoyo)
				.OnStart(() =>
				{
					startPosY = target.anchoredPosition.y;
				});
			sequence.Append(DOTween.To(() => target.anchoredPosition, x =>
			{
				target.anchoredPosition = x;
			}, new Vector2(endValue.x, 0f), duration).SetOptions(AxisConstraint.X, snapping).SetEase(Ease.Linear)).Join(yTween)
				.SetTarget(target)
				.SetEase(DOTween.defaultEaseType);
			yTween.OnUpdate(() =>
			{
				if (!offsetYSet)
				{
					offsetYSet = true;
					offsetY = (sequence.isRelative ? endValue.y : (endValue.y - startPosY));
				}
				Vector3 pos = target.anchoredPosition;
				pos.y += DOVirtual.EasedValue(0f, offsetY, sequence.ElapsedDirectionalPercentage(), Ease.OutQuad);
				target.anchoredPosition = pos;
			});
			return sequence;
		}
	
		public static Tweener DONormalizedPos(this ScrollRect target, Vector2 endValue, float duration, bool snapping = false)
		{
			return DOTween.To(() => new Vector2(target.horizontalNormalizedPosition, target.verticalNormalizedPosition), x =>
			{
				target.horizontalNormalizedPosition = x.x;
				target.verticalNormalizedPosition = x.y;
			}, endValue, duration).SetOptions(snapping).SetTarget(target);
		}
	
		public static Tweener DOHorizontalNormalizedPos(this ScrollRect target, float endValue, float duration, bool snapping = false)
		{
			return DOTween.To(() => target.horizontalNormalizedPosition, x =>
			{
				target.horizontalNormalizedPosition = x;
			}, endValue, duration).SetOptions(snapping).SetTarget(target);
		}
	
		public static Tweener DOVerticalNormalizedPos(this ScrollRect target, float endValue, float duration, bool snapping = false)
		{
			return DOTween.To(() => target.verticalNormalizedPosition, x =>
			{
				target.verticalNormalizedPosition = x;
			}, endValue, duration).SetOptions(snapping).SetTarget(target);
		}
	
		public static TweenerCore<float, float, FloatOptions> DOValue(this Slider target, float endValue, float duration, bool snapping = false)
		{
			TweenerCore<float, float, FloatOptions> tweener = DOTween.To(() => target.value, x =>
			{
				target.value = x;
			}, endValue, duration);
			tweener.SetOptions(snapping).SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Color, Color, ColorOptions> DOColor(this Text target, Color endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweener = DOTween.To(() => target.color, x =>
			{
				target.color = x;
			}, endValue, duration);
			tweener.SetTarget(target);
			return tweener;
		}
	
		/// <summary>Counts a Text value from fromValue to endValue, optionally formatting with a culture-aware thousands separator.</summary>
		public static TweenerCore<int, int, NoOptions> DOCounter(this Text target, int fromValue, int endValue, float duration, bool addThousandsSeparator = true, CultureInfo culture = null)
		{
			int currentValue = fromValue;
			CultureInfo cInfo = ((!addThousandsSeparator) ? null : (culture ?? CultureInfo.InvariantCulture));
			TweenerCore<int, int, NoOptions> tweener = DOTween.To(() => currentValue, x =>
			{
				currentValue = x;
				target.text = (addThousandsSeparator ? x.ToString("N0", cInfo) : x.ToString());
			}, endValue, duration);
			tweener.SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<Color, Color, ColorOptions> DOFade(this Text target, float endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweener = DOTween.ToAlpha(() => target.color, x =>
			{
				target.color = x;
			}, endValue, duration);
			tweener.SetTarget(target);
			return tweener;
		}
	
		public static TweenerCore<string, string, StringOptions> DOText(this Text target, string endValue, float duration, bool richTextEnabled = true, ScrambleMode scrambleMode = ScrambleMode.None, string scrambleChars = null)
		{
			if (endValue == null)
			{
				if (Debugger.logPriority > 0)
				{
					Debugger.LogWarning("You can't pass a NULL string to DOText: an empty string will be used instead to avoid errors");
				}
				endValue = "";
			}
			TweenerCore<string, string, StringOptions> tweener = DOTween.To(() => target.text, x =>
			{
				target.text = x;
			}, endValue, duration);
			tweener.SetOptions(richTextEnabled, scrambleMode, scrambleChars).SetTarget(target);
			return tweener;
		}
	
		public static Tweener DOBlendableColor(this Graphic target, Color endValue, float duration)
		{
			endValue -= target.color;
			Color to = default(Color);
			return DOTween.To(() => to, x =>
			{
				Color diff = x - to;
				to = x;
				target.color += diff;
			}, endValue, duration).Blendable().SetTarget(target);
		}
	
		public static Tweener DOBlendableColor(this Image target, Color endValue, float duration)
		{
			endValue -= target.color;
			Color to = default(Color);
			return DOTween.To(() => to, x =>
			{
				Color diff = x - to;
				to = x;
				target.color += diff;
			}, endValue, duration).Blendable().SetTarget(target);
		}
	
		public static Tweener DOBlendableColor(this Text target, Color endValue, float duration)
		{
			endValue -= target.color;
			Color to = default(Color);
			return DOTween.To(() => to, x =>
			{
				Color diff = x - to;
				to = x;
				target.color += diff;
			}, endValue, duration).Blendable().SetTarget(target);
		}
	
		public static class Utils
		{
			/// <summary>Converts a position from one RectTransform into the local anchored space of another.</summary>
			public static Vector2 SwitchToRectTransform(RectTransform from, RectTransform to)
			{
				Vector2 fromPivotDerivedOffset = new Vector2(from.rect.width * 0.5f + from.rect.xMin, from.rect.height * 0.5f + from.rect.yMin);
				Vector2 screenP = RectTransformUtility.WorldToScreenPoint(null, from.position);
				screenP += fromPivotDerivedOffset;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(to, screenP, null, out Vector2 localPoint);
				Vector2 pivotDerivedOffset = new Vector2(to.rect.width * 0.5f + to.rect.xMin, to.rect.height * 0.5f + to.rect.yMin);
				return to.anchoredPosition + localPoint - pivotDerivedOffset;
			}
		}
	}
	
}
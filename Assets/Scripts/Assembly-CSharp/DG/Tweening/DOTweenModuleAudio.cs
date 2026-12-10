using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Audio;

namespace DG.Tweening
{
	/// <summary>DOTween extension methods for tweening AudioSource volume/pitch and AudioMixer exposed float parameters, plus batch control of tweens targeting an AudioMixer.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-12-33-796Z-d2e7afed", Notes = 0)]
	public static class DOTweenModuleAudio
	{
		/// <summary>Tweens AudioSource.volume to endValue, clamped to the valid 0..1 volume range.</summary>
		public static TweenerCore<float, float, FloatOptions> DOFade(this AudioSource target, float endValue, float duration)
		{
			if (endValue < 0f)
			{
				endValue = 0f;
			}
			else if (endValue > 1f)
			{
				endValue = 1f;
			}
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() => target.volume, x => target.volume = x, endValue, duration);
			tweenerCore.SetTarget(target);
			return tweenerCore;
		}
	
		public static TweenerCore<float, float, FloatOptions> DOPitch(this AudioSource target, float endValue, float duration)
		{
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() => target.pitch, x => target.pitch = x, endValue, duration);
			tweenerCore.SetTarget(target);
			return tweenerCore;
		}
	
		/// <summary>Tweens an exposed AudioMixer float parameter (by name) from its current value to endValue.</summary>
		public static TweenerCore<float, float, FloatOptions> DOSetFloat(this AudioMixer target, string floatName, float endValue, float duration)
		{
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() =>
			{
				target.GetFloat(floatName, out float value);
				return value;
			}, x => target.SetFloat(floatName, x), endValue, duration);
			tweenerCore.SetTarget(target);
			return tweenerCore;
		}
	
		/// <summary>Completes all tweens targeting the given AudioMixer, optionally firing their callbacks.</summary>
		public static int DOComplete(this AudioMixer target, bool withCallbacks = false)
		{
			return DOTween.Complete(target, withCallbacks);
		}
	
		public static int DOKill(this AudioMixer target, bool complete = false)
		{
			return DOTween.Kill(target, complete);
		}
	
		public static int DOFlip(this AudioMixer target)
		{
			return DOTween.Flip(target);
		}
	
		public static int DOGoto(this AudioMixer target, float to, bool andPlay = false)
		{
			return DOTween.Goto(target, to, andPlay);
		}
	
		public static int DOPause(this AudioMixer target)
		{
			return DOTween.Pause(target);
		}
	
		public static int DOPlay(this AudioMixer target)
		{
			return DOTween.Play(target);
		}
	
		public static int DOPlayBackwards(this AudioMixer target)
		{
			return DOTween.PlayBackwards(target);
		}
	
		public static int DOPlayForward(this AudioMixer target)
		{
			return DOTween.PlayForward(target);
		}
	
		public static int DORestart(this AudioMixer target)
		{
			return DOTween.Restart(target);
		}
	
		public static int DORewind(this AudioMixer target)
		{
			return DOTween.Rewind(target);
		}
	
		public static int DOSmoothRewind(this AudioMixer target)
		{
			return DOTween.SmoothRewind(target);
		}
	
		public static int DOTogglePause(this AudioMixer target)
		{
			return DOTween.TogglePause(target);
		}
	}
	
}
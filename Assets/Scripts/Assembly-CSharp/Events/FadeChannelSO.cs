using UnityEngine;
using UnityEngine.Events;

/// <summary>ScriptableObject event channel that broadcasts screen-fade requests, consumed by FadeController to animate the full-screen image.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
[CreateAssetMenu]
public class FadeChannelSO : DescriptionBaseSO
{
	/// <summary>Broadcast as (fadeIn, durationSeconds, targetColor); subscribers such as FadeController tween the screen toward targetColor.</summary>
	public UnityAction<bool, float, Color> OnEventRaised;

	/// <summary>Requests a fade-in over the given duration using a fully transparent target color to reveal the scene.</summary>
	public void FadeIn(float duration)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(arg0: true, duration, default);
		}
	}

	/// <summary>Requests a fade-out over the given duration using opaque black to cover the screen before a scene transition.</summary>
	public void FadeOut(float duration)
	{
		if (OnEventRaised != null)
		{
			Color color = new Color(0f, 0f, 0f, 1f);
			OnEventRaised(arg0: false, duration, color);
		}
	}

	/// <summary>Forwards a fade request with explicit direction and target color to the channel's subscribers.</summary>
	private void Fade(bool fadeIn, float duration, Color color)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(fadeIn, duration, color);
		}
	}
}

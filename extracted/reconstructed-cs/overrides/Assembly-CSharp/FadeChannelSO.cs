using UnityEngine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
[CreateAssetMenu]
public class FadeChannelSO : DescriptionBaseSO
{
	public UnityAction<bool, float, Color> OnEventRaised;

	public void FadeIn(float duration)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(arg0: true, duration, default);
		}
	}

	public void FadeOut(float duration)
	{
		if (OnEventRaised != null)
		{
			Color color = new Color(0f, 0f, 0f, 1f);
			OnEventRaised(arg0: false, duration, color);
		}
	}

	private void Fade(bool fadeIn, float duration, Color color)
	{
		if (OnEventRaised != null)
		{
			OnEventRaised(fadeIn, duration, color);
		}
	}
}

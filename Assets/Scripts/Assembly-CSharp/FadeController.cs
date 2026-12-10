using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Subscribes to a FadeChannelSO event channel and tweens the assigned Image's color when a fade request is raised.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class FadeController : MonoBehaviour
{
	/// <summary>ScriptableObject event channel whose OnEventRaised (fadeIn, duration, desiredColor) is bound to InitiateFade.</summary>
	[SerializeField]
	private FadeChannelSO _fadeChannelSO;

	/// <summary>Full-screen Image whose color is blended toward the requested fade color.</summary>
	[SerializeField]
	private Image _imageComponent;

	private void OnEnable()
	{
		_fadeChannelSO.OnEventRaised += InitiateFade;
	}

	private void OnDisable()
	{
		_fadeChannelSO.OnEventRaised -= InitiateFade;
	}

	/// <summary>Event handler that starts a blendable color tween on the image; fadeIn is unused because the target color already encodes direction.</summary>
	private void InitiateFade(bool fadeIn, float duration, Color desiredColor)
	{
		Tweener tweener = _imageComponent.DOBlendableColor(desiredColor, duration);
	}
}

using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class FadeController : MonoBehaviour
{
	[SerializeField]
	private FadeChannelSO _fadeChannelSO;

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

	private void InitiateFade(bool fadeIn, float duration, Color desiredColor)
	{
		Tweener tweener = _imageComponent.DOBlendableColor(desiredColor, duration);
	}
}

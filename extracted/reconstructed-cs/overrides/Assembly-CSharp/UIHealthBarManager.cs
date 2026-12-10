using System;
using UnityEngine;
using UnityEngine.Events;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UIHealthBarManager : MonoBehaviour
{
	[SerializeField]
	private HealthSO _protagonistHealth;

	[SerializeField]
	private HealthConfigSO _healthConfig;

	[SerializeField]
	private UIHeartDisplay[] _heartImages;

	[SerializeField]
	private VoidEventChannelSO _UIUpdateNeeded;

	private void OnEnable()
	{
		_UIUpdateNeeded.OnEventRaised += UpdateHeartImages;
		InitializeHealthBar();
	}

	private void OnDestroy()
	{
		_UIUpdateNeeded.OnEventRaised -= UpdateHeartImages;
	}

	private void InitializeHealthBar()
	{
		_protagonistHealth.SetMaxHealth(_healthConfig.InitialHealth);
		_protagonistHealth.SetCurrentHealth(_healthConfig.InitialHealth);
		UpdateHeartImages();
	}

	private void UpdateHeartImages()
	{
		int healthPerHeart = _protagonistHealth.MaxHealth / _heartImages.Length;
		float heartValue = healthPerHeart;
		int fullHearts = (int)Math.Floor((float)_protagonistHealth.CurrentHealth / heartValue);
		for (int i = 0; i < _heartImages.Length; i++)
		{
			float percent;
			if (i < fullHearts)
			{
				percent = 1f;
			}
			else if (i == fullHearts)
			{
				percent = ((float)_protagonistHealth.CurrentHealth - fullHearts * heartValue) / heartValue;
			}
			else
			{
				percent = 0f;
			}
			_heartImages[i].SetImage(percent);
		}
	}
}

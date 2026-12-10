using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Initializes the protagonist's runtime health from the health config and redistributes it across heart displays whenever the UI-update event channel fires.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UIHealthBarManager : MonoBehaviour
{
	[SerializeField]
	private HealthSO _protagonistHealth;

	[SerializeField]
	private HealthConfigSO _healthConfig;

	/// <summary>Heart displays in order; each covers an equal share (max health / count) of the total health.</summary>
	[SerializeField]
	private UIHeartDisplay[] _heartImages;

	/// <summary>Event channel raised on health changes to refresh the heart fill amounts.</summary>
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

	/// <summary>Sets both max and current health to the config's initial value and refreshes the hearts.</summary>
	private void InitializeHealthBar()
	{
		_protagonistHealth.SetMaxHealth(_healthConfig.InitialHealth);
		_protagonistHealth.SetCurrentHealth(_healthConfig.InitialHealth);
		UpdateHeartImages();
	}

	/// <summary>Gives fully-filled hearts, then a partial fill for the boundary heart, and empty hearts for the remainder.</summary>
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

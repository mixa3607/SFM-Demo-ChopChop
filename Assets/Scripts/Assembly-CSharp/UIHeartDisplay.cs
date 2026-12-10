using UnityEngine;
using UnityEngine.UI;

/// <summary>Single heart icon driven by UIHealthBarManager: fills its sliding image by a 0-1 percent and swaps combat visuals based on the shared combat-state event channel.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class UIHeartDisplay : MonoBehaviour
{
	/// <summary>Radial-fill image whose fillAmount is set to the heart's remaining health fraction.</summary>
	[SerializeField]
	private Image _slidingImage;

	/// <summary>Overlay shown only while the combat-state channel reports active combat.</summary>
	[SerializeField]
	private Image _combatBackgroundImage;

	/// <summary>Heart background whose alpha fades to 0.5 when the heart is empty and is opaque otherwise.</summary>
	[SerializeField]
	private Image _backgroundImage;

	/// <summary>Shared event channel that toggles combat visuals for every heart display.</summary>
	[SerializeField]
	private BoolEventChannelSO _combatStateEvent;

	private void OnEnable()
	{
		_combatStateEvent.OnEventRaised += OnCombatState;
	}

	private void OnDisable()
	{
		_combatStateEvent.OnEventRaised -= OnCombatState;
	}

	/// <summary>Applies a 0-1 fill fraction to the sliding image and dims the background when the heart is empty.</summary>
	public void SetImage(float percent)
	{
		_slidingImage.fillAmount = percent;
		_backgroundImage.color = new Color(_backgroundImage.color.r, _backgroundImage.color.g, _backgroundImage.color.b, (percent == 0f) ? 0.5f : 1f);
	}

	private void OnCombatState(bool isCombat)
	{
		_combatBackgroundImage.gameObject.SetActive(isCombat);
	}
}

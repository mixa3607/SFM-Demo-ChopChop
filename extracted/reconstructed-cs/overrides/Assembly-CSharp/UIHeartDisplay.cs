using UnityEngine;
using UnityEngine.UI;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class UIHeartDisplay : MonoBehaviour
{
	[SerializeField]
	private Image _slidingImage;

	[SerializeField]
	private Image _combatBackgroundImage;

	[SerializeField]
	private Image _backgroundImage;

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

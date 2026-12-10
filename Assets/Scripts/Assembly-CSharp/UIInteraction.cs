using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Interaction prompt panel that resolves an InteractionSO by type and shows its icon; driven by UIManager.SetInteractionPanel.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class UIInteraction : MonoBehaviour
{
	[SerializeField]
	private List<InteractionSO> _listInteractions;

	[SerializeField]
	private Image _interactionIcon;

	/// <summary>Looks up the configured InteractionSO matching the given type and assigns its icon to the panel image.</summary>
	public void FillInteractionPanel(InteractionType interactionType)
	{
		if (_listInteractions == null)
		{
			return;
		}
		if (_listInteractions.FindIndex((InteractionSO interaction) => interaction.InteractionType == interactionType) != -1)
		{
			InteractionSO interactionSO = _listInteractions.Find((InteractionSO interaction) => interaction.InteractionType == interactionType);
			_interactionIcon.sprite = interactionSO.InteractionIcon;
		}
	}
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class UIInteraction : MonoBehaviour
{
	[SerializeField]
	private List<InteractionSO> _listInteractions;

	[SerializeField]
	private Image _interactionIcon;

	public void FillInteractionPanel(InteractionType interactionType)
	{
		if (_listInteractions == null)
		{
			return;
		}
		if (_listInteractions.FindIndex((InteractionSO o) => o.InteractionType == interactionType) != -1)
		{
			InteractionSO interactionSO = _listInteractions.Find((InteractionSO o) => o.InteractionType == interactionType);
			_interactionIcon.sprite = interactionSO.InteractionIcon;
		}
	}
}

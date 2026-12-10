using UnityEngine;
using UnityEngine.Localization;

/// <summary>ScriptableObject describing a single interaction (localized name, icon, and type) that UIInteraction selects by InteractionType to populate the interaction panel.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class InteractionSO : ScriptableObject
{
	[SerializeField]
	private LocalizedString _interactionName;

	[SerializeField]
	private Sprite _interactionIcon;

	[SerializeField]
	private InteractionType _interactionType;

	public Sprite InteractionIcon => _interactionIcon;

	public LocalizedString InteractionName => _interactionName;

	public InteractionType InteractionType => _interactionType;
}

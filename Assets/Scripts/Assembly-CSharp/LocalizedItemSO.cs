using UnityEngine;
using UnityEngine.Localization;

/// <summary>ItemSO variant that opts into the localization system, overriding IsLocalized and supplying a LocalizedSprite preview instead of the base Sprite.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class LocalizedItemSO : ItemSO
{
	/// <summary>Serialized opt-in flag returned by IsLocalized so consumers know to resolve this item's text and preview through localization tables.</summary>
	[SerializeField]
	private bool _isLocalized;

	[SerializeField]
	private LocalizedSprite _localizePreviewImage;

	public override bool IsLocalized => _isLocalized;

	public override LocalizedSprite LocalizePreviewImage => _localizePreviewImage;
}

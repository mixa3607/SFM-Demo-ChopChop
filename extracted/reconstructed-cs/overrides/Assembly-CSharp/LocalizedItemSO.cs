using UnityEngine;
using UnityEngine.Localization;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class LocalizedItemSO : ItemSO
{
	[SerializeField]
	private bool _isLocalized;

	[SerializeField]
	private LocalizedSprite _localizePreviewImage;

	public override bool IsLocalized => _isLocalized;

	public override LocalizedSprite LocalizePreviewImage => _localizePreviewImage;
}

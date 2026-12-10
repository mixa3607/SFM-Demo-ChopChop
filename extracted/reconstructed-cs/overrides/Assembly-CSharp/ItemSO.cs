using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class ItemSO : SerializableScriptableObject
{
	[SerializeField]
	private LocalizedString _name;

	[SerializeField]
	private Sprite _previewImage;

	[SerializeField]
	private LocalizedString _description;

	[SerializeField]
	private int _healthResorationValue;

	[SerializeField]
	private ItemTypeSO _itemType;

	[SerializeField]
	private GameObject _prefab;

	public LocalizedString Name => _name;

	public Sprite PreviewImage => _previewImage;

	public LocalizedString Description => _description;

	public int HealthResorationValue => _healthResorationValue;

	public ItemTypeSO ItemType => _itemType;

	public GameObject Prefab => _prefab;

	public virtual List<ItemStack> IngredientsList { get; }

	public virtual ItemSO ResultingDish { get; }

	public virtual bool IsLocalized { get; }

	public virtual LocalizedSprite LocalizePreviewImage { get; }
}

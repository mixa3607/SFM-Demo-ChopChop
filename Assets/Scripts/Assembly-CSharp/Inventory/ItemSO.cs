using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

/// <summary>Scriptable object describing an inventory item's localized name, description, preview sprite, item type, world prefab, and health restoration; recipe and localized variants override its virtual recipe fields.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
[CreateAssetMenu]
public class ItemSO : SerializableScriptableObject
{
	/// <summary>Localized item name displayed in inventory and inspector UI via UIInspectorDescription.</summary>
	[SerializeField]
	private LocalizedString _name;

	/// <summary>Sprite used as the item's inventory icon.</summary>
	[SerializeField]
	private Sprite _previewImage;

	/// <summary>Localized flavor text shown in the item inspector.</summary>
	[SerializeField]
	private LocalizedString _description;

	/// <summary>Health restored when the dish is eaten; UIInspectorDescription shows it as "+N" only when greater than zero.</summary>
	[SerializeField]
	private int _healthResorationValue;

	/// <summary>Item type whose ActionType drives interaction behavior (for example Cook opens the ingredients inspector) and inventory tab.</summary>
	[SerializeField]
	private ItemTypeSO _itemType;

	/// <summary>World prefab instantiated for collectable pickups and dropped items.</summary>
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

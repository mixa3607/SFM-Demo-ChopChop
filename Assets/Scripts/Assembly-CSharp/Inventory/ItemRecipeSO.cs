using System.Collections.Generic;
using UnityEngine;

/// <summary>ScriptableObject recipe asset that supplies ItemSO's virtual recipe contract: the required ingredient stacks and the dish produced when combined.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class ItemRecipeSO : ItemSO
{
	/// <summary>Ingredient stacks (item plus amount) consumed to craft the recipe's dish.</summary>
	[SerializeField]
	private List<ItemStack> _ingredientsList = new List<ItemStack>();

	/// <summary>Item spawned when all ingredient requirements are fulfilled.</summary>
	[SerializeField]
	private ItemSO _resultingDish;

	public override List<ItemStack> IngredientsList => _ingredientsList;

	public override ItemSO ResultingDish => _resultingDish;
}

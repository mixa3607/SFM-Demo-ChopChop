using System.Collections.Generic;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
[CreateAssetMenu]
public class ItemRecipeSO : ItemSO
{
	[SerializeField]
	private List<ItemStack> _ingredientsList = new List<ItemStack>();

	[SerializeField]
	private ItemSO _resultingDish;

	public override List<ItemStack> IngredientsList => _ingredientsList;

	public override ItemSO ResultingDish => _resultingDish;
}

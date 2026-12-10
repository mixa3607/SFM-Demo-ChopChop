using System.Collections.Generic;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class UIInventoryInspector : MonoBehaviour
{
	[SerializeField]
	private UIInspectorDescription _inspectorDescription;

	[SerializeField]
	private UIInspectorIngredients _recipeIngredients;

	public void FillInspector(ItemSO itemToInspect, bool[] availabilityArray = null)
	{
		ItemTypeSO itemType = itemToInspect.ItemType;
		ItemInventoryActionType actionType = itemType.ActionType;
		_inspectorDescription.FillDescription(itemToInspect);
		if (actionType == ItemInventoryActionType.Cook && availabilityArray != null)
		{
			UIInspectorIngredients recipeIngredients = _recipeIngredients;
			List<ItemStack> ingredientsList = itemToInspect.IngredientsList;
			recipeIngredients.FillIngredients(ingredientsList, availabilityArray);
			GameObject gameObject = _recipeIngredients.gameObject;
			gameObject.SetActive(value: true);
		}
		else
		{
			GameObject gameObject2 = _recipeIngredients.gameObject;
			gameObject2.SetActive(value: false);
		}
	}
}

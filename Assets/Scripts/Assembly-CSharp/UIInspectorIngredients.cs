using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Pools the ingredient row fillers that display a cookable item's recipe inside the inventory inspector.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class UIInspectorIngredients : MonoBehaviour
{
	/// <summary>Pre-instantiated ingredient row fillers reused for each inspected recipe.</summary>
	[SerializeField]
	private List<UIInspectorIngredientFiller> _instantiatedGameObjects;

	/// <summary>Populates available rows with each ingredient and per-ingredient availability, hiding surplus rows and logging when the recipe exceeds the pooled row count.</summary>
	public void FillIngredients(List<ItemStack> listofIngredients, bool[] availabilityArray)
	{
		int count = Math.Max(listofIngredients.Count, _instantiatedGameObjects.Count);
		for (int i = 0; i < count; i++)
		{
			if (i < listofIngredients.Count)
			{
				if (i >= _instantiatedGameObjects.Count)
				{
					Debug.Log("Maximum ingredients reached");
					continue;
				}
				_instantiatedGameObjects[i].FillIngredient(listofIngredients[i], availabilityArray[i]);
				_instantiatedGameObjects[i].gameObject.SetActive(value: true);
			}
			else if (i < _instantiatedGameObjects.Count)
			{
				_instantiatedGameObjects[i].gameObject.SetActive(value: false);
			}
		}
	}

	public UIInspectorIngredients()
	{
		_instantiatedGameObjects = new List<UIInspectorIngredientFiller>();
	}
}

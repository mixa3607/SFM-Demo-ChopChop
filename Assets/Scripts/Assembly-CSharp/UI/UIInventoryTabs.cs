using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Refreshes the vertical strip of inventory category tabs and raises TabChanged when a tab is clicked, consumed by UIInventory.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class UIInventoryTabs : MonoBehaviour
{
	[SerializeField]
	private List<UIInventoryTab> _instantiatedGameObjects;

	/// <summary>Whether the VerticalLayoutGroup should be disabled on the next OnEnable after the one-second layout settling delay.</summary>
	private bool _canDisableLayout;

	public event UnityAction<InventoryTabSO> TabChanged;

	/// <summary>Binds each tab to its InventoryTabSO, marks the matching one selected, deactivates surplus tabs, and defers layout-group shutdown unless inactive.</summary>
	public void SetTabs(List<InventoryTabSO> typesList, InventoryTabSO selectedType)
	{
		if (_instantiatedGameObjects == null)
		{
			_instantiatedGameObjects = new List<UIInventoryTab>();
		}
		if (gameObject.GetComponent<VerticalLayoutGroup>() != null)
		{
			gameObject.GetComponent<VerticalLayoutGroup>().enabled = true;
		}
		int tabSlotCount = Math.Max(typesList.Count, _instantiatedGameObjects.Count);
		for (int i = 0; i < tabSlotCount; i++)
		{
			if (i < typesList.Count)
			{
				if (i >= _instantiatedGameObjects.Count)
				{
					Debug.LogError("Maximum tabs reached");
				}
				InventoryTabSO inventoryTabSO = typesList[i];
				bool isSelected = inventoryTabSO == selectedType;
				_instantiatedGameObjects[i].SetTab(typesList[i], isSelected);
				_instantiatedGameObjects[i].gameObject.SetActive(true);
				_instantiatedGameObjects[i].TabClicked += ChangeTab;
			}
			else if (i < _instantiatedGameObjects.Count)
			{
				_instantiatedGameObjects[i].gameObject.SetActive(false);
			}
		}
		if (!isActiveAndEnabled)
		{
			_canDisableLayout = true;
			return;
		}
		StartCoroutine(waitBeforeDesactiveLayout());
	}

	/// <summary>Keeps the VerticalLayoutGroup enabled for one second so tab layout settles, then disables it.</summary>
	private IEnumerator waitBeforeDesactiveLayout()
	{
		yield return new WaitForSeconds(1f);
		if (gameObject.GetComponent<VerticalLayoutGroup>() != null)
		{
			gameObject.GetComponent<VerticalLayoutGroup>().enabled = false;
			_canDisableLayout = false;
		}
	}

	public void ChangeTabSelection(InventoryTabSO selectedType)
	{
		for (int i = 0; i < _instantiatedGameObjects.Count; i++)
		{
			bool isSelected = _instantiatedGameObjects[i]._currentTabType == selectedType;
			_instantiatedGameObjects[i].UpdateState(isSelected);
		}
	}

	private void OnDisable()
	{
		for (int i = 0; i < _instantiatedGameObjects.Count; i++)
		{
			_instantiatedGameObjects[i].TabClicked -= ChangeTab;
		}
	}

	private void OnEnable()
	{
		if (gameObject.GetComponent<VerticalLayoutGroup>() != null && _canDisableLayout)
		{
			gameObject.GetComponent<VerticalLayoutGroup>().enabled = false;
			_canDisableLayout = false;
		}
	}

	private void ChangeTab(InventoryTabSO newTabType)
	{
		TabChanged(newTabType);
	}
}

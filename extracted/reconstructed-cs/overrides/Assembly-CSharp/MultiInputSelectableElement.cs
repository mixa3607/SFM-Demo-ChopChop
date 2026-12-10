using UnityEngine;
using UnityEngine.EventSystems;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class MultiInputSelectableElement : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler
{
	private MenuSelectionHandler _menuSelectionHandler;

	private void Awake()
	{
		_menuSelectionHandler = transform.root.gameObject.GetComponentInChildren<MenuSelectionHandler>(includeInactive: false);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		MenuSelectionHandler menuSelectionHandler = _menuSelectionHandler;
		GameObject uIElement = gameObject;
		menuSelectionHandler.HandleMouseEnter(uIElement);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		MenuSelectionHandler menuSelectionHandler = _menuSelectionHandler;
		GameObject uIElement = gameObject;
		menuSelectionHandler.HandleMouseExit(uIElement);
	}

	public void OnSelect(BaseEventData eventData)
	{
		MenuSelectionHandler menuSelectionHandler = _menuSelectionHandler;
		GameObject uIElement = gameObject;
		menuSelectionHandler.UpdateSelection(uIElement);
	}
}

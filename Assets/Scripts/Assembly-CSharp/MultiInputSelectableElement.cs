using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Forwards pointer-enter, pointer-exit, and selection events to the MenuSelectionHandler resolved under the transform root, keeping mouse and gamepad navigation in sync.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-09-51-312Z-0fdcd855", Notes = 0)]
public class MultiInputSelectableElement : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler
{
	/// <summary>Shared handler cached in Awake from the root's children; receives every forwarded navigation event.</summary>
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

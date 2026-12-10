using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Button that routes pointer/selection changes to the root MenuSelectionHandler so mouse and keyboard navigation stay in sync.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 1)]
public class MultiInputButton : Button
{
	/// <summary>Set when this button receives a selection event; read-only in the inspector for debugging which menu item is active.</summary>
	[ReadOnly]
	public bool IsSelected;

	private MenuSelectionHandler _menuSelectionHandler;

	private new void Awake()
	{
		Transform root = transform.root;
		GameObject rootObject = root.gameObject;
		_menuSelectionHandler = rootObject.GetComponentInChildren<MenuSelectionHandler>(includeInactive: false);
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		_menuSelectionHandler.HandleMouseEnter(gameObject);
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		_menuSelectionHandler.HandleMouseExit(gameObject);
	}

	public override void OnSelect(BaseEventData eventData)
	{
		IsSelected = true;
		_menuSelectionHandler.UpdateSelection(gameObject);
		base.OnSelect(eventData);
	}

	/// <summary>Lazily resolves the root MenuSelectionHandler if Awake ran before the handler existed, then re-pushes selection.</summary>
	public void UpdateSelected()
	{
		if (_menuSelectionHandler == null)
		{
			Transform root = transform.root;
			GameObject rootObject = root.gameObject;
			_menuSelectionHandler = rootObject.GetComponentInChildren<MenuSelectionHandler>(includeInactive: false);
		}
		_menuSelectionHandler.UpdateSelection(gameObject);
	}

	/// <summary>Suppresses submission while the mouse button is held on a different element, and replays the pressed fade via an unscaled-time coroutine.</summary>
	public override void OnSubmit(BaseEventData eventData)
	{
		if (!_menuSelectionHandler.AllowsSubmit())
		{
			return;
		}

		if (IsActive() && IsInteractable())
		{
			UISystemProfilerApi.AddMarker("Button.onClick", this);
			onClick.Invoke();
		}

		if (IsActive() && IsInteractable())
		{
			DoStateTransition(SelectionState.Pressed, instant: false);
			StartCoroutine(OnFinishSubmitRoutine());
		}

		IEnumerator OnFinishSubmitRoutine()
		{
			float fadeTime = colors.fadeDuration;
			float elapsedTime = 0f;
			while (elapsedTime < fadeTime)
			{
				elapsedTime += Time.unscaledDeltaTime;
				yield return null;
			}
			DoStateTransition(currentSelectionState, instant: false);
		}
	}
}

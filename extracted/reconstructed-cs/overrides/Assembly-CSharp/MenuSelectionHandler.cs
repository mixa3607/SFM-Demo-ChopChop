using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 1)]
public class MenuSelectionHandler : MonoBehaviour
{
	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	[ReadOnly]
	private GameObject _defaultSelection;

	[SerializeField]
	[ReadOnly]
	private GameObject _currentSelection;

	[SerializeField]
	[ReadOnly]
	private GameObject _mouseSelection;

	private void OnEnable()
	{
		_inputReader.MenuMouseMoveEvent += HandleMoveCursor;
		_inputReader.MoveSelectionEvent += HandleMoveSelection;
		StartCoroutine(SelectDefault());
	}

	private void OnDisable()
	{
		_inputReader.MenuMouseMoveEvent -= HandleMoveCursor;
		_inputReader.MoveSelectionEvent -= HandleMoveSelection;
	}

	public void UpdateDefault(GameObject newDefault)
	{
		_defaultSelection = newDefault;
	}

	private IEnumerator SelectDefault()
	{
		yield return new WaitForSeconds(0.03f);
		if (_defaultSelection != null)
		{
			UpdateSelection(_defaultSelection);
		}
	}

	public void Unselect()
	{
		_currentSelection = null;
		if (EventSystem.current != null)
		{
			EventSystem.current.SetSelectedGameObject(null);
		}
	}

	private void HandleMoveSelection()
	{
		Cursor.visible = false;
		if (EventSystem.current.currentSelectedGameObject == null)
		{
			EventSystem.current.SetSelectedGameObject(_currentSelection);
		}
	}

	private void HandleMoveCursor()
	{
		if (_mouseSelection != null)
		{
			EventSystem.current.SetSelectedGameObject(_mouseSelection);
		}
		Cursor.visible = true;
	}

	public void HandleMouseEnter(GameObject UIElement)
	{
		_mouseSelection = UIElement;
		EventSystem.current.SetSelectedGameObject(UIElement);
	}

	public void HandleMouseExit(GameObject UIElement)
	{
		if ((EventSystem.current.currentSelectedGameObject == null && UIElement == null) || EventSystem.current.currentSelectedGameObject == UIElement)
		{
			_mouseSelection = null;
			EventSystem.current.SetSelectedGameObject(_currentSelection);
		}
	}

	public bool AllowsSubmit()
	{
		if (Mouse.current.leftButton.isPressed)
		{
			if (_mouseSelection == null)
			{
				return false;
			}
			return _mouseSelection == _currentSelection;
		}
		return true;
	}

	public void UpdateSelection(GameObject UIElement)
	{
		if (UIElement.GetComponent<MultiInputSelectableElement>() != null || UIElement.GetComponent<MultiInputButton>() != null)
		{
			_mouseSelection = UIElement;
			_currentSelection = UIElement;
		}
	}

	private void Update()
	{
		if (EventSystem.current == null)
		{
			return;
		}
		if (EventSystem.current.currentSelectedGameObject == null && _currentSelection != null)
		{
			EventSystem.current.SetSelectedGameObject(_currentSelection);
		}
	}
}

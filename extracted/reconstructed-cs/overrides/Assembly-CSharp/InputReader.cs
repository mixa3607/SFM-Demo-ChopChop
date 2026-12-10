using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
[CreateAssetMenu]
public class InputReader : DescriptionBaseSO, GameInput.IGameplayActions, GameInput.IDialoguesActions, GameInput.IMenusActions, GameInput.ICheatsActions
{
	[Space]
	[SerializeField]
	private GameStateSO _gameStateManager;

	public event UnityAction JumpEvent = delegate
	{
	};

	public event UnityAction JumpCanceledEvent = delegate
	{
	};

	public event UnityAction AttackEvent = delegate
	{
	};

	public event UnityAction AttackCanceledEvent = delegate
	{
	};

	public event UnityAction InteractEvent = delegate
	{
	};

	public event UnityAction InventoryActionButtonEvent = delegate
	{
	};

	public event UnityAction SaveActionButtonEvent = delegate
	{
	};

	public event UnityAction ResetActionButtonEvent = delegate
	{
	};

	public event UnityAction<Vector2> MoveEvent = delegate
	{
	};

	public event UnityAction<Vector2, bool> CameraMoveEvent = delegate
	{
	};

	public event UnityAction EnableMouseControlCameraEvent = delegate
	{
	};

	public event UnityAction DisableMouseControlCameraEvent = delegate
	{
	};

	public event UnityAction StartedRunning = delegate
	{
	};

	public event UnityAction StoppedRunning = delegate
	{
	};

	public event UnityAction MoveSelectionEvent = delegate
	{
	};

	public event UnityAction AdvanceDialogueEvent = delegate
	{
	};

	public event UnityAction MenuMouseMoveEvent = delegate
	{
	};

	public event UnityAction MenuClickButtonEvent = delegate
	{
	};

	public event UnityAction MenuUnpauseEvent = delegate
	{
	};

	public event UnityAction MenuPauseEvent = delegate
	{
	};

	public event UnityAction MenuCloseEvent = delegate
	{
	};

	public event UnityAction OpenInventoryEvent = delegate
	{
	};

	public event UnityAction CloseInventoryEvent = delegate
	{
	};

	public event UnityAction<float> TabSwitched = delegate
	{
	};

	public event UnityAction CheatMenuEvent = delegate
	{
	};

	private GameInput _gameInput;

	private void OnEnable()
	{
		if (_gameInput == null)
		{
			_gameInput = new GameInput();
			_gameInput.Menus.SetCallbacks(this);
			_gameInput.Gameplay.SetCallbacks(this);
			_gameInput.Dialogues.SetCallbacks(this);
			_gameInput.Cheats.SetCallbacks(this);
		}
	}

	private void OnDisable()
	{
		DisableAllInput();
	}

	public void OnAttack(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			AttackEvent.Invoke();
		}
		else if (context.canceled)
		{
			AttackCanceledEvent.Invoke();
		}
	}

	public void OnOpenInventory(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			OpenInventoryEvent.Invoke();
		}
	}

	public void OnCancel(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			MenuCloseEvent.Invoke();
		}
	}

	public void OnInventoryActionButton(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			InventoryActionButtonEvent.Invoke();
		}
	}

	public void OnSaveActionButton(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			SaveActionButtonEvent.Invoke();
		}
	}

	public void OnResetActionButton(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			ResetActionButtonEvent.Invoke();
		}
	}

	public void OnInteract(InputAction.CallbackContext context)
	{
		if (context.performed && _gameStateManager.CurrentGameState == GameState.Gameplay)
		{
			InteractEvent.Invoke();
		}
	}

	public void OnJump(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			JumpEvent.Invoke();
		}
		if (context.canceled)
		{
			JumpCanceledEvent.Invoke();
		}
	}

	public void OnMove(InputAction.CallbackContext context)
	{
		MoveEvent.Invoke(context.ReadValue<Vector2>());
	}

	public void OnRun(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			StartedRunning.Invoke();
		}
		else if (context.canceled)
		{
			StoppedRunning.Invoke();
		}
	}

	public void OnPause(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			MenuPauseEvent.Invoke();
		}
	}

	public void OnRotateCamera(InputAction.CallbackContext context)
	{
		CameraMoveEvent.Invoke(context.ReadValue<Vector2>(), IsDeviceMouse(context));
	}

	public void OnMouseControlCamera(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			EnableMouseControlCameraEvent.Invoke();
		}
		if (context.canceled)
		{
			DisableMouseControlCameraEvent.Invoke();
		}
	}

	private bool IsDeviceMouse(InputAction.CallbackContext context)
	{
		return context.control.device.name == "Mouse";
	}

	public void OnMoveSelection(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			MoveSelectionEvent.Invoke();
		}
	}

	public void OnAdvanceDialogue(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			AdvanceDialogueEvent.Invoke();
		}
	}

	public void OnConfirm(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			MenuClickButtonEvent.Invoke();
		}
	}

	public void OnMouseMove(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			MenuMouseMoveEvent.Invoke();
		}
	}

	public void OnUnpause(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			MenuUnpauseEvent.Invoke();
		}
	}

	public void OnOpenCheatMenu(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			CheatMenuEvent.Invoke();
		}
	}

	public void EnableDialogueInput()
	{
		_gameInput.Menus.Enable();
		_gameInput.Gameplay.Disable();
		_gameInput.Dialogues.Enable();
	}

	public void EnableGameplayInput()
	{
		_gameInput.Menus.Disable();
		_gameInput.Dialogues.Disable();
		_gameInput.Gameplay.Enable();
	}

	public void EnableMenuInput()
	{
		_gameInput.Dialogues.Disable();
		_gameInput.Gameplay.Disable();
		_gameInput.Menus.Enable();
	}

	public void DisableAllInput()
	{
		_gameInput.Gameplay.Disable();
		_gameInput.Menus.Disable();
		_gameInput.Dialogues.Disable();
	}

	public void OnChangeTab(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			TabSwitched.Invoke(context.ReadValue<float>());
		}
	}

	public bool LeftMouseDown()
	{
		return Mouse.current.leftButton.isPressed;
	}

	public void OnClick(InputAction.CallbackContext context)
	{
	}

	public void OnSubmit(InputAction.CallbackContext context)
	{
	}

	public void OnPoint(InputAction.CallbackContext context)
	{
	}

	public void OnRightClick(InputAction.CallbackContext context)
	{
	}

	public void OnNavigate(InputAction.CallbackContext context)
	{
	}

	public void OnCloseInventory(InputAction.CallbackContext context)
	{
		CloseInventoryEvent.Invoke();
	}
}

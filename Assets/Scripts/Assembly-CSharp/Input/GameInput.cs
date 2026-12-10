using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

/// <summary>Generated Input System action collection exposing the Gameplay, Menus, Dialogues and Cheats action maps that InputReader binds its callbacks to.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class GameInput : IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
{
	public struct GameplayActions
	{
		private GameInput m_Wrapper;

		public GameplayActions(GameInput wrapper)
		{
			m_Wrapper = wrapper;
		}

		public InputAction Move => m_Wrapper.m_Gameplay_Move;

		public InputAction Jump => m_Wrapper.m_Gameplay_Jump;

		public InputAction Attack => m_Wrapper.m_Gameplay_Attack;

		public InputAction Interact => m_Wrapper.m_Gameplay_Interact;

		public InputAction Pause => m_Wrapper.m_Gameplay_Pause;

		public InputAction OpenInventory => m_Wrapper.m_Gameplay_OpenInventory;

		public InputAction RotateCamera => m_Wrapper.m_Gameplay_RotateCamera;

		public InputAction MouseControlCamera => m_Wrapper.m_Gameplay_MouseControlCamera;

		public InputAction Run => m_Wrapper.m_Gameplay_Run;

		public bool enabled => Get().enabled;

		public InputActionMap Get()
		{
			return m_Wrapper.m_Gameplay;
		}

		public void Enable()
		{
			Get().Enable();
		}

		public void Disable()
		{
			Get().Disable();
		}

		public static implicit operator InputActionMap(GameplayActions set)
		{
			return set.Get();
		}

		public void SetCallbacks(IGameplayActions instance)
		{
			if (m_Wrapper.m_GameplayActionsCallbackInterface != null)
			{
				Move.started -= m_Wrapper.m_GameplayActionsCallbackInterface.OnMove;
				Move.performed -= m_Wrapper.m_GameplayActionsCallbackInterface.OnMove;
				Move.canceled -= m_Wrapper.m_GameplayActionsCallbackInterface.OnMove;
				Jump.started -= m_Wrapper.m_GameplayActionsCallbackInterface.OnJump;
				Jump.performed -= m_Wrapper.m_GameplayActionsCallbackInterface.OnJump;
				Jump.canceled -= m_Wrapper.m_GameplayActionsCallbackInterface.OnJump;
				Attack.started -= m_Wrapper.m_GameplayActionsCallbackInterface.OnAttack;
				Attack.performed -= m_Wrapper.m_GameplayActionsCallbackInterface.OnAttack;
				Attack.canceled -= m_Wrapper.m_GameplayActionsCallbackInterface.OnAttack;
				Interact.started -= m_Wrapper.m_GameplayActionsCallbackInterface.OnInteract;
				Interact.performed -= m_Wrapper.m_GameplayActionsCallbackInterface.OnInteract;
				Interact.canceled -= m_Wrapper.m_GameplayActionsCallbackInterface.OnInteract;
				Pause.started -= m_Wrapper.m_GameplayActionsCallbackInterface.OnPause;
				Pause.performed -= m_Wrapper.m_GameplayActionsCallbackInterface.OnPause;
				Pause.canceled -= m_Wrapper.m_GameplayActionsCallbackInterface.OnPause;
				OpenInventory.started -= m_Wrapper.m_GameplayActionsCallbackInterface.OnOpenInventory;
				OpenInventory.performed -= m_Wrapper.m_GameplayActionsCallbackInterface.OnOpenInventory;
				OpenInventory.canceled -= m_Wrapper.m_GameplayActionsCallbackInterface.OnOpenInventory;
				RotateCamera.started -= m_Wrapper.m_GameplayActionsCallbackInterface.OnRotateCamera;
				RotateCamera.performed -= m_Wrapper.m_GameplayActionsCallbackInterface.OnRotateCamera;
				RotateCamera.canceled -= m_Wrapper.m_GameplayActionsCallbackInterface.OnRotateCamera;
				MouseControlCamera.started -= m_Wrapper.m_GameplayActionsCallbackInterface.OnMouseControlCamera;
				MouseControlCamera.performed -= m_Wrapper.m_GameplayActionsCallbackInterface.OnMouseControlCamera;
				MouseControlCamera.canceled -= m_Wrapper.m_GameplayActionsCallbackInterface.OnMouseControlCamera;
				Run.started -= m_Wrapper.m_GameplayActionsCallbackInterface.OnRun;
				Run.performed -= m_Wrapper.m_GameplayActionsCallbackInterface.OnRun;
				Run.canceled -= m_Wrapper.m_GameplayActionsCallbackInterface.OnRun;
			}
			m_Wrapper.m_GameplayActionsCallbackInterface = instance;
			if (instance != null)
			{
				Move.started += instance.OnMove;
				Move.performed += instance.OnMove;
				Move.canceled += instance.OnMove;
				Jump.started += instance.OnJump;
				Jump.performed += instance.OnJump;
				Jump.canceled += instance.OnJump;
				Attack.started += instance.OnAttack;
				Attack.performed += instance.OnAttack;
				Attack.canceled += instance.OnAttack;
				Interact.started += instance.OnInteract;
				Interact.performed += instance.OnInteract;
				Interact.canceled += instance.OnInteract;
				Pause.started += instance.OnPause;
				Pause.performed += instance.OnPause;
				Pause.canceled += instance.OnPause;
				OpenInventory.started += instance.OnOpenInventory;
				OpenInventory.performed += instance.OnOpenInventory;
				OpenInventory.canceled += instance.OnOpenInventory;
				RotateCamera.started += instance.OnRotateCamera;
				RotateCamera.performed += instance.OnRotateCamera;
				RotateCamera.canceled += instance.OnRotateCamera;
				MouseControlCamera.started += instance.OnMouseControlCamera;
				MouseControlCamera.performed += instance.OnMouseControlCamera;
				MouseControlCamera.canceled += instance.OnMouseControlCamera;
				Run.started += instance.OnRun;
				Run.performed += instance.OnRun;
				Run.canceled += instance.OnRun;
			}
		}
	}

	public struct MenusActions
	{
		private GameInput m_Wrapper;

		public MenusActions(GameInput wrapper)
		{
			m_Wrapper = wrapper;
		}

		public InputAction MoveSelection => m_Wrapper.m_Menus_MoveSelection;

		public InputAction Navigate => m_Wrapper.m_Menus_Navigate;

		public InputAction Submit => m_Wrapper.m_Menus_Submit;

		public InputAction Confirm => m_Wrapper.m_Menus_Confirm;

		public InputAction Cancel => m_Wrapper.m_Menus_Cancel;

		public InputAction MouseMove => m_Wrapper.m_Menus_MouseMove;

		public InputAction Unpause => m_Wrapper.m_Menus_Unpause;

		public InputAction ChangeTab => m_Wrapper.m_Menus_ChangeTab;

		public InputAction InventoryActionButton => m_Wrapper.m_Menus_InventoryActionButton;

		public InputAction SaveActionButton => m_Wrapper.m_Menus_SaveActionButton;

		public InputAction ResetActionButton => m_Wrapper.m_Menus_ResetActionButton;

		public InputAction Click => m_Wrapper.m_Menus_Click;

		public InputAction Point => m_Wrapper.m_Menus_Point;

		public InputAction RightClick => m_Wrapper.m_Menus_RightClick;

		public InputAction CloseInventory => m_Wrapper.m_Menus_CloseInventory;

		public bool enabled => Get().enabled;

		public InputActionMap Get()
		{
			return m_Wrapper.m_Menus;
		}

		public void Enable()
		{
			Get().Enable();
		}

		public void Disable()
		{
			Get().Disable();
		}

		public static implicit operator InputActionMap(MenusActions set)
		{
			return set.Get();
		}

		public void SetCallbacks(IMenusActions instance)
		{
			if (m_Wrapper.m_MenusActionsCallbackInterface != null)
			{
				MoveSelection.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnMoveSelection;
				MoveSelection.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnMoveSelection;
				MoveSelection.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnMoveSelection;
				Navigate.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnNavigate;
				Navigate.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnNavigate;
				Navigate.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnNavigate;
				Submit.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnSubmit;
				Submit.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnSubmit;
				Submit.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnSubmit;
				Confirm.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnConfirm;
				Confirm.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnConfirm;
				Confirm.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnConfirm;
				Cancel.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnCancel;
				Cancel.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnCancel;
				Cancel.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnCancel;
				MouseMove.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnMouseMove;
				MouseMove.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnMouseMove;
				MouseMove.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnMouseMove;
				Unpause.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnUnpause;
				Unpause.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnUnpause;
				Unpause.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnUnpause;
				ChangeTab.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnChangeTab;
				ChangeTab.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnChangeTab;
				ChangeTab.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnChangeTab;
				InventoryActionButton.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnInventoryActionButton;
				InventoryActionButton.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnInventoryActionButton;
				InventoryActionButton.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnInventoryActionButton;
				SaveActionButton.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnSaveActionButton;
				SaveActionButton.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnSaveActionButton;
				SaveActionButton.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnSaveActionButton;
				ResetActionButton.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnResetActionButton;
				ResetActionButton.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnResetActionButton;
				ResetActionButton.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnResetActionButton;
				Click.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnClick;
				Click.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnClick;
				Click.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnClick;
				Point.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnPoint;
				Point.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnPoint;
				Point.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnPoint;
				RightClick.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnRightClick;
				RightClick.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnRightClick;
				RightClick.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnRightClick;
				CloseInventory.started -= m_Wrapper.m_MenusActionsCallbackInterface.OnCloseInventory;
				CloseInventory.performed -= m_Wrapper.m_MenusActionsCallbackInterface.OnCloseInventory;
				CloseInventory.canceled -= m_Wrapper.m_MenusActionsCallbackInterface.OnCloseInventory;
			}
			m_Wrapper.m_MenusActionsCallbackInterface = instance;
			if (instance != null)
			{
				MoveSelection.started += instance.OnMoveSelection;
				MoveSelection.performed += instance.OnMoveSelection;
				MoveSelection.canceled += instance.OnMoveSelection;
				Navigate.started += instance.OnNavigate;
				Navigate.performed += instance.OnNavigate;
				Navigate.canceled += instance.OnNavigate;
				Submit.started += instance.OnSubmit;
				Submit.performed += instance.OnSubmit;
				Submit.canceled += instance.OnSubmit;
				Confirm.started += instance.OnConfirm;
				Confirm.performed += instance.OnConfirm;
				Confirm.canceled += instance.OnConfirm;
				Cancel.started += instance.OnCancel;
				Cancel.performed += instance.OnCancel;
				Cancel.canceled += instance.OnCancel;
				MouseMove.started += instance.OnMouseMove;
				MouseMove.performed += instance.OnMouseMove;
				MouseMove.canceled += instance.OnMouseMove;
				Unpause.started += instance.OnUnpause;
				Unpause.performed += instance.OnUnpause;
				Unpause.canceled += instance.OnUnpause;
				ChangeTab.started += instance.OnChangeTab;
				ChangeTab.performed += instance.OnChangeTab;
				ChangeTab.canceled += instance.OnChangeTab;
				InventoryActionButton.started += instance.OnInventoryActionButton;
				InventoryActionButton.performed += instance.OnInventoryActionButton;
				InventoryActionButton.canceled += instance.OnInventoryActionButton;
				SaveActionButton.started += instance.OnSaveActionButton;
				SaveActionButton.performed += instance.OnSaveActionButton;
				SaveActionButton.canceled += instance.OnSaveActionButton;
				ResetActionButton.started += instance.OnResetActionButton;
				ResetActionButton.performed += instance.OnResetActionButton;
				ResetActionButton.canceled += instance.OnResetActionButton;
				Click.started += instance.OnClick;
				Click.performed += instance.OnClick;
				Click.canceled += instance.OnClick;
				Point.started += instance.OnPoint;
				Point.performed += instance.OnPoint;
				Point.canceled += instance.OnPoint;
				RightClick.started += instance.OnRightClick;
				RightClick.performed += instance.OnRightClick;
				RightClick.canceled += instance.OnRightClick;
				CloseInventory.started += instance.OnCloseInventory;
				CloseInventory.performed += instance.OnCloseInventory;
				CloseInventory.canceled += instance.OnCloseInventory;
			}
		}
	}

	public struct DialoguesActions
	{
		private GameInput m_Wrapper;

		public DialoguesActions(GameInput wrapper)
		{
			m_Wrapper = wrapper;
		}

		public InputAction MoveSelection => m_Wrapper.m_Dialogues_MoveSelection;

		public InputAction AdvanceDialogue => m_Wrapper.m_Dialogues_AdvanceDialogue;

		public bool enabled => Get().enabled;

		public InputActionMap Get()
		{
			return m_Wrapper.m_Dialogues;
		}

		public void Enable()
		{
			Get().Enable();
		}

		public void Disable()
		{
			Get().Disable();
		}

		public static implicit operator InputActionMap(DialoguesActions set)
		{
			return set.Get();
		}

		public void SetCallbacks(IDialoguesActions instance)
		{
			if (m_Wrapper.m_DialoguesActionsCallbackInterface != null)
			{
				MoveSelection.started -= m_Wrapper.m_DialoguesActionsCallbackInterface.OnMoveSelection;
				MoveSelection.performed -= m_Wrapper.m_DialoguesActionsCallbackInterface.OnMoveSelection;
				MoveSelection.canceled -= m_Wrapper.m_DialoguesActionsCallbackInterface.OnMoveSelection;
				AdvanceDialogue.started -= m_Wrapper.m_DialoguesActionsCallbackInterface.OnAdvanceDialogue;
				AdvanceDialogue.performed -= m_Wrapper.m_DialoguesActionsCallbackInterface.OnAdvanceDialogue;
				AdvanceDialogue.canceled -= m_Wrapper.m_DialoguesActionsCallbackInterface.OnAdvanceDialogue;
			}
			m_Wrapper.m_DialoguesActionsCallbackInterface = instance;
			if (instance != null)
			{
				MoveSelection.started += instance.OnMoveSelection;
				MoveSelection.performed += instance.OnMoveSelection;
				MoveSelection.canceled += instance.OnMoveSelection;
				AdvanceDialogue.started += instance.OnAdvanceDialogue;
				AdvanceDialogue.performed += instance.OnAdvanceDialogue;
				AdvanceDialogue.canceled += instance.OnAdvanceDialogue;
			}
		}
	}

	public struct CheatsActions
	{
		private GameInput m_Wrapper;

		public CheatsActions(GameInput wrapper)
		{
			m_Wrapper = wrapper;
		}

		public InputAction OpenCheatMenu => m_Wrapper.m_Cheats_OpenCheatMenu;

		public bool enabled => Get().enabled;

		public InputActionMap Get()
		{
			return m_Wrapper.m_Cheats;
		}

		public void Enable()
		{
			Get().Enable();
		}

		public void Disable()
		{
			Get().Disable();
		}

		public static implicit operator InputActionMap(CheatsActions set)
		{
			return set.Get();
		}

		public void SetCallbacks(ICheatsActions instance)
		{
			if (m_Wrapper.m_CheatsActionsCallbackInterface != null)
			{
				OpenCheatMenu.started -= m_Wrapper.m_CheatsActionsCallbackInterface.OnOpenCheatMenu;
				OpenCheatMenu.performed -= m_Wrapper.m_CheatsActionsCallbackInterface.OnOpenCheatMenu;
				OpenCheatMenu.canceled -= m_Wrapper.m_CheatsActionsCallbackInterface.OnOpenCheatMenu;
			}
			m_Wrapper.m_CheatsActionsCallbackInterface = instance;
			if (instance != null)
			{
				OpenCheatMenu.started += instance.OnOpenCheatMenu;
				OpenCheatMenu.performed += instance.OnOpenCheatMenu;
				OpenCheatMenu.canceled += instance.OnOpenCheatMenu;
			}
		}
	}

	public interface IGameplayActions
	{
		void OnMove(InputAction.CallbackContext context);

		void OnJump(InputAction.CallbackContext context);

		void OnAttack(InputAction.CallbackContext context);

		void OnInteract(InputAction.CallbackContext context);

		void OnPause(InputAction.CallbackContext context);

		void OnOpenInventory(InputAction.CallbackContext context);

		void OnRotateCamera(InputAction.CallbackContext context);

		void OnMouseControlCamera(InputAction.CallbackContext context);

		void OnRun(InputAction.CallbackContext context);
	}

	public interface IMenusActions
	{
		void OnMoveSelection(InputAction.CallbackContext context);

		void OnNavigate(InputAction.CallbackContext context);

		void OnSubmit(InputAction.CallbackContext context);

		void OnConfirm(InputAction.CallbackContext context);

		void OnCancel(InputAction.CallbackContext context);

		void OnMouseMove(InputAction.CallbackContext context);

		void OnUnpause(InputAction.CallbackContext context);

		void OnChangeTab(InputAction.CallbackContext context);

		void OnInventoryActionButton(InputAction.CallbackContext context);

		void OnSaveActionButton(InputAction.CallbackContext context);

		void OnResetActionButton(InputAction.CallbackContext context);

		void OnClick(InputAction.CallbackContext context);

		void OnPoint(InputAction.CallbackContext context);

		void OnRightClick(InputAction.CallbackContext context);

		void OnCloseInventory(InputAction.CallbackContext context);
	}

	public interface IDialoguesActions
	{
		void OnMoveSelection(InputAction.CallbackContext context);

		void OnAdvanceDialogue(InputAction.CallbackContext context);
	}

	public interface ICheatsActions
	{
		void OnOpenCheatMenu(InputAction.CallbackContext context);
	}

	public InputActionAsset asset { get; }

	private readonly InputActionMap m_Gameplay;

	private IGameplayActions m_GameplayActionsCallbackInterface;

	private readonly InputAction m_Gameplay_Move;

	private readonly InputAction m_Gameplay_Jump;

	private readonly InputAction m_Gameplay_Attack;

	private readonly InputAction m_Gameplay_Interact;

	private readonly InputAction m_Gameplay_Pause;

	private readonly InputAction m_Gameplay_OpenInventory;

	private readonly InputAction m_Gameplay_RotateCamera;

	private readonly InputAction m_Gameplay_MouseControlCamera;

	private readonly InputAction m_Gameplay_Run;

	private readonly InputActionMap m_Menus;

	private IMenusActions m_MenusActionsCallbackInterface;

	private readonly InputAction m_Menus_MoveSelection;

	private readonly InputAction m_Menus_Navigate;

	private readonly InputAction m_Menus_Submit;

	private readonly InputAction m_Menus_Confirm;

	private readonly InputAction m_Menus_Cancel;

	private readonly InputAction m_Menus_MouseMove;

	private readonly InputAction m_Menus_Unpause;

	private readonly InputAction m_Menus_ChangeTab;

	private readonly InputAction m_Menus_InventoryActionButton;

	private readonly InputAction m_Menus_SaveActionButton;

	private readonly InputAction m_Menus_ResetActionButton;

	private readonly InputAction m_Menus_Click;

	private readonly InputAction m_Menus_Point;

	private readonly InputAction m_Menus_RightClick;

	private readonly InputAction m_Menus_CloseInventory;

	private readonly InputActionMap m_Dialogues;

	private IDialoguesActions m_DialoguesActionsCallbackInterface;

	private readonly InputAction m_Dialogues_MoveSelection;

	private readonly InputAction m_Dialogues_AdvanceDialogue;

	private readonly InputActionMap m_Cheats;

	private ICheatsActions m_CheatsActionsCallbackInterface;

	private readonly InputAction m_Cheats_OpenCheatMenu;

	/// <summary>Cached control-scheme index for "KeyboardOrGamepad"; -1 means the index has not yet been looked up in the asset.</summary>
	private int m_KeyboardOrGamepadSchemeIndex = -1;

	public InputBinding? bindingMask
	{
		get
		{
			return asset.bindingMask;
		}
		set
		{
			asset.bindingMask = value;
		}
	}

	public ReadOnlyArray<InputDevice>? devices
	{
		get
		{
			return asset.devices;
		}
		set
		{
			asset.devices = value;
		}
	}

	public ReadOnlyArray<InputControlScheme> controlSchemes => asset.controlSchemes;

	public GameplayActions Gameplay => new GameplayActions(this);

	public MenusActions Menus => new MenusActions(this);

	public DialoguesActions Dialogues => new DialoguesActions(this);

	public CheatsActions Cheats => new CheatsActions(this);

	/// <summary>Resolves the KeyboardOrGamepad control scheme on first access and caches its index for subsequent calls.</summary>
	public InputControlScheme KeyboardOrGamepadScheme
	{
		get
		{
			if (m_KeyboardOrGamepadSchemeIndex == -1)
			{
				m_KeyboardOrGamepadSchemeIndex = asset.FindControlSchemeIndex("KeyboardOrGamepad");
			}
			return asset.controlSchemes[m_KeyboardOrGamepadSchemeIndex];
		}
	}

	public void Dispose()
	{
		UnityEngine.Object.Destroy(asset);
	}

	public bool Contains(InputAction action)
	{
		return asset.Contains(action);
	}

	public IEnumerator<InputAction> GetEnumerator()
	{
		return asset.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return asset.GetEnumerator();
	}

	public void Enable()
	{
		asset.Enable();
	}

	public void Disable()
	{
		asset.Disable();
	}

#if false
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected_Disabled;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class GameInput : IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
{
	public struct GameplayActions
	{
		private GameInput m_Wrapper;

		public unsafe_Disabled InputAction Move
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Gameplay_Move;
			}
		}

		public unsafe_Disabled InputAction Jump
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Gameplay_Jump;
			}
		}

		public unsafe_Disabled InputAction Attack
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Gameplay_Attack;
			}
		}

		public unsafe_Disabled InputAction Interact
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Gameplay_Interact;
			}
		}

		public unsafe_Disabled InputAction Pause
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Gameplay_Pause;
			}
		}

		public unsafe_Disabled InputAction OpenInventory
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Gameplay_OpenInventory;
			}
		}

		public unsafe_Disabled InputAction RotateCamera
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Gameplay_RotateCamera;
			}
		}

		public unsafe_Disabled InputAction MouseControlCamera
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Gameplay_MouseControlCamera;
			}
		}

		public unsafe_Disabled InputAction Run
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Gameplay_Run;
			}
		}

		public unsafe_Disabled bool enabled
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				InputActionMap gameplay = wrapper.m_Gameplay;
				return gameplay.m_EnabledActionsCount > 0;
			}
		}

		public GameplayActions(GameInput wrapper)
		{
		}

		public unsafe_Disabled InputActionMap Get()
		{
			// IL-0005: Expected VT, but got Ref
			GameInput wrapper = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			return wrapper.m_Gameplay;
		}

		public unsafe_Disabled void Enable()
		{
			// IL-0006: Expected VT, but got Ref
			GameInput wrapper = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			InputActionMap gameplay = wrapper.m_Gameplay;
			InputAction[] actions = gameplay.m_Actions;
			if (gameplay.m_Actions != null && gameplay.m_EnabledActionsCount != actions.Length)
			{
				if (gameplay.m_State == null || gameplay.m_NeedToResolveBindings)
				{
					gameplay.ResolveBindings();
				}
				gameplay.m_State.EnableAllActions(gameplay);
			}
		}

		public unsafe_Disabled void Disable()
		{
			// IL-0005: Expected VT, but got Ref
			GameInput wrapper = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			InputActionMap gameplay = wrapper.m_Gameplay;
			if (gameplay.m_EnabledActionsCount > 0)
			{
				gameplay.m_State.DisableAllActions(gameplay);
			}
		}

		public static implicit operator InputActionMap(GameplayActions set)
		{
			GameInput wrapper = set.m_Wrapper;
			return wrapper.m_Gameplay;
		}

		public unsafe_Disabled void SetCallbacks(IGameplayActions instance)
		{
			// IL-26f0: Expected VT, but got Ref
			// IL-1a20: Expected VT, but got Ref
			// IL-0079: Expected I, but got Obj
			// IL-00c1: Expected Obj, but got I
			// IL-1a62: Expected VT, but got Ref
			// IL-21f6: Expected Obj, but got I
			// IL-2742: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2747: Expected VT, but got Unknown
			// IL-2754: Expected Ref, but got VT
			// IL-2759: Expected VT, but got Ref
			// IL-1aa8: Expected VT, but got Ref
			// IL-01a7: Expected I, but got Obj
			// IL-1aee: Expected VT, but got Ref
			// IL-01ef: Expected Obj, but got I
			// IL-222c: Expected Obj, but got I
			// IL-1b34: Expected VT, but got Ref
			// IL-27a7: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-27ac: Expected VT, but got Unknown
			// IL-27b9: Expected Ref, but got VT
			// IL-27be: Expected VT, but got Ref
			// IL-02d5: Expected I, but got Obj
			// IL-1b7a: Expected VT, but got Ref
			// IL-031d: Expected Obj, but got I
			// IL-1bc0: Expected VT, but got Ref
			// IL-2262: Expected Obj, but got I
			// IL-280c: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2811: Expected VT, but got Unknown
			// IL-281e: Expected Ref, but got VT
			// IL-2823: Expected VT, but got Ref
			// IL-1c06: Expected VT, but got Ref
			// IL-0403: Expected I, but got Obj
			// IL-044b: Expected Obj, but got I
			// IL-1c4c: Expected VT, but got Ref
			// IL-227d: Expected Obj, but got I
			// IL-228b: Expected I4, but got Obj
			// IL-22a6: Expected Obj, but got I
			// IL-2871: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2876: Expected VT, but got Unknown
			// IL-2883: Expected Ref, but got VT
			// IL-2888: Expected VT, but got Ref
			// IL-1c92: Expected VT, but got Ref
			// IL-0531: Expected I, but got Obj
			// IL-1cd8: Expected VT, but got Ref
			// IL-0579: Expected Obj, but got I
			// IL-22c1: Expected Obj, but got I
			// IL-22cf: Expected I4, but got Obj
			// IL-22ea: Expected Obj, but got I
			// IL-1d1e: Expected VT, but got Ref
			// IL-28d6: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-28db: Expected VT, but got Unknown
			// IL-28e8: Expected Ref, but got VT
			// IL-28ed: Expected VT, but got Ref
			// IL-065f: Expected I, but got Obj
			// IL-1d64: Expected VT, but got Ref
			// IL-06a7: Expected Obj, but got I
			// IL-1daa: Expected VT, but got Ref
			// IL-2305: Expected Obj, but got I
			// IL-2313: Expected I4, but got Obj
			// IL-232e: Expected Obj, but got I
			// IL-293b: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2940: Expected VT, but got Unknown
			// IL-294d: Expected Ref, but got VT
			// IL-2952: Expected VT, but got Ref
			// IL-1df0: Expected VT, but got Ref
			// IL-078d: Expected I, but got Obj
			// IL-07d5: Expected Obj, but got I
			// IL-1e36: Expected VT, but got Ref
			// IL-2349: Expected Obj, but got I
			// IL-2357: Expected I4, but got Obj
			// IL-2372: Expected Obj, but got I
			// IL-29a0: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-29a5: Expected VT, but got Unknown
			// IL-29b2: Expected Ref, but got VT
			// IL-29b7: Expected VT, but got Ref
			// IL-1e7c: Expected VT, but got Ref
			// IL-08bb: Expected I, but got Obj
			// IL-1ec2: Expected VT, but got Ref
			// IL-0903: Expected Obj, but got I
			// IL-238d: Expected Obj, but got I
			// IL-239b: Expected I4, but got Obj
			// IL-23b6: Expected Obj, but got I
			// IL-1f08: Expected VT, but got Ref
			// IL-2a05: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2a0a: Expected VT, but got Unknown
			// IL-2a17: Expected Ref, but got VT
			// IL-2a1c: Expected VT, but got Ref
			// IL-09e9: Expected I, but got Obj
			// IL-1f4e: Expected VT, but got Ref
			// IL-0a31: Expected Obj, but got I
			// IL-1f94: Expected VT, but got Ref
			// IL-23d1: Expected Obj, but got I
			// IL-23df: Expected I4, but got Obj
			// IL-23fa: Expected Obj, but got I
			// IL-2a6a: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2a6f: Expected VT, but got Unknown
			// IL-2a7c: Expected Ref, but got VT
			// IL-2a81: Expected VT, but got Ref
			// IL-1fda: Expected VT, but got Ref
			// IL-0b17: Expected I, but got Obj
			// IL-0b5f: Expected Obj, but got I
			// IL-2020: Expected VT, but got Ref
			// IL-2415: Expected Obj, but got I
			// IL-2423: Expected I4, but got Obj
			// IL-243e: Expected Obj, but got I
			// IL-2acf: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2ad4: Expected VT, but got Unknown
			// IL-2ae1: Expected Ref, but got VT
			// IL-2ae6: Expected VT, but got Ref
			// IL-2066: Expected VT, but got Ref
			// IL-0c45: Expected I, but got Obj
			// IL-20ac: Expected VT, but got Ref
			// IL-0c8d: Expected Obj, but got I
			// IL-2459: Expected Obj, but got I
			// IL-2467: Expected I4, but got Obj
			// IL-2482: Expected Obj, but got I
			// IL-20f2: Expected VT, but got Ref
			// IL-2b34: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2b39: Expected VT, but got Unknown
			// IL-2b46: Expected Ref, but got VT
			// IL-2b4b: Expected VT, but got Ref
			// IL-0d73: Expected I, but got Obj
			// IL-2138: Expected VT, but got Ref
			// IL-0dbb: Expected Obj, but got I
			// IL-217e: Expected VT, but got Ref
			// IL-249d: Expected Obj, but got I
			// IL-24ab: Expected I4, but got Obj
			// IL-24c6: Expected Obj, but got I
			// IL-2b99: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2b9e: Expected VT, but got Unknown
			// IL-2bab: Expected Ref, but got VT
			// IL-2bb0: Expected VT, but got Ref
			// IL-0ea1: Expected I, but got Obj
			// IL-0ee9: Expected Obj, but got I
			// IL-24e1: Expected Obj, but got I
			// IL-24ef: Expected I4, but got Obj
			// IL-250a: Expected Obj, but got I
			// IL-2bfe: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2c03: Expected VT, but got Unknown
			// IL-2c10: Expected Ref, but got VT
			// IL-2c15: Expected VT, but got Ref
			// IL-0fcf: Expected I, but got Obj
			// IL-1017: Expected Obj, but got I
			// IL-2525: Expected Obj, but got I
			// IL-2533: Expected I4, but got Obj
			// IL-254e: Expected Obj, but got I
			// IL-2c63: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2c68: Expected VT, but got Unknown
			// IL-2c75: Expected Ref, but got VT
			// IL-2c7a: Expected VT, but got Ref
			// IL-10fd: Expected I, but got Obj
			// IL-1145: Expected Obj, but got I
			// IL-2569: Expected Obj, but got I
			// IL-2577: Expected I4, but got Obj
			// IL-2592: Expected Obj, but got I
			// IL-2cc8: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2ccd: Expected VT, but got Unknown
			// IL-2cda: Expected Ref, but got VT
			// IL-2cdf: Expected VT, but got Ref
			// IL-122b: Expected I, but got Obj
			// IL-1273: Expected Obj, but got I
			// IL-25ad: Expected Obj, but got I
			// IL-25bb: Expected I4, but got Obj
			// IL-25d6: Expected Obj, but got I
			// IL-2d2d: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2d32: Expected VT, but got Unknown
			// IL-2d3f: Expected Ref, but got VT
			// IL-2d44: Expected VT, but got Ref
			// IL-1359: Expected I, but got Obj
			// IL-13a1: Expected Obj, but got I
			// IL-25f1: Expected Obj, but got I
			// IL-25ff: Expected I4, but got Obj
			// IL-261a: Expected Obj, but got I
			// IL-2d92: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2d97: Expected VT, but got Unknown
			// IL-2da4: Expected Ref, but got VT
			// IL-2da9: Expected VT, but got Ref
			// IL-1487: Expected I, but got Obj
			// IL-14cf: Expected Obj, but got I
			// IL-2635: Expected Obj, but got I
			// IL-2643: Expected I4, but got Obj
			// IL-265e: Expected Obj, but got I
			// IL-2df7: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2dfc: Expected VT, but got Unknown
			// IL-2e09: Expected Ref, but got VT
			// IL-2e0e: Expected VT, but got Ref
			// IL-15b5: Expected I, but got Obj
			// IL-15fd: Expected Obj, but got I
			// IL-2679: Expected Obj, but got I
			// IL-2687: Expected I4, but got Obj
			// IL-26a2: Expected Obj, but got I
			// IL-2e5c: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2e61: Expected VT, but got Unknown
			// IL-2e6e: Expected Ref, but got VT
			// IL-2e73: Expected VT, but got Ref
			// IL-16e3: Expected I, but got Obj
			// IL-172b: Expected Obj, but got I
			// IL-26bd: Expected Obj, but got I
			// IL-26cb: Expected I4, but got Obj
			// IL-26e6: Expected Obj, but got I
			// IL-2ec1: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-2ec6: Expected VT, but got Unknown
			// IL-2ed3: Expected Ref, but got VT
			// IL-2ed8: Expected VT, but got Ref
			// IL-180b: Expected VT, but got Ref
			// IL-1863: Expected VT, but got Ref
			// IL-18bb: Expected VT, but got Ref
			// IL-1913: Expected VT, but got Ref
			// IL-196b: Expected VT, but got Ref
			// IL-19c3: Expected VT, but got Ref
			GameplayActions gameplayActions = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper = gameplayActions.m_Wrapper;
			IGameplayActions gameplayActionsCallbackInterface = wrapper.m_GameplayActionsCallbackInterface;
			InputAction gameplay_Move;
			Action<InputAction.CallbackContext> action;
			if (wrapper.m_GameplayActionsCallbackInterface != null)
			{
				GameInput wrapper2 = gameplayActions.m_Wrapper;
				gameplay_Move = wrapper2.m_Gameplay_Move;
				action = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
				nint num = (nint)gameplayActionsCallbackInterface;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v643 @ r11_v1 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
				int num2 = 0;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v643 @ r11_v1 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
				if ((nuint)0u >= (nuint)0u)
				{
					goto IL-00f9;
				}
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v643 @ r11_v1 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
				object obj = 0;
				int num3 = 0;
				while (true)
				{
					ushort num4 = (ushort)num3;
					int num5 = num4 + num4;
					Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v682 @ r8_v248+v726 @ rdx_v229 (System.Int32)*8]");
					if (0 == (nint)typeof(IGameplayActions))
					{
						break;
					}
					num3++;
					if ((uint)num3 >= (uint)num2)
					{
						goto IL-00f9;
					}
				}
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v682 @ r8_v248+8+v726 @ rdx_v229 (System.Int32)*8]");
				int num6 = (int)((nint)0 << 4);
				int num7 = num6 + 312;
				object obj2 = num7 + num;
				goto IL-0108;
			}
			goto IL-1a1b;
			IL-080d:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-081c;
			IL-081c:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2266 @ rax_v190+8]");
			Action<InputAction.CallbackContext> action2;
			((Delegate)action2).method = (((Delegate)action2).method_ptr = (IntPtr)0);
			IGameplayActions gameplayActionsCallbackInterface2;
			((Delegate)action2).m_target = gameplayActionsCallbackInterface2;
			InputAction gameplay_Attack;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Attack + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray)->Remove(action2);
			GameplayActions gameplayActions2 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper3 = gameplayActions2.m_Wrapper;
			InputAction gameplay_Attack2 = wrapper3.m_Gameplay_Attack;
			GameInput wrapper4 = gameplayActions2.m_Wrapper;
			IGameplayActions gameplayActionsCallbackInterface3 = wrapper4.m_GameplayActionsCallbackInterface;
			Action<InputAction.CallbackContext> action3 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num8 = (nint)gameplayActionsCallbackInterface3;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2462 @ r10_v8 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num9 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2462 @ r10_v8 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-093b;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2462 @ r10_v8 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj3 = 0;
			int num10 = 0;
			while (true)
			{
				ushort num11 = (ushort)num10;
				int num12 = num11 + num11;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2483 @ rdx_v207+v2500 @ rcx_v299 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num10++;
				if ((uint)num10 >= (uint)num9)
				{
					goto IL-093b;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2483 @ rdx_v207+8+v2500 @ rcx_v299 (System.Int32)*8]");
			object obj4 = (nint)0 + (nint)2;
			int num13 = obj4 << 4;
			int num14 = num13 + 312;
			object obj5 = num14 + num8;
			goto IL-094a;
			IL-104f:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-105e;
			IL-1635:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-1644;
			IL-117d:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-118c;
			IL-00f9:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0108;
			IL-0108:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v746 @ rax_v148+8]");
			((Delegate)action).method = (((Delegate)action).method_ptr = (IntPtr)0);
			((Delegate)action).m_target = gameplayActionsCallbackInterface;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray2 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Move + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray2)->Remove(action);
			GameplayActions gameplayActions3 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper5 = gameplayActions3.m_Wrapper;
			InputAction gameplay_Move2 = wrapper5.m_Gameplay_Move;
			GameInput wrapper6 = gameplayActions3.m_Wrapper;
			IGameplayActions gameplayActionsCallbackInterface4 = wrapper6.m_GameplayActionsCallbackInterface;
			Action<InputAction.CallbackContext> action4 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num15 = (nint)gameplayActionsCallbackInterface4;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v959 @ r10_v2 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num16 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v959 @ r10_v2 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0227;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v959 @ r10_v2 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj6 = 0;
			int num17 = 0;
			while (true)
			{
				ushort num18 = (ushort)num17;
				int num19 = num18 + num18;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v980 @ rdx_v225+v1005 @ rcx_v335 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num17++;
				if ((uint)num17 >= (uint)num16)
				{
					goto IL-0227;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v980 @ rdx_v225+8+v1005 @ rcx_v335 (System.Int32)*8]");
			int num20 = (int)((nint)0 << 4);
			int num21 = num20 + 312;
			object obj7 = num21 + num15;
			goto IL-0236;
			IL-0cc5:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0cd4;
			IL-118c:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4282 @ rax_v246+8]");
			Action<InputAction.CallbackContext> action5;
			((Delegate)action5).method = (((Delegate)action5).method_ptr = (IntPtr)0);
			IGameplayActions gameplayActionsCallbackInterface5;
			((Delegate)action5).m_target = gameplayActionsCallbackInterface5;
			InputAction gameplay_Pause;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray3 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Pause + 224);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray3)->Remove(action5);
			GameplayActions gameplayActions4 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper7 = gameplayActions4.m_Wrapper;
			InputAction gameplay_OpenInventory = wrapper7.m_Gameplay_OpenInventory;
			GameInput wrapper8 = gameplayActions4.m_Wrapper;
			IGameplayActions gameplayActionsCallbackInterface6 = wrapper8.m_GameplayActionsCallbackInterface;
			Action<InputAction.CallbackContext> action6 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num22 = (nint)gameplayActionsCallbackInterface6;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4478 @ r10_v16 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num23 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4478 @ r10_v16 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-12ab;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4478 @ r10_v16 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj8 = 0;
			int num24 = 0;
			while (true)
			{
				ushort num25 = (ushort)num24;
				int num26 = num25 + num25;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4499 @ rdx_v183+v4516 @ rcx_v251 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num24++;
				if ((uint)num24 >= (uint)num23)
				{
					goto IL-12ab;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4499 @ rdx_v183+8+v4516 @ rcx_v251 (System.Int32)*8]");
			object obj9 = (nint)0 + (nint)5;
			int num27 = obj9 << 4;
			int num28 = num27 + 312;
			object obj10 = num28 + num22;
			goto IL-12ba;
			IL-093b:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-094a;
			IL-13e8:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4786 @ rax_v260+8]");
			Action<InputAction.CallbackContext> action7;
			((Delegate)action7).method = (((Delegate)action7).method_ptr = (IntPtr)0);
			IGameplayActions gameplayActionsCallbackInterface7;
			((Delegate)action7).m_target = gameplayActionsCallbackInterface7;
			InputAction gameplay_OpenInventory2;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray4 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_OpenInventory2 + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray4)->Remove(action7);
			GameplayActions gameplayActions5 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper9 = gameplayActions5.m_Wrapper;
			InputAction gameplay_OpenInventory3 = wrapper9.m_Gameplay_OpenInventory;
			GameInput wrapper10 = gameplayActions5.m_Wrapper;
			IGameplayActions gameplayActionsCallbackInterface8 = wrapper10.m_GameplayActionsCallbackInterface;
			Action<InputAction.CallbackContext> action8 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num29 = (nint)gameplayActionsCallbackInterface8;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4982 @ r10_v18 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num30 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4982 @ r10_v18 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-1507;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4982 @ r10_v18 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj11 = 0;
			int num31 = 0;
			while (true)
			{
				ushort num32 = (ushort)num31;
				int num33 = num32 + num32;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5003 @ rdx_v177+v5020 @ rcx_v239 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num31++;
				if ((uint)num31 >= (uint)num30)
				{
					goto IL-1507;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5003 @ rdx_v177+8+v5020 @ rcx_v239 (System.Int32)*8]");
			object obj12 = (nint)0 + (nint)5;
			int num34 = obj12 << 4;
			int num35 = num34 + 312;
			object obj13 = num35 + num29;
			goto IL-1516;
			IL-0227:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0236;
			IL-0236:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1025 @ rax_v155+8]");
			((Delegate)action4).method = (((Delegate)action4).method_ptr = (IntPtr)0);
			((Delegate)action4).m_target = gameplayActionsCallbackInterface4;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray5 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Move2 + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray5)->Remove(action4);
			GameplayActions gameplayActions6 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper11 = gameplayActions6.m_Wrapper;
			InputAction gameplay_Move3 = wrapper11.m_Gameplay_Move;
			GameInput wrapper12 = gameplayActions6.m_Wrapper;
			IGameplayActions gameplayActionsCallbackInterface9 = wrapper12.m_GameplayActionsCallbackInterface;
			Action<InputAction.CallbackContext> action9 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num36 = (nint)gameplayActionsCallbackInterface9;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1204 @ r10_v3 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num37 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1204 @ r10_v3 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0355;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1204 @ r10_v3 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj14 = 0;
			int num38 = 0;
			while (true)
			{
				ushort num39 = (ushort)num38;
				int num40 = num39 + num39;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1232 @ rdx_v222+v1252 @ rcx_v329 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num38++;
				if ((uint)num38 >= (uint)num37)
				{
					goto IL-0355;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1232 @ rdx_v222+8+v1252 @ rcx_v329 (System.Int32)*8]");
			int num41 = (int)((nint)0 << 4);
			int num42 = num41 + 312;
			object obj15 = num42 + num36;
			goto IL-0364;
			IL-094a:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2520 @ rax_v197+8]");
			((Delegate)action3).method = (((Delegate)action3).method_ptr = (IntPtr)0);
			((Delegate)action3).m_target = gameplayActionsCallbackInterface3;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray6 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Attack2 + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray6)->Remove(action3);
			GameplayActions gameplayActions7 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper13 = gameplayActions7.m_Wrapper;
			InputAction gameplay_Attack3 = wrapper13.m_Gameplay_Attack;
			GameInput wrapper14 = gameplayActions7.m_Wrapper;
			IGameplayActions gameplayActionsCallbackInterface10 = wrapper14.m_GameplayActionsCallbackInterface;
			Action<InputAction.CallbackContext> action10 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num43 = (nint)gameplayActionsCallbackInterface10;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2706 @ r10_v9 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num44 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2706 @ r10_v9 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0a69;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2706 @ r10_v9 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj16 = 0;
			int num45 = 0;
			while (true)
			{
				ushort num46 = (ushort)num45;
				int num47 = num46 + num46;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2734 @ rdx_v204+v2750 @ rcx_v293 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num45++;
				if ((uint)num45 >= (uint)num44)
				{
					goto IL-0a69;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2734 @ rdx_v204+8+v2750 @ rcx_v293 (System.Int32)*8]");
			object obj17 = (nint)0 + (nint)2;
			int num48 = obj17 << 4;
			int num49 = num48 + 312;
			object obj18 = num49 + num43;
			goto IL-0a78;
			IL-0cd4:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3274 @ rax_v218+8]");
			Action<InputAction.CallbackContext> action11;
			((Delegate)action11).method = (((Delegate)action11).method_ptr = (IntPtr)0);
			IGameplayActions gameplayActionsCallbackInterface11;
			((Delegate)action11).m_target = gameplayActionsCallbackInterface11;
			InputAction gameplay_Interact;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray7 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Interact + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray7)->Remove(action11);
			GameplayActions gameplayActions8 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper15 = gameplayActions8.m_Wrapper;
			InputAction gameplay_Interact2 = wrapper15.m_Gameplay_Interact;
			GameInput wrapper16 = gameplayActions8.m_Wrapper;
			IGameplayActions gameplayActionsCallbackInterface12 = wrapper16.m_GameplayActionsCallbackInterface;
			Action<InputAction.CallbackContext> action12 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num50 = (nint)gameplayActionsCallbackInterface12;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3470 @ r10_v12 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num51 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3470 @ r10_v12 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0df3;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3470 @ r10_v12 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj19 = 0;
			int num52 = 0;
			while (true)
			{
				ushort num53 = (ushort)num52;
				int num54 = num53 + num53;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3491 @ rdx_v195+v3508 @ rcx_v275 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num52++;
				if ((uint)num52 >= (uint)num51)
				{
					goto IL-0df3;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3491 @ rdx_v195+8+v3508 @ rcx_v275 (System.Int32)*8]");
			object obj20 = (nint)0 + (nint)3;
			int num55 = obj20 << 4;
			int num56 = num55 + 312;
			object obj21 = num56 + num50;
			goto IL-0e02;
			IL-1763:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-1772;
			IL-12ab:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-12ba;
			IL-0355:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0364;
			IL-0364:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1272 @ rax_v162+8]");
			((Delegate)action9).method = (((Delegate)action9).method_ptr = (IntPtr)0);
			((Delegate)action9).m_target = gameplayActionsCallbackInterface9;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray8 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Move3 + 224);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray8)->Remove(action9);
			GameplayActions gameplayActions9 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper17 = gameplayActions9.m_Wrapper;
			InputAction gameplay_Jump = wrapper17.m_Gameplay_Jump;
			GameInput wrapper18 = gameplayActions9.m_Wrapper;
			IGameplayActions gameplayActionsCallbackInterface13 = wrapper18.m_GameplayActionsCallbackInterface;
			Action<InputAction.CallbackContext> action13 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num57 = (nint)gameplayActionsCallbackInterface13;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1457 @ r10_v4 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num58 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1457 @ r10_v4 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0483;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1457 @ r10_v4 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj22 = 0;
			int num59 = 0;
			while (true)
			{
				ushort num60 = (ushort)num59;
				int num61 = num60 + num60;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1478 @ rdx_v219+v1495 @ rcx_v323 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num59++;
				if ((uint)num59 >= (uint)num58)
				{
					goto IL-0483;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1478 @ rdx_v219+8+v1495 @ rcx_v323 (System.Int32)*8]");
			object obj23 = (nint)0 + (nint)1;
			int num62 = obj23 << 4;
			int num63 = num62 + 312;
			object obj24 = num63 + num57;
			goto IL-0492;
			IL-13d9:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-13e8;
			IL-105e:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4032 @ rax_v239+8]");
			Action<InputAction.CallbackContext> action14;
			((Delegate)action14).method = (((Delegate)action14).method_ptr = (IntPtr)0);
			IGameplayActions gameplayActionsCallbackInterface14;
			((Delegate)action14).m_target = gameplayActionsCallbackInterface14;
			InputAction gameplay_Pause2;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray9 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Pause2 + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray9)->Remove(action14);
			GameplayActions gameplayActions10 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper19 = gameplayActions10.m_Wrapper;
			gameplay_Pause = wrapper19.m_Gameplay_Pause;
			GameInput wrapper20 = gameplayActions10.m_Wrapper;
			gameplayActionsCallbackInterface5 = wrapper20.m_GameplayActionsCallbackInterface;
			action5 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num64 = (nint)gameplayActionsCallbackInterface5;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4218 @ r10_v15 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num65 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4218 @ r10_v15 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-117d;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4218 @ r10_v15 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj25 = 0;
			int num66 = 0;
			while (true)
			{
				ushort num67 = (ushort)num66;
				int num68 = num67 + num67;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4246 @ rdx_v186+v4262 @ rcx_v257 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num66++;
				if ((uint)num66 >= (uint)num65)
				{
					goto IL-117d;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4246 @ rdx_v186+8+v4262 @ rcx_v257 (System.Int32)*8]");
			object obj26 = (nint)0 + (nint)4;
			int num69 = obj26 << 4;
			int num70 = num69 + 312;
			object obj27 = num70 + num64;
			goto IL-118c;
			IL-0a69:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0a78;
			IL-1772:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5517 @ rax_v281+8]");
			Action<InputAction.CallbackContext> action15;
			((Delegate)action15).method = (((Delegate)action15).method_ptr = (IntPtr)0);
			IGameplayActions gameplayActionsCallbackInterface15;
			((Delegate)action15).m_target = gameplayActionsCallbackInterface15;
			InputAction gameplay_RotateCamera;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray10 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_RotateCamera + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray10)->Remove(action15);
			GameplayActions gameplayActions11 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper21 = gameplayActions11.m_Wrapper;
			GameInput wrapper22 = gameplayActions11.m_Wrapper;
			Action<InputAction.CallbackContext> value = wrapper22.m_GameplayActionsCallbackInterface.OnRotateCamera;
			wrapper21.m_Gameplay_RotateCamera.canceled -= value;
			GameplayActions gameplayActions12 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper23 = gameplayActions12.m_Wrapper;
			GameInput wrapper24 = gameplayActions12.m_Wrapper;
			Action<InputAction.CallbackContext> value2 = wrapper24.m_GameplayActionsCallbackInterface.OnMouseControlCamera;
			wrapper23.m_Gameplay_MouseControlCamera.started -= value2;
			GameplayActions gameplayActions13 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper25 = gameplayActions13.m_Wrapper;
			GameInput wrapper26 = gameplayActions13.m_Wrapper;
			Action<InputAction.CallbackContext> value3 = wrapper26.m_GameplayActionsCallbackInterface.OnMouseControlCamera;
			wrapper25.m_Gameplay_MouseControlCamera.performed -= value3;
			GameplayActions gameplayActions14 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper27 = gameplayActions14.m_Wrapper;
			GameInput wrapper28 = gameplayActions14.m_Wrapper;
			Action<InputAction.CallbackContext> value4 = wrapper28.m_GameplayActionsCallbackInterface.OnMouseControlCamera;
			wrapper27.m_Gameplay_MouseControlCamera.canceled -= value4;
			GameplayActions gameplayActions15 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper29 = gameplayActions15.m_Wrapper;
			GameInput wrapper30 = gameplayActions15.m_Wrapper;
			Action<InputAction.CallbackContext> value5 = wrapper30.m_GameplayActionsCallbackInterface.OnRun;
			wrapper29.m_Gameplay_Run.started -= value5;
			GameplayActions gameplayActions16 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper31 = gameplayActions16.m_Wrapper;
			GameInput wrapper32 = gameplayActions16.m_Wrapper;
			Action<InputAction.CallbackContext> value6 = wrapper32.m_GameplayActionsCallbackInterface.OnRun;
			wrapper31.m_Gameplay_Run.performed -= value6;
			GameplayActions gameplayActions17 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper33 = gameplayActions17.m_Wrapper;
			GameInput wrapper34 = gameplayActions17.m_Wrapper;
			Action<InputAction.CallbackContext> value7 = wrapper34.m_GameplayActionsCallbackInterface.OnRun;
			wrapper33.m_Gameplay_Run.canceled -= value7;
			goto IL-1a1b;
			IL-0483:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0492;
			IL-0492:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1515 @ rax_v169+8]");
			((Delegate)action13).method = (((Delegate)action13).method_ptr = (IntPtr)0);
			((Delegate)action13).m_target = gameplayActionsCallbackInterface13;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray11 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Jump + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray11)->Remove(action13);
			GameplayActions gameplayActions18 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper35 = gameplayActions18.m_Wrapper;
			InputAction gameplay_Jump2 = wrapper35.m_Gameplay_Jump;
			GameInput wrapper36 = gameplayActions18.m_Wrapper;
			IGameplayActions gameplayActionsCallbackInterface16 = wrapper36.m_GameplayActionsCallbackInterface;
			Action<InputAction.CallbackContext> action16 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num71 = (nint)gameplayActionsCallbackInterface16;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1700 @ r10_v5 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num72 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1700 @ r10_v5 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-05b1;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1700 @ r10_v5 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj28 = 0;
			int num73 = 0;
			while (true)
			{
				ushort num74 = (ushort)num73;
				int num75 = num74 + num74;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1728 @ rdx_v216+v1744 @ rcx_v317 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num73++;
				if ((uint)num73 >= (uint)num72)
				{
					goto IL-05b1;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1728 @ rdx_v216+8+v1744 @ rcx_v317 (System.Int32)*8]");
			object obj29 = (nint)0 + (nint)1;
			int num76 = obj29 << 4;
			int num77 = num76 + 312;
			object obj30 = num77 + num71;
			goto IL-05c0;
			IL-0a78:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2770 @ rax_v204+8]");
			((Delegate)action10).method = (((Delegate)action10).method_ptr = (IntPtr)0);
			((Delegate)action10).m_target = gameplayActionsCallbackInterface10;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray12 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Attack3 + 224);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray12)->Remove(action10);
			GameplayActions gameplayActions19 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper37 = gameplayActions19.m_Wrapper;
			InputAction gameplay_Interact3 = wrapper37.m_Gameplay_Interact;
			GameInput wrapper38 = gameplayActions19.m_Wrapper;
			IGameplayActions gameplayActionsCallbackInterface17 = wrapper38.m_GameplayActionsCallbackInterface;
			Action<InputAction.CallbackContext> action17 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num78 = (nint)gameplayActionsCallbackInterface17;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2966 @ r10_v10 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num79 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2966 @ r10_v10 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0b97;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2966 @ r10_v10 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj31 = 0;
			int num80 = 0;
			while (true)
			{
				ushort num81 = (ushort)num80;
				int num82 = num81 + num81;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2987 @ rdx_v201+v3004 @ rcx_v287 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num80++;
				if ((uint)num80 >= (uint)num79)
				{
					goto IL-0b97;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2987 @ rdx_v201+8+v3004 @ rcx_v287 (System.Int32)*8]");
			object obj32 = (nint)0 + (nint)3;
			int num83 = obj32 << 4;
			int num84 = num83 + 312;
			object obj33 = num84 + num78;
			goto IL-0ba6;
			IL-0f21:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0f30;
			IL-1644:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5314 @ rax_v274+8]");
			Action<InputAction.CallbackContext> action18;
			((Delegate)action18).method = (((Delegate)action18).method_ptr = (IntPtr)0);
			IGameplayActions gameplayActionsCallbackInterface18;
			((Delegate)action18).m_target = gameplayActionsCallbackInterface18;
			InputAction gameplay_RotateCamera2;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray13 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_RotateCamera2 + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray13)->Remove(action18);
			GameplayActions gameplayActions20 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper39 = gameplayActions20.m_Wrapper;
			gameplay_RotateCamera = wrapper39.m_Gameplay_RotateCamera;
			GameInput wrapper40 = gameplayActions20.m_Wrapper;
			gameplayActionsCallbackInterface15 = wrapper40.m_GameplayActionsCallbackInterface;
			action15 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num85 = (nint)gameplayActionsCallbackInterface15;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5466 @ r10_v20 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num86 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5466 @ r10_v20 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-1763;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5466 @ r10_v20 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj34 = 0;
			int num87 = 0;
			while (true)
			{
				ushort num88 = (ushort)num87;
				int num89 = num88 + num88;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5485 @ rdx_v171+v5496 @ rcx_v227 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num87++;
				if ((uint)num87 >= (uint)num86)
				{
					goto IL-1763;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5485 @ rdx_v171+8+v5496 @ rcx_v227 (System.Int32)*8]");
			object obj35 = (nint)0 + (nint)6;
			int num90 = obj35 << 4;
			int num91 = num90 + 312;
			object obj36 = num91 + num85;
			goto IL-1772;
			IL-1507:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-1516;
			IL-05b1:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-05c0;
			IL-05c0:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1764 @ rax_v176+8]");
			((Delegate)action16).method = (((Delegate)action16).method_ptr = (IntPtr)0);
			((Delegate)action16).m_target = gameplayActionsCallbackInterface16;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray14 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Jump2 + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray14)->Remove(action16);
			GameplayActions gameplayActions21 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper41 = gameplayActions21.m_Wrapper;
			InputAction gameplay_Jump3 = wrapper41.m_Gameplay_Jump;
			GameInput wrapper42 = gameplayActions21.m_Wrapper;
			IGameplayActions gameplayActionsCallbackInterface19 = wrapper42.m_GameplayActionsCallbackInterface;
			Action<InputAction.CallbackContext> action19 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num92 = (nint)gameplayActionsCallbackInterface19;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1959 @ r10_v6 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num93 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1959 @ r10_v6 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-06df;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1959 @ r10_v6 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj37 = 0;
			int num94 = 0;
			while (true)
			{
				ushort num95 = (ushort)num94;
				int num96 = num95 + num95;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1980 @ rdx_v213+v1997 @ rcx_v311 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num94++;
				if ((uint)num94 >= (uint)num93)
				{
					goto IL-06df;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1980 @ rdx_v213+8+v1997 @ rcx_v311 (System.Int32)*8]");
			object obj38 = (nint)0 + (nint)1;
			int num97 = obj38 << 4;
			int num98 = num97 + 312;
			object obj39 = num98 + num92;
			goto IL-06ee;
			IL-0df3:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0e02;
			IL-1a1b:
			GameInput wrapper43 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			wrapper43.m_GameplayActionsCallbackInterface = instance;
			if (instance != null)
			{
				GameInput wrapper44 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value8 = instance.OnMove;
				wrapper44.m_Gameplay_Move.started += value8;
				GameInput wrapper45 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value9 = instance.OnMove;
				wrapper45.m_Gameplay_Move.performed += value9;
				GameInput wrapper46 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value10 = instance.OnMove;
				wrapper46.m_Gameplay_Move.canceled += value10;
				GameInput wrapper47 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value11 = instance.OnJump;
				wrapper47.m_Gameplay_Jump.started += value11;
				GameInput wrapper48 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value12 = instance.OnJump;
				wrapper48.m_Gameplay_Jump.performed += value12;
				GameInput wrapper49 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value13 = instance.OnJump;
				wrapper49.m_Gameplay_Jump.canceled += value13;
				GameInput wrapper50 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value14 = instance.OnAttack;
				wrapper50.m_Gameplay_Attack.started += value14;
				GameInput wrapper51 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value15 = instance.OnAttack;
				wrapper51.m_Gameplay_Attack.performed += value15;
				GameInput wrapper52 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value16 = instance.OnAttack;
				wrapper52.m_Gameplay_Attack.canceled += value16;
				GameInput wrapper53 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value17 = instance.OnInteract;
				wrapper53.m_Gameplay_Interact.started += value17;
				GameInput wrapper54 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value18 = instance.OnInteract;
				wrapper54.m_Gameplay_Interact.performed += value18;
				GameInput wrapper55 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value19 = instance.OnInteract;
				wrapper55.m_Gameplay_Interact.canceled += value19;
				GameInput wrapper56 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value20 = instance.OnPause;
				wrapper56.m_Gameplay_Pause.started += value20;
				GameInput wrapper57 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value21 = instance.OnPause;
				wrapper57.m_Gameplay_Pause.performed += value21;
				GameInput wrapper58 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value22 = instance.OnPause;
				wrapper58.m_Gameplay_Pause.canceled += value22;
				GameInput wrapper59 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value23 = instance.OnOpenInventory;
				wrapper59.m_Gameplay_OpenInventory.started += value23;
				GameInput wrapper60 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value24 = instance.OnOpenInventory;
				wrapper60.m_Gameplay_OpenInventory.performed += value24;
				GameInput wrapper61 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value25 = instance.OnOpenInventory;
				wrapper61.m_Gameplay_OpenInventory.canceled += value25;
				GameInput wrapper62 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value26 = instance.OnRotateCamera;
				wrapper62.m_Gameplay_RotateCamera.started += value26;
				GameInput wrapper63 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value27 = instance.OnRotateCamera;
				wrapper63.m_Gameplay_RotateCamera.performed += value27;
				GameInput wrapper64 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value28 = instance.OnRotateCamera;
				wrapper64.m_Gameplay_RotateCamera.canceled += value28;
				GameInput wrapper65 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value29 = instance.OnMouseControlCamera;
				wrapper65.m_Gameplay_MouseControlCamera.started += value29;
				GameInput wrapper66 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value30 = instance.OnMouseControlCamera;
				wrapper66.m_Gameplay_MouseControlCamera.performed += value30;
				GameInput wrapper67 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value31 = instance.OnMouseControlCamera;
				wrapper67.m_Gameplay_MouseControlCamera.canceled += value31;
				GameInput wrapper68 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value32 = instance.OnRun;
				wrapper68.m_Gameplay_Run.started += value32;
				GameInput wrapper69 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value33 = instance.OnRun;
				wrapper69.m_Gameplay_Run.performed += value33;
				GameInput wrapper70 = ((GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value34 = instance.OnRun;
				wrapper70.m_Gameplay_Run.canceled += value34;
			}
			return;
			IL-0b97:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0ba6;
			IL-1516:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5040 @ rax_v267+8]");
			((Delegate)action8).method = (((Delegate)action8).method_ptr = (IntPtr)0);
			((Delegate)action8).m_target = gameplayActionsCallbackInterface8;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray15 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_OpenInventory3 + 224);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray15)->Remove(action8);
			GameplayActions gameplayActions22 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper71 = gameplayActions22.m_Wrapper;
			gameplay_RotateCamera2 = wrapper71.m_Gameplay_RotateCamera;
			GameInput wrapper72 = gameplayActions22.m_Wrapper;
			gameplayActionsCallbackInterface18 = wrapper72.m_GameplayActionsCallbackInterface;
			action18 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num99 = (nint)gameplayActionsCallbackInterface18;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5247 @ r10_v19 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num100 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5247 @ r10_v19 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-1635;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5247 @ r10_v19 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj40 = 0;
			int num101 = 0;
			while (true)
			{
				ushort num102 = (ushort)num101;
				int num103 = num102 + num102;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5275 @ rdx_v174+v5294 @ rcx_v233 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num101++;
				if ((uint)num101 >= (uint)num100)
				{
					goto IL-1635;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5275 @ rdx_v174+8+v5294 @ rcx_v233 (System.Int32)*8]");
			object obj41 = (nint)0 + (nint)6;
			int num104 = obj41 << 4;
			int num105 = num104 + 312;
			object obj42 = num105 + num99;
			goto IL-1644;
			IL-06df:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-06ee;
			IL-06ee:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2017 @ rax_v183+8]");
			((Delegate)action19).method = (((Delegate)action19).method_ptr = (IntPtr)0);
			((Delegate)action19).m_target = gameplayActionsCallbackInterface19;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray16 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Jump3 + 224);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray16)->Remove(action19);
			GameplayActions gameplayActions23 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper73 = gameplayActions23.m_Wrapper;
			gameplay_Attack = wrapper73.m_Gameplay_Attack;
			GameInput wrapper74 = gameplayActions23.m_Wrapper;
			gameplayActionsCallbackInterface2 = wrapper74.m_GameplayActionsCallbackInterface;
			action2 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num106 = (nint)gameplayActionsCallbackInterface2;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2202 @ r10_v7 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num107 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2202 @ r10_v7 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-080d;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2202 @ r10_v7 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj43 = 0;
			int num108 = 0;
			while (true)
			{
				ushort num109 = (ushort)num108;
				int num110 = num109 + num109;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2230 @ rdx_v210+v2246 @ rcx_v305 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num108++;
				if ((uint)num108 >= (uint)num107)
				{
					goto IL-080d;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2230 @ rdx_v210+8+v2246 @ rcx_v305 (System.Int32)*8]");
			object obj44 = (nint)0 + (nint)2;
			int num111 = obj44 << 4;
			int num112 = num111 + 312;
			object obj45 = num112 + num106;
			goto IL-081c;
			IL-0ba6:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3024 @ rax_v211+8]");
			((Delegate)action17).method = (((Delegate)action17).method_ptr = (IntPtr)0);
			((Delegate)action17).m_target = gameplayActionsCallbackInterface17;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray17 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Interact3 + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray17)->Remove(action17);
			GameplayActions gameplayActions24 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper75 = gameplayActions24.m_Wrapper;
			gameplay_Interact = wrapper75.m_Gameplay_Interact;
			GameInput wrapper76 = gameplayActions24.m_Wrapper;
			gameplayActionsCallbackInterface11 = wrapper76.m_GameplayActionsCallbackInterface;
			action11 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num113 = (nint)gameplayActionsCallbackInterface11;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3210 @ r10_v11 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num114 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3210 @ r10_v11 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0cc5;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3210 @ r10_v11 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj46 = 0;
			int num115 = 0;
			while (true)
			{
				ushort num116 = (ushort)num115;
				int num117 = num116 + num116;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3238 @ rdx_v198+v3254 @ rcx_v281 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num115++;
				if ((uint)num115 >= (uint)num114)
				{
					goto IL-0cc5;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3238 @ rdx_v198+8+v3254 @ rcx_v281 (System.Int32)*8]");
			object obj47 = (nint)0 + (nint)3;
			int num118 = obj47 << 4;
			int num119 = num118 + 312;
			object obj48 = num119 + num113;
			goto IL-0cd4;
			IL-0e02:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3528 @ rax_v225+8]");
			((Delegate)action12).method = (((Delegate)action12).method_ptr = (IntPtr)0);
			((Delegate)action12).m_target = gameplayActionsCallbackInterface12;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray18 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Interact2 + 224);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray18)->Remove(action12);
			GameplayActions gameplayActions25 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper77 = gameplayActions25.m_Wrapper;
			InputAction gameplay_Pause3 = wrapper77.m_Gameplay_Pause;
			GameInput wrapper78 = gameplayActions25.m_Wrapper;
			IGameplayActions gameplayActionsCallbackInterface20 = wrapper78.m_GameplayActionsCallbackInterface;
			Action<InputAction.CallbackContext> action20 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num120 = (nint)gameplayActionsCallbackInterface20;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3714 @ r10_v13 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num121 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3714 @ r10_v13 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0f21;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3714 @ r10_v13 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj49 = 0;
			int num122 = 0;
			while (true)
			{
				ushort num123 = (ushort)num122;
				int num124 = num123 + num123;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3742 @ rdx_v192+v3758 @ rcx_v269 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num122++;
				if ((uint)num122 >= (uint)num121)
				{
					goto IL-0f21;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3742 @ rdx_v192+8+v3758 @ rcx_v269 (System.Int32)*8]");
			object obj50 = (nint)0 + (nint)4;
			int num125 = obj50 << 4;
			int num126 = num125 + 312;
			object obj51 = num126 + num120;
			goto IL-0f30;
			IL-0f30:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3778 @ rax_v232+8]");
			((Delegate)action20).method = (((Delegate)action20).method_ptr = (IntPtr)0);
			((Delegate)action20).m_target = gameplayActionsCallbackInterface20;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray19 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_Pause3 + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray19)->Remove(action20);
			GameplayActions gameplayActions26 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper79 = gameplayActions26.m_Wrapper;
			gameplay_Pause2 = wrapper79.m_Gameplay_Pause;
			GameInput wrapper80 = gameplayActions26.m_Wrapper;
			gameplayActionsCallbackInterface14 = wrapper80.m_GameplayActionsCallbackInterface;
			action14 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num127 = (nint)gameplayActionsCallbackInterface14;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3974 @ r10_v14 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num128 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3974 @ r10_v14 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-104f;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3974 @ r10_v14 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj52 = 0;
			int num129 = 0;
			while (true)
			{
				ushort num130 = (ushort)num129;
				int num131 = num130 + num130;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3995 @ rdx_v189+v4012 @ rcx_v263 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num129++;
				if ((uint)num129 >= (uint)num128)
				{
					goto IL-104f;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3995 @ rdx_v189+8+v4012 @ rcx_v263 (System.Int32)*8]");
			object obj53 = (nint)0 + (nint)4;
			int num132 = obj53 << 4;
			int num133 = num132 + 312;
			object obj54 = num133 + num127;
			goto IL-105e;
			IL-12ba:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4536 @ rax_v253+8]");
			((Delegate)action6).method = (((Delegate)action6).method_ptr = (IntPtr)0);
			((Delegate)action6).m_target = gameplayActionsCallbackInterface6;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray20 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(gameplay_OpenInventory + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray20)->Remove(action6);
			GameplayActions gameplayActions27 = (GameplayActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper81 = gameplayActions27.m_Wrapper;
			gameplay_OpenInventory2 = wrapper81.m_Gameplay_OpenInventory;
			GameInput wrapper82 = gameplayActions27.m_Wrapper;
			gameplayActionsCallbackInterface7 = wrapper82.m_GameplayActionsCallbackInterface;
			action7 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num134 = (nint)gameplayActionsCallbackInterface7;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4722 @ r10_v17 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			int num135 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4722 @ r10_v17 (Il2CppClass<GameInput+IGameplayActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-13d9;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4722 @ r10_v17 (Il2CppClass<GameInput+IGameplayActions>)+B0]");
			object obj55 = 0;
			int num136 = 0;
			while (true)
			{
				ushort num137 = (ushort)num136;
				int num138 = num137 + num137;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4750 @ rdx_v180+v4766 @ rcx_v245 (System.Int32)*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				num136++;
				if ((uint)num136 >= (uint)num135)
				{
					goto IL-13d9;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4750 @ rdx_v180+8+v4766 @ rcx_v245 (System.Int32)*8]");
			object obj56 = (nint)0 + (nint)5;
			int num139 = obj56 << 4;
			int num140 = num139 + 312;
			object obj57 = num140 + num134;
			goto IL-13e8;
		}
	}

	public struct MenusActions
	{
		private GameInput m_Wrapper;

		public unsafe_Disabled InputAction MoveSelection
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_MoveSelection;
			}
		}

		public unsafe_Disabled InputAction Navigate
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_Navigate;
			}
		}

		public unsafe_Disabled InputAction Submit
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_Submit;
			}
		}

		public unsafe_Disabled InputAction Confirm
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_Confirm;
			}
		}

		public unsafe_Disabled InputAction Cancel
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_Cancel;
			}
		}

		public unsafe_Disabled InputAction MouseMove
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_MouseMove;
			}
		}

		public unsafe_Disabled InputAction Unpause
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_Unpause;
			}
		}

		public unsafe_Disabled InputAction ChangeTab
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_ChangeTab;
			}
		}

		public unsafe_Disabled InputAction InventoryActionButton
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_InventoryActionButton;
			}
		}

		public unsafe_Disabled InputAction SaveActionButton
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_SaveActionButton;
			}
		}

		public unsafe_Disabled InputAction ResetActionButton
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_ResetActionButton;
			}
		}

		public unsafe_Disabled InputAction Click
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_Click;
			}
		}

		public unsafe_Disabled InputAction Point
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_Point;
			}
		}

		public unsafe_Disabled InputAction RightClick
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_RightClick;
			}
		}

		public unsafe_Disabled InputAction CloseInventory
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Menus_CloseInventory;
			}
		}

		public unsafe_Disabled bool enabled
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				InputActionMap menus = wrapper.m_Menus;
				return menus.m_EnabledActionsCount > 0;
			}
		}

		public MenusActions(GameInput wrapper)
		{
		}

		public unsafe_Disabled InputActionMap Get()
		{
			// IL-0005: Expected VT, but got Ref
			GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			return wrapper.m_Menus;
		}

		public unsafe_Disabled void Enable()
		{
			// IL-0006: Expected VT, but got Ref
			GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			InputActionMap menus = wrapper.m_Menus;
			InputAction[] actions = menus.m_Actions;
			if (menus.m_Actions != null && menus.m_EnabledActionsCount != actions.Length)
			{
				if (menus.m_State == null || menus.m_NeedToResolveBindings)
				{
					menus.ResolveBindings();
				}
				menus.m_State.EnableAllActions(menus);
			}
		}

		public unsafe_Disabled void Disable()
		{
			// IL-0005: Expected VT, but got Ref
			GameInput wrapper = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			InputActionMap menus = wrapper.m_Menus;
			if (menus.m_EnabledActionsCount > 0)
			{
				menus.m_State.DisableAllActions(menus);
			}
		}

		public static implicit operator InputActionMap(MenusActions set)
		{
			GameInput wrapper = set.m_Wrapper;
			return wrapper.m_Menus;
		}

		public unsafe_Disabled void SetCallbacks(IMenusActions instance)
		{
			// IL-2fea: Expected VT, but got Ref
			// IL-1eb6: Expected VT, but got Ref
			// IL-0079: Expected I, but got Obj
			// IL-00c1: Expected Obj, but got I
			// IL-1ef8: Expected VT, but got Ref
			// IL-2b78: Expected Obj, but got I
			// IL-303c: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-3041: Expected VT, but got Unknown
			// IL-304e: Expected Ref, but got VT
			// IL-3053: Expected VT, but got Ref
			// IL-1f3e: Expected VT, but got Ref
			// IL-01a7: Expected I, but got Obj
			// IL-1f84: Expected VT, but got Ref
			// IL-01ef: Expected Obj, but got I
			// IL-2bae: Expected Obj, but got I
			// IL-1fca: Expected VT, but got Ref
			// IL-30a1: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-30a6: Expected VT, but got Unknown
			// IL-30b3: Expected Ref, but got VT
			// IL-30b8: Expected VT, but got Ref
			// IL-02d5: Expected I, but got Obj
			// IL-2010: Expected VT, but got Ref
			// IL-031d: Expected Obj, but got I
			// IL-2056: Expected VT, but got Ref
			// IL-2be4: Expected Obj, but got I
			// IL-3106: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-310b: Expected VT, but got Unknown
			// IL-3118: Expected Ref, but got VT
			// IL-311d: Expected VT, but got Ref
			// IL-209c: Expected VT, but got Ref
			// IL-0403: Expected I, but got Obj
			// IL-044b: Expected Obj, but got I
			// IL-20e2: Expected VT, but got Ref
			// IL-2bff: Expected Obj, but got I
			// IL-2c0d: Expected I4, but got Obj
			// IL-2c28: Expected Obj, but got I
			// IL-316b: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-3170: Expected VT, but got Unknown
			// IL-317d: Expected Ref, but got VT
			// IL-3182: Expected VT, but got Ref
			// IL-2128: Expected VT, but got Ref
			// IL-0531: Expected I, but got Obj
			// IL-216e: Expected VT, but got Ref
			// IL-0579: Expected Obj, but got I
			// IL-2c43: Expected Obj, but got I
			// IL-2c51: Expected I4, but got Obj
			// IL-2c6c: Expected Obj, but got I
			// IL-21b4: Expected VT, but got Ref
			// IL-31d0: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-31d5: Expected VT, but got Unknown
			// IL-31e2: Expected Ref, but got VT
			// IL-31e7: Expected VT, but got Ref
			// IL-065f: Expected I, but got Obj
			// IL-21fa: Expected VT, but got Ref
			// IL-06a7: Expected Obj, but got I
			// IL-2240: Expected VT, but got Ref
			// IL-2c87: Expected Obj, but got I
			// IL-2c95: Expected I4, but got Obj
			// IL-2cb0: Expected Obj, but got I
			// IL-3235: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-323a: Expected VT, but got Unknown
			// IL-3247: Expected Ref, but got VT
			// IL-324c: Expected VT, but got Ref
			// IL-2286: Expected VT, but got Ref
			// IL-078d: Expected I, but got Obj
			// IL-07d5: Expected Obj, but got I
			// IL-22cc: Expected VT, but got Ref
			// IL-2ccb: Expected Obj, but got I
			// IL-2cd9: Expected I4, but got Obj
			// IL-2cf4: Expected Obj, but got I
			// IL-329a: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-329f: Expected VT, but got Unknown
			// IL-32ac: Expected Ref, but got VT
			// IL-32b1: Expected VT, but got Ref
			// IL-2312: Expected VT, but got Ref
			// IL-08bb: Expected I, but got Obj
			// IL-2358: Expected VT, but got Ref
			// IL-0903: Expected Obj, but got I
			// IL-2d0f: Expected Obj, but got I
			// IL-2d1d: Expected I4, but got Obj
			// IL-2d38: Expected Obj, but got I
			// IL-239e: Expected VT, but got Ref
			// IL-32ff: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-3304: Expected VT, but got Unknown
			// IL-3311: Expected Ref, but got VT
			// IL-3316: Expected VT, but got Ref
			// IL-09e9: Expected I, but got Obj
			// IL-23e4: Expected VT, but got Ref
			// IL-0a31: Expected Obj, but got I
			// IL-242a: Expected VT, but got Ref
			// IL-2d53: Expected Obj, but got I
			// IL-2d61: Expected I4, but got Obj
			// IL-2d7c: Expected Obj, but got I
			// IL-3364: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-3369: Expected VT, but got Unknown
			// IL-3376: Expected Ref, but got VT
			// IL-337b: Expected VT, but got Ref
			// IL-2470: Expected VT, but got Ref
			// IL-0b17: Expected I, but got Obj
			// IL-0b5f: Expected Obj, but got I
			// IL-24b6: Expected VT, but got Ref
			// IL-2d97: Expected Obj, but got I
			// IL-2da5: Expected I4, but got Obj
			// IL-2dc0: Expected Obj, but got I
			// IL-33c9: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-33ce: Expected VT, but got Unknown
			// IL-33db: Expected Ref, but got VT
			// IL-33e0: Expected VT, but got Ref
			// IL-24fc: Expected VT, but got Ref
			// IL-0c45: Expected I, but got Obj
			// IL-2542: Expected VT, but got Ref
			// IL-0c8d: Expected Obj, but got I
			// IL-2ddb: Expected Obj, but got I
			// IL-2de9: Expected I4, but got Obj
			// IL-2e04: Expected Obj, but got I
			// IL-2588: Expected VT, but got Ref
			// IL-342e: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-3433: Expected VT, but got Unknown
			// IL-3440: Expected Ref, but got VT
			// IL-3445: Expected VT, but got Ref
			// IL-0d73: Expected I, but got Obj
			// IL-25ce: Expected VT, but got Ref
			// IL-0dbb: Expected Obj, but got I
			// IL-2614: Expected VT, but got Ref
			// IL-2e1f: Expected Obj, but got I
			// IL-2e2d: Expected I4, but got Obj
			// IL-2e48: Expected Obj, but got I
			// IL-3493: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-3498: Expected VT, but got Unknown
			// IL-34a5: Expected Ref, but got VT
			// IL-34aa: Expected VT, but got Ref
			// IL-265a: Expected VT, but got Ref
			// IL-0ea1: Expected I, but got Obj
			// IL-0ee9: Expected Obj, but got I
			// IL-26a0: Expected VT, but got Ref
			// IL-2e63: Expected Obj, but got I
			// IL-2e71: Expected I4, but got Obj
			// IL-2e8c: Expected Obj, but got I
			// IL-34f8: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-34fd: Expected VT, but got Unknown
			// IL-350a: Expected Ref, but got VT
			// IL-350f: Expected VT, but got Ref
			// IL-26e6: Expected VT, but got Ref
			// IL-0fcf: Expected I, but got Obj
			// IL-272c: Expected VT, but got Ref
			// IL-1017: Expected Obj, but got I
			// IL-2ea7: Expected Obj, but got I
			// IL-2eb5: Expected I4, but got Obj
			// IL-2ed0: Expected Obj, but got I
			// IL-2772: Expected VT, but got Ref
			// IL-355d: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-3562: Expected VT, but got Unknown
			// IL-356f: Expected Ref, but got VT
			// IL-3574: Expected VT, but got Ref
			// IL-10fd: Expected I, but got Obj
			// IL-27b8: Expected VT, but got Ref
			// IL-1145: Expected Obj, but got I
			// IL-27fe: Expected VT, but got Ref
			// IL-2eeb: Expected Obj, but got I
			// IL-2ef9: Expected I4, but got Obj
			// IL-2f14: Expected Obj, but got I
			// IL-35c2: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-35c7: Expected VT, but got Unknown
			// IL-35d4: Expected Ref, but got VT
			// IL-35d9: Expected VT, but got Ref
			// IL-2844: Expected VT, but got Ref
			// IL-122b: Expected I, but got Obj
			// IL-1273: Expected Obj, but got I
			// IL-288a: Expected VT, but got Ref
			// IL-2f2f: Expected Obj, but got I
			// IL-2f3d: Expected I4, but got Obj
			// IL-2f58: Expected Obj, but got I
			// IL-3627: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-362c: Expected VT, but got Unknown
			// IL-3639: Expected Ref, but got VT
			// IL-363e: Expected VT, but got Ref
			// IL-28d0: Expected VT, but got Ref
			// IL-1359: Expected I, but got Obj
			// IL-2916: Expected VT, but got Ref
			// IL-13a1: Expected Obj, but got I
			// IL-2f73: Expected Obj, but got I
			// IL-2f81: Expected I4, but got Obj
			// IL-2f9c: Expected Obj, but got I
			// IL-295c: Expected VT, but got Ref
			// IL-368c: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-3691: Expected VT, but got Unknown
			// IL-369e: Expected Ref, but got VT
			// IL-36a3: Expected VT, but got Ref
			// IL-1487: Expected I, but got Obj
			// IL-29a2: Expected VT, but got Ref
			// IL-14cf: Expected Obj, but got I
			// IL-29e8: Expected VT, but got Ref
			// IL-1569: Expected VT, but got Ref
			// IL-2fb7: Expected Obj, but got I
			// IL-2fc5: Expected I4, but got Obj
			// IL-2fe0: Expected Obj, but got I
			// IL-2a2e: Expected VT, but got Ref
			// IL-15c1: Expected VT, but got Ref
			// IL-2a74: Expected VT, but got Ref
			// IL-1619: Expected VT, but got Ref
			// IL-2aba: Expected VT, but got Ref
			// IL-1671: Expected VT, but got Ref
			// IL-2b00: Expected VT, but got Ref
			// IL-16c9: Expected VT, but got Ref
			// IL-1721: Expected VT, but got Ref
			// IL-1779: Expected VT, but got Ref
			// IL-17d1: Expected VT, but got Ref
			// IL-1829: Expected VT, but got Ref
			// IL-1881: Expected VT, but got Ref
			// IL-18d9: Expected VT, but got Ref
			// IL-1931: Expected VT, but got Ref
			// IL-1989: Expected VT, but got Ref
			// IL-19e1: Expected VT, but got Ref
			// IL-1a39: Expected VT, but got Ref
			// IL-1a91: Expected VT, but got Ref
			// IL-1ae9: Expected VT, but got Ref
			// IL-1b41: Expected VT, but got Ref
			// IL-1b99: Expected VT, but got Ref
			// IL-1bf1: Expected VT, but got Ref
			// IL-1c49: Expected VT, but got Ref
			// IL-1ca1: Expected VT, but got Ref
			// IL-1cf9: Expected VT, but got Ref
			// IL-1d51: Expected VT, but got Ref
			// IL-1da9: Expected VT, but got Ref
			// IL-1e01: Expected VT, but got Ref
			// IL-1e59: Expected VT, but got Ref
			MenusActions menusActions = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper = menusActions.m_Wrapper;
			IMenusActions menusActionsCallbackInterface = wrapper.m_MenusActionsCallbackInterface;
			InputAction menus_MoveSelection;
			Action<InputAction.CallbackContext> action;
			if (wrapper.m_MenusActionsCallbackInterface != null)
			{
				GameInput wrapper2 = menusActions.m_Wrapper;
				menus_MoveSelection = wrapper2.m_Menus_MoveSelection;
				action = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
				nint num = (nint)menusActionsCallbackInterface;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v643 @ r11_v1 (Il2CppClass<GameInput+IMenusActions>)+12A]");
				int num2 = 0;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v643 @ r11_v1 (Il2CppClass<GameInput+IMenusActions>)+12A]");
				if ((nuint)0u >= (nuint)0u)
				{
					goto IL-00f9;
				}
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v643 @ r11_v1 (Il2CppClass<GameInput+IMenusActions>)+B0]");
				object obj = 0;
				int num3 = 0;
				while (true)
				{
					ushort num4 = (ushort)num3;
					int num5 = num4 + num4;
					Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v682 @ r8_v347+v726 @ rdx_v332 (System.Int32)*8]");
					if (0 == (nint)typeof(IMenusActions))
					{
						break;
					}
					num3++;
					if ((uint)num3 >= (uint)num2)
					{
						goto IL-00f9;
					}
				}
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v682 @ r8_v347+8+v726 @ rdx_v332 (System.Int32)*8]");
				int num6 = (int)((nint)0 << 4);
				int num7 = num6 + 312;
				object obj2 = num7 + num;
				goto IL-0108;
			}
			goto IL-1eb1;
			IL-0cd4:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3610 @ rax_v308+8]");
			Action<InputAction.CallbackContext> action2;
			((Delegate)action2).method = (((Delegate)action2).method_ptr = (IntPtr)0);
			IMenusActions menusActionsCallbackInterface2;
			((Delegate)action2).m_target = menusActionsCallbackInterface2;
			InputAction menus_Confirm;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_Confirm + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray)->Remove(action2);
			MenusActions menusActions2 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper3 = menusActions2.m_Wrapper;
			InputAction menus_Confirm2 = wrapper3.m_Menus_Confirm;
			GameInput wrapper4 = menusActions2.m_Wrapper;
			IMenusActions menusActionsCallbackInterface3 = wrapper4.m_MenusActionsCallbackInterface;
			Action<InputAction.CallbackContext> action3 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num8 = (nint)menusActionsCallbackInterface3;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3806 @ r10_v12 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num9 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3806 @ r10_v12 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0df3;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3806 @ r10_v12 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj3 = 0;
			int num10 = 0;
			while (true)
			{
				ushort num11 = (ushort)num10;
				int num12 = num11 + num11;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3827 @ rdx_v298+v3844 @ rcx_v404 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num10++;
				if ((uint)num10 >= (uint)num9)
				{
					goto IL-0df3;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3827 @ rdx_v298+8+v3844 @ rcx_v404 (System.Int32)*8]");
			object obj4 = (nint)0 + (nint)3;
			int num13 = obj4 << 4;
			int num14 = num13 + 312;
			object obj5 = num14 + num8;
			goto IL-0e02;
			IL-0df3:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0e02;
			IL-13e8:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5124 @ rax_v350+8]");
			Action<InputAction.CallbackContext> action4;
			((Delegate)action4).method = (((Delegate)action4).method_ptr = (IntPtr)0);
			IMenusActions menusActionsCallbackInterface4;
			((Delegate)action4).m_target = menusActionsCallbackInterface4;
			InputAction menus_MouseMove;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray2 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_MouseMove + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray2)->Remove(action4);
			MenusActions menusActions3 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper5 = menusActions3.m_Wrapper;
			InputAction menus_MouseMove2 = wrapper5.m_Menus_MouseMove;
			GameInput wrapper6 = menusActions3.m_Wrapper;
			IMenusActions menusActionsCallbackInterface5 = wrapper6.m_MenusActionsCallbackInterface;
			Action<InputAction.CallbackContext> action5 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num15 = (nint)menusActionsCallbackInterface5;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5319 @ r10_v18 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num16 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5319 @ r10_v18 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-1507;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5319 @ r10_v18 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj6 = 0;
			int num17 = 0;
			while (true)
			{
				ushort num18 = (ushort)num17;
				int num19 = num18 + num18;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5341 @ rdx_v279+v5343 @ rax_v477 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num17++;
				if ((uint)num17 >= (uint)num16)
				{
					goto IL-1507;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5341 @ rdx_v279+8+v5343 @ rax_v477 (System.Int32)*8]");
			object obj7 = (nint)0 + (nint)5;
			int num20 = obj7 << 4;
			int num21 = num20 + 312;
			object obj8 = num21 + num15;
			goto IL-1516;
			IL-1507:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-1516;
			IL-0f30:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4114 @ rax_v322+8]");
			Action<InputAction.CallbackContext> action6;
			((Delegate)action6).method = (((Delegate)action6).method_ptr = (IntPtr)0);
			IMenusActions menusActionsCallbackInterface6;
			((Delegate)action6).m_target = menusActionsCallbackInterface6;
			InputAction menus_Cancel;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray3 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_Cancel + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray3)->Remove(action6);
			MenusActions menusActions4 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper7 = menusActions4.m_Wrapper;
			InputAction menus_Cancel2 = wrapper7.m_Menus_Cancel;
			GameInput wrapper8 = menusActions4.m_Wrapper;
			IMenusActions menusActionsCallbackInterface7 = wrapper8.m_MenusActionsCallbackInterface;
			Action<InputAction.CallbackContext> action7 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num22 = (nint)menusActionsCallbackInterface7;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4310 @ r10_v14 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num23 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4310 @ r10_v14 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-104f;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4310 @ r10_v14 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj9 = 0;
			int num24 = 0;
			while (true)
			{
				ushort num25 = (ushort)num24;
				int num26 = num25 + num25;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4331 @ rdx_v292+v4348 @ rcx_v392 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num24++;
				if ((uint)num24 >= (uint)num23)
				{
					goto IL-104f;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4331 @ rdx_v292+8+v4348 @ rcx_v392 (System.Int32)*8]");
			object obj10 = (nint)0 + (nint)4;
			int num27 = obj10 << 4;
			int num28 = num27 + 312;
			object obj11 = num28 + num22;
			goto IL-105e;
			IL-00f9:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0108;
			IL-0108:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v746 @ rax_v238+8]");
			((Delegate)action).method = (((Delegate)action).method_ptr = (IntPtr)0);
			((Delegate)action).m_target = menusActionsCallbackInterface;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray4 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_MoveSelection + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray4)->Remove(action);
			MenusActions menusActions5 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper9 = menusActions5.m_Wrapper;
			InputAction menus_MoveSelection2 = wrapper9.m_Menus_MoveSelection;
			GameInput wrapper10 = menusActions5.m_Wrapper;
			IMenusActions menusActionsCallbackInterface8 = wrapper10.m_MenusActionsCallbackInterface;
			Action<InputAction.CallbackContext> action8 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num29 = (nint)menusActionsCallbackInterface8;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v959 @ r10_v2 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num30 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v959 @ r10_v2 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0227;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v959 @ r10_v2 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj12 = 0;
			int num31 = 0;
			while (true)
			{
				ushort num32 = (ushort)num31;
				int num33 = num32 + num32;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v980 @ rdx_v328+v1005 @ rcx_v464 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num31++;
				if ((uint)num31 >= (uint)num30)
				{
					goto IL-0227;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v980 @ rdx_v328+8+v1005 @ rcx_v464 (System.Int32)*8]");
			int num34 = (int)((nint)0 << 4);
			int num35 = num34 + 312;
			object obj13 = num35 + num29;
			goto IL-0236;
			IL-080d:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-081c;
			IL-081c:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2602 @ rax_v280+8]");
			Action<InputAction.CallbackContext> action9;
			((Delegate)action9).method = (((Delegate)action9).method_ptr = (IntPtr)0);
			IMenusActions menusActionsCallbackInterface9;
			((Delegate)action9).m_target = menusActionsCallbackInterface9;
			InputAction menus_Submit;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray5 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_Submit + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray5)->Remove(action9);
			MenusActions menusActions6 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper11 = menusActions6.m_Wrapper;
			InputAction menus_Submit2 = wrapper11.m_Menus_Submit;
			GameInput wrapper12 = menusActions6.m_Wrapper;
			IMenusActions menusActionsCallbackInterface10 = wrapper12.m_MenusActionsCallbackInterface;
			Action<InputAction.CallbackContext> action10 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num36 = (nint)menusActionsCallbackInterface10;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2798 @ r10_v8 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num37 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2798 @ r10_v8 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-093b;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2798 @ r10_v8 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj14 = 0;
			int num38 = 0;
			while (true)
			{
				ushort num39 = (ushort)num38;
				int num40 = num39 + num39;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2819 @ rdx_v310+v2836 @ rcx_v428 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num38++;
				if ((uint)num38 >= (uint)num37)
				{
					goto IL-093b;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2819 @ rdx_v310+8+v2836 @ rcx_v428 (System.Int32)*8]");
			object obj15 = (nint)0 + (nint)2;
			int num41 = obj15 << 4;
			int num42 = num41 + 312;
			object obj16 = num42 + num36;
			goto IL-094a;
			IL-0b97:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0ba6;
			IL-1516:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5379 @ rax_v356+8]");
			((Delegate)action5).method = (((Delegate)action5).method_ptr = (IntPtr)0);
			((Delegate)action5).m_target = menusActionsCallbackInterface5;
			menus_MouseMove2.canceled -= action5;
			MenusActions menusActions7 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper13 = menusActions7.m_Wrapper;
			GameInput wrapper14 = menusActions7.m_Wrapper;
			Action<InputAction.CallbackContext> value = wrapper14.m_MenusActionsCallbackInterface.OnUnpause;
			wrapper13.m_Menus_Unpause.started -= value;
			MenusActions menusActions8 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper15 = menusActions8.m_Wrapper;
			GameInput wrapper16 = menusActions8.m_Wrapper;
			Action<InputAction.CallbackContext> value2 = wrapper16.m_MenusActionsCallbackInterface.OnUnpause;
			wrapper15.m_Menus_Unpause.performed -= value2;
			MenusActions menusActions9 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper17 = menusActions9.m_Wrapper;
			GameInput wrapper18 = menusActions9.m_Wrapper;
			Action<InputAction.CallbackContext> value3 = wrapper18.m_MenusActionsCallbackInterface.OnUnpause;
			wrapper17.m_Menus_Unpause.canceled -= value3;
			MenusActions menusActions10 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper19 = menusActions10.m_Wrapper;
			GameInput wrapper20 = menusActions10.m_Wrapper;
			Action<InputAction.CallbackContext> value4 = wrapper20.m_MenusActionsCallbackInterface.OnChangeTab;
			wrapper19.m_Menus_ChangeTab.started -= value4;
			MenusActions menusActions11 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper21 = menusActions11.m_Wrapper;
			GameInput wrapper22 = menusActions11.m_Wrapper;
			Action<InputAction.CallbackContext> value5 = wrapper22.m_MenusActionsCallbackInterface.OnChangeTab;
			wrapper21.m_Menus_ChangeTab.performed -= value5;
			MenusActions menusActions12 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper23 = menusActions12.m_Wrapper;
			GameInput wrapper24 = menusActions12.m_Wrapper;
			Action<InputAction.CallbackContext> value6 = wrapper24.m_MenusActionsCallbackInterface.OnChangeTab;
			wrapper23.m_Menus_ChangeTab.canceled -= value6;
			MenusActions menusActions13 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper25 = menusActions13.m_Wrapper;
			GameInput wrapper26 = menusActions13.m_Wrapper;
			Action<InputAction.CallbackContext> value7 = wrapper26.m_MenusActionsCallbackInterface.OnInventoryActionButton;
			wrapper25.m_Menus_InventoryActionButton.started -= value7;
			MenusActions menusActions14 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper27 = menusActions14.m_Wrapper;
			GameInput wrapper28 = menusActions14.m_Wrapper;
			Action<InputAction.CallbackContext> value8 = wrapper28.m_MenusActionsCallbackInterface.OnInventoryActionButton;
			wrapper27.m_Menus_InventoryActionButton.performed -= value8;
			MenusActions menusActions15 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper29 = menusActions15.m_Wrapper;
			GameInput wrapper30 = menusActions15.m_Wrapper;
			Action<InputAction.CallbackContext> value9 = wrapper30.m_MenusActionsCallbackInterface.OnInventoryActionButton;
			wrapper29.m_Menus_InventoryActionButton.canceled -= value9;
			MenusActions menusActions16 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper31 = menusActions16.m_Wrapper;
			GameInput wrapper32 = menusActions16.m_Wrapper;
			Action<InputAction.CallbackContext> value10 = wrapper32.m_MenusActionsCallbackInterface.OnSaveActionButton;
			wrapper31.m_Menus_SaveActionButton.started -= value10;
			MenusActions menusActions17 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper33 = menusActions17.m_Wrapper;
			GameInput wrapper34 = menusActions17.m_Wrapper;
			Action<InputAction.CallbackContext> value11 = wrapper34.m_MenusActionsCallbackInterface.OnSaveActionButton;
			wrapper33.m_Menus_SaveActionButton.performed -= value11;
			MenusActions menusActions18 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper35 = menusActions18.m_Wrapper;
			GameInput wrapper36 = menusActions18.m_Wrapper;
			Action<InputAction.CallbackContext> value12 = wrapper36.m_MenusActionsCallbackInterface.OnSaveActionButton;
			wrapper35.m_Menus_SaveActionButton.canceled -= value12;
			MenusActions menusActions19 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper37 = menusActions19.m_Wrapper;
			GameInput wrapper38 = menusActions19.m_Wrapper;
			Action<InputAction.CallbackContext> value13 = wrapper38.m_MenusActionsCallbackInterface.OnResetActionButton;
			wrapper37.m_Menus_ResetActionButton.started -= value13;
			MenusActions menusActions20 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper39 = menusActions20.m_Wrapper;
			GameInput wrapper40 = menusActions20.m_Wrapper;
			Action<InputAction.CallbackContext> value14 = wrapper40.m_MenusActionsCallbackInterface.OnResetActionButton;
			wrapper39.m_Menus_ResetActionButton.performed -= value14;
			MenusActions menusActions21 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper41 = menusActions21.m_Wrapper;
			GameInput wrapper42 = menusActions21.m_Wrapper;
			Action<InputAction.CallbackContext> value15 = wrapper42.m_MenusActionsCallbackInterface.OnResetActionButton;
			wrapper41.m_Menus_ResetActionButton.canceled -= value15;
			MenusActions menusActions22 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper43 = menusActions22.m_Wrapper;
			GameInput wrapper44 = menusActions22.m_Wrapper;
			Action<InputAction.CallbackContext> value16 = wrapper44.m_MenusActionsCallbackInterface.OnClick;
			wrapper43.m_Menus_Click.started -= value16;
			MenusActions menusActions23 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper45 = menusActions23.m_Wrapper;
			GameInput wrapper46 = menusActions23.m_Wrapper;
			Action<InputAction.CallbackContext> value17 = wrapper46.m_MenusActionsCallbackInterface.OnClick;
			wrapper45.m_Menus_Click.performed -= value17;
			MenusActions menusActions24 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper47 = menusActions24.m_Wrapper;
			GameInput wrapper48 = menusActions24.m_Wrapper;
			Action<InputAction.CallbackContext> value18 = wrapper48.m_MenusActionsCallbackInterface.OnClick;
			wrapper47.m_Menus_Click.canceled -= value18;
			MenusActions menusActions25 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper49 = menusActions25.m_Wrapper;
			GameInput wrapper50 = menusActions25.m_Wrapper;
			Action<InputAction.CallbackContext> value19 = wrapper50.m_MenusActionsCallbackInterface.OnPoint;
			wrapper49.m_Menus_Point.started -= value19;
			MenusActions menusActions26 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper51 = menusActions26.m_Wrapper;
			GameInput wrapper52 = menusActions26.m_Wrapper;
			Action<InputAction.CallbackContext> value20 = wrapper52.m_MenusActionsCallbackInterface.OnPoint;
			wrapper51.m_Menus_Point.performed -= value20;
			MenusActions menusActions27 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper53 = menusActions27.m_Wrapper;
			GameInput wrapper54 = menusActions27.m_Wrapper;
			Action<InputAction.CallbackContext> value21 = wrapper54.m_MenusActionsCallbackInterface.OnPoint;
			wrapper53.m_Menus_Point.canceled -= value21;
			MenusActions menusActions28 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper55 = menusActions28.m_Wrapper;
			GameInput wrapper56 = menusActions28.m_Wrapper;
			Action<InputAction.CallbackContext> value22 = wrapper56.m_MenusActionsCallbackInterface.OnRightClick;
			wrapper55.m_Menus_RightClick.started -= value22;
			MenusActions menusActions29 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper57 = menusActions29.m_Wrapper;
			GameInput wrapper58 = menusActions29.m_Wrapper;
			Action<InputAction.CallbackContext> value23 = wrapper58.m_MenusActionsCallbackInterface.OnRightClick;
			wrapper57.m_Menus_RightClick.performed -= value23;
			MenusActions menusActions30 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper59 = menusActions30.m_Wrapper;
			GameInput wrapper60 = menusActions30.m_Wrapper;
			Action<InputAction.CallbackContext> value24 = wrapper60.m_MenusActionsCallbackInterface.OnRightClick;
			wrapper59.m_Menus_RightClick.canceled -= value24;
			MenusActions menusActions31 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper61 = menusActions31.m_Wrapper;
			GameInput wrapper62 = menusActions31.m_Wrapper;
			Action<InputAction.CallbackContext> value25 = wrapper62.m_MenusActionsCallbackInterface.OnCloseInventory;
			wrapper61.m_Menus_CloseInventory.started -= value25;
			MenusActions menusActions32 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper63 = menusActions32.m_Wrapper;
			GameInput wrapper64 = menusActions32.m_Wrapper;
			Action<InputAction.CallbackContext> value26 = wrapper64.m_MenusActionsCallbackInterface.OnCloseInventory;
			wrapper63.m_Menus_CloseInventory.performed -= value26;
			MenusActions menusActions33 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper65 = menusActions33.m_Wrapper;
			GameInput wrapper66 = menusActions33.m_Wrapper;
			Action<InputAction.CallbackContext> value27 = wrapper66.m_MenusActionsCallbackInterface.OnCloseInventory;
			wrapper65.m_Menus_CloseInventory.canceled -= value27;
			goto IL-1eb1;
			IL-0227:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0236;
			IL-0236:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1025 @ rax_v245+8]");
			((Delegate)action8).method = (((Delegate)action8).method_ptr = (IntPtr)0);
			((Delegate)action8).m_target = menusActionsCallbackInterface8;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray6 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_MoveSelection2 + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray6)->Remove(action8);
			MenusActions menusActions34 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper67 = menusActions34.m_Wrapper;
			InputAction menus_MoveSelection3 = wrapper67.m_Menus_MoveSelection;
			GameInput wrapper68 = menusActions34.m_Wrapper;
			IMenusActions menusActionsCallbackInterface11 = wrapper68.m_MenusActionsCallbackInterface;
			Action<InputAction.CallbackContext> action11 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num43 = (nint)menusActionsCallbackInterface11;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1204 @ r10_v3 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num44 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1204 @ r10_v3 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0355;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1204 @ r10_v3 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj17 = 0;
			int num45 = 0;
			while (true)
			{
				ushort num46 = (ushort)num45;
				int num47 = num46 + num46;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1232 @ rdx_v325+v1252 @ rcx_v458 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num45++;
				if ((uint)num45 >= (uint)num44)
				{
					goto IL-0355;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1232 @ rdx_v325+8+v1252 @ rcx_v458 (System.Int32)*8]");
			int num48 = (int)((nint)0 << 4);
			int num49 = num48 + 312;
			object obj18 = num49 + num43;
			goto IL-0364;
			IL-0ba6:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3360 @ rax_v301+8]");
			Action<InputAction.CallbackContext> action12;
			((Delegate)action12).method = (((Delegate)action12).method_ptr = (IntPtr)0);
			IMenusActions menusActionsCallbackInterface12;
			((Delegate)action12).m_target = menusActionsCallbackInterface12;
			InputAction menus_Confirm3;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray7 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_Confirm3 + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray7)->Remove(action12);
			MenusActions menusActions35 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper69 = menusActions35.m_Wrapper;
			menus_Confirm = wrapper69.m_Menus_Confirm;
			GameInput wrapper70 = menusActions35.m_Wrapper;
			menusActionsCallbackInterface2 = wrapper70.m_MenusActionsCallbackInterface;
			action2 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num50 = (nint)menusActionsCallbackInterface2;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3546 @ r10_v11 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num51 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3546 @ r10_v11 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0cc5;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3546 @ r10_v11 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj19 = 0;
			int num52 = 0;
			while (true)
			{
				ushort num53 = (ushort)num52;
				int num54 = num53 + num53;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3574 @ rdx_v301+v3590 @ rcx_v410 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num52++;
				if ((uint)num52 >= (uint)num51)
				{
					goto IL-0cc5;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3574 @ rdx_v301+8+v3590 @ rcx_v410 (System.Int32)*8]");
			object obj20 = (nint)0 + (nint)3;
			int num55 = obj20 << 4;
			int num56 = num55 + 312;
			object obj21 = num56 + num50;
			goto IL-0cd4;
			IL-0e02:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3864 @ rax_v315+8]");
			((Delegate)action3).method = (((Delegate)action3).method_ptr = (IntPtr)0);
			((Delegate)action3).m_target = menusActionsCallbackInterface3;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray8 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_Confirm2 + 224);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray8)->Remove(action3);
			MenusActions menusActions36 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper71 = menusActions36.m_Wrapper;
			menus_Cancel = wrapper71.m_Menus_Cancel;
			GameInput wrapper72 = menusActions36.m_Wrapper;
			menusActionsCallbackInterface6 = wrapper72.m_MenusActionsCallbackInterface;
			action6 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num57 = (nint)menusActionsCallbackInterface6;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4050 @ r10_v13 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num58 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4050 @ r10_v13 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0f21;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4050 @ r10_v13 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj22 = 0;
			int num59 = 0;
			while (true)
			{
				ushort num60 = (ushort)num59;
				int num61 = num60 + num60;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4078 @ rdx_v295+v4094 @ rcx_v398 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num59++;
				if ((uint)num59 >= (uint)num58)
				{
					goto IL-0f21;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4078 @ rdx_v295+8+v4094 @ rcx_v398 (System.Int32)*8]");
			object obj23 = (nint)0 + (nint)4;
			int num62 = obj23 << 4;
			int num63 = num62 + 312;
			object obj24 = num63 + num57;
			goto IL-0f30;
			IL-1eb1:
			GameInput wrapper73 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			wrapper73.m_MenusActionsCallbackInterface = instance;
			if (instance != null)
			{
				GameInput wrapper74 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value28 = instance.OnMoveSelection;
				wrapper74.m_Menus_MoveSelection.started += value28;
				GameInput wrapper75 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value29 = instance.OnMoveSelection;
				wrapper75.m_Menus_MoveSelection.performed += value29;
				GameInput wrapper76 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value30 = instance.OnMoveSelection;
				wrapper76.m_Menus_MoveSelection.canceled += value30;
				GameInput wrapper77 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value31 = instance.OnNavigate;
				wrapper77.m_Menus_Navigate.started += value31;
				GameInput wrapper78 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value32 = instance.OnNavigate;
				wrapper78.m_Menus_Navigate.performed += value32;
				GameInput wrapper79 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value33 = instance.OnNavigate;
				wrapper79.m_Menus_Navigate.canceled += value33;
				GameInput wrapper80 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value34 = instance.OnSubmit;
				wrapper80.m_Menus_Submit.started += value34;
				GameInput wrapper81 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value35 = instance.OnSubmit;
				wrapper81.m_Menus_Submit.performed += value35;
				GameInput wrapper82 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value36 = instance.OnSubmit;
				wrapper82.m_Menus_Submit.canceled += value36;
				GameInput wrapper83 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value37 = instance.OnConfirm;
				wrapper83.m_Menus_Confirm.started += value37;
				GameInput wrapper84 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value38 = instance.OnConfirm;
				wrapper84.m_Menus_Confirm.performed += value38;
				GameInput wrapper85 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value39 = instance.OnConfirm;
				wrapper85.m_Menus_Confirm.canceled += value39;
				GameInput wrapper86 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value40 = instance.OnCancel;
				wrapper86.m_Menus_Cancel.started += value40;
				GameInput wrapper87 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value41 = instance.OnCancel;
				wrapper87.m_Menus_Cancel.performed += value41;
				GameInput wrapper88 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value42 = instance.OnCancel;
				wrapper88.m_Menus_Cancel.canceled += value42;
				GameInput wrapper89 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value43 = instance.OnMouseMove;
				wrapper89.m_Menus_MouseMove.started += value43;
				GameInput wrapper90 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value44 = instance.OnMouseMove;
				wrapper90.m_Menus_MouseMove.performed += value44;
				GameInput wrapper91 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value45 = instance.OnMouseMove;
				wrapper91.m_Menus_MouseMove.canceled += value45;
				GameInput wrapper92 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value46 = instance.OnUnpause;
				wrapper92.m_Menus_Unpause.started += value46;
				GameInput wrapper93 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value47 = instance.OnUnpause;
				wrapper93.m_Menus_Unpause.performed += value47;
				GameInput wrapper94 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value48 = instance.OnUnpause;
				wrapper94.m_Menus_Unpause.canceled += value48;
				GameInput wrapper95 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value49 = instance.OnChangeTab;
				wrapper95.m_Menus_ChangeTab.started += value49;
				GameInput wrapper96 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value50 = instance.OnChangeTab;
				wrapper96.m_Menus_ChangeTab.performed += value50;
				GameInput wrapper97 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value51 = instance.OnChangeTab;
				wrapper97.m_Menus_ChangeTab.canceled += value51;
				GameInput wrapper98 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value52 = instance.OnInventoryActionButton;
				wrapper98.m_Menus_InventoryActionButton.started += value52;
				GameInput wrapper99 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value53 = instance.OnInventoryActionButton;
				wrapper99.m_Menus_InventoryActionButton.performed += value53;
				GameInput wrapper100 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value54 = instance.OnInventoryActionButton;
				wrapper100.m_Menus_InventoryActionButton.canceled += value54;
				GameInput wrapper101 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value55 = instance.OnSaveActionButton;
				wrapper101.m_Menus_SaveActionButton.started += value55;
				GameInput wrapper102 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value56 = instance.OnSaveActionButton;
				wrapper102.m_Menus_SaveActionButton.performed += value56;
				GameInput wrapper103 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value57 = instance.OnSaveActionButton;
				wrapper103.m_Menus_SaveActionButton.canceled += value57;
				GameInput wrapper104 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value58 = instance.OnResetActionButton;
				wrapper104.m_Menus_ResetActionButton.started += value58;
				GameInput wrapper105 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value59 = instance.OnResetActionButton;
				wrapper105.m_Menus_ResetActionButton.performed += value59;
				GameInput wrapper106 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value60 = instance.OnResetActionButton;
				wrapper106.m_Menus_ResetActionButton.canceled += value60;
				GameInput wrapper107 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value61 = instance.OnClick;
				wrapper107.m_Menus_Click.started += value61;
				GameInput wrapper108 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value62 = instance.OnClick;
				wrapper108.m_Menus_Click.performed += value62;
				GameInput wrapper109 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value63 = instance.OnClick;
				wrapper109.m_Menus_Click.canceled += value63;
				GameInput wrapper110 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value64 = instance.OnPoint;
				wrapper110.m_Menus_Point.started += value64;
				GameInput wrapper111 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value65 = instance.OnPoint;
				wrapper111.m_Menus_Point.performed += value65;
				GameInput wrapper112 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value66 = instance.OnPoint;
				wrapper112.m_Menus_Point.canceled += value66;
				GameInput wrapper113 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value67 = instance.OnRightClick;
				wrapper113.m_Menus_RightClick.started += value67;
				GameInput wrapper114 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value68 = instance.OnRightClick;
				wrapper114.m_Menus_RightClick.performed += value68;
				GameInput wrapper115 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value69 = instance.OnRightClick;
				wrapper115.m_Menus_RightClick.canceled += value69;
				GameInput wrapper116 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value70 = instance.OnCloseInventory;
				wrapper116.m_Menus_CloseInventory.started += value70;
				GameInput wrapper117 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value71 = instance.OnCloseInventory;
				wrapper117.m_Menus_CloseInventory.performed += value71;
				GameInput wrapper118 = ((MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				Action<InputAction.CallbackContext> value72 = instance.OnCloseInventory;
				wrapper118.m_Menus_CloseInventory.canceled += value72;
			}
			return;
			IL-12ab:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-12ba;
			IL-0355:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0364;
			IL-0364:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1272 @ rax_v252+8]");
			((Delegate)action11).method = (((Delegate)action11).method_ptr = (IntPtr)0);
			((Delegate)action11).m_target = menusActionsCallbackInterface11;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray9 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_MoveSelection3 + 224);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray9)->Remove(action11);
			MenusActions menusActions37 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper119 = menusActions37.m_Wrapper;
			InputAction menus_Navigate = wrapper119.m_Menus_Navigate;
			GameInput wrapper120 = menusActions37.m_Wrapper;
			IMenusActions menusActionsCallbackInterface13 = wrapper120.m_MenusActionsCallbackInterface;
			Action<InputAction.CallbackContext> action13 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num64 = (nint)menusActionsCallbackInterface13;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1457 @ r10_v4 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num65 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1457 @ r10_v4 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0483;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1457 @ r10_v4 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj25 = 0;
			int num66 = 0;
			while (true)
			{
				ushort num67 = (ushort)num66;
				int num68 = num67 + num67;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1478 @ rdx_v322+v1495 @ rcx_v452 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num66++;
				if ((uint)num66 >= (uint)num65)
				{
					goto IL-0483;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1478 @ rdx_v322+8+v1495 @ rcx_v452 (System.Int32)*8]");
			object obj26 = (nint)0 + (nint)1;
			int num69 = obj26 << 4;
			int num70 = num69 + 312;
			object obj27 = num70 + num64;
			goto IL-0492;
			IL-093b:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-094a;
			IL-094a:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2856 @ rax_v287+8]");
			((Delegate)action10).method = (((Delegate)action10).method_ptr = (IntPtr)0);
			((Delegate)action10).m_target = menusActionsCallbackInterface10;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray10 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_Submit2 + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray10)->Remove(action10);
			MenusActions menusActions38 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper121 = menusActions38.m_Wrapper;
			InputAction menus_Submit3 = wrapper121.m_Menus_Submit;
			GameInput wrapper122 = menusActions38.m_Wrapper;
			IMenusActions menusActionsCallbackInterface14 = wrapper122.m_MenusActionsCallbackInterface;
			Action<InputAction.CallbackContext> action14 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num71 = (nint)menusActionsCallbackInterface14;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3042 @ r10_v9 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num72 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3042 @ r10_v9 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0a69;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3042 @ r10_v9 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj28 = 0;
			int num73 = 0;
			while (true)
			{
				ushort num74 = (ushort)num73;
				int num75 = num74 + num74;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3070 @ rdx_v307+v3086 @ rcx_v422 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num73++;
				if ((uint)num73 >= (uint)num72)
				{
					goto IL-0a69;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3070 @ rdx_v307+8+v3086 @ rcx_v422 (System.Int32)*8]");
			object obj29 = (nint)0 + (nint)2;
			int num76 = obj29 << 4;
			int num77 = num76 + 312;
			object obj30 = num77 + num71;
			goto IL-0a78;
			IL-104f:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-105e;
			IL-12ba:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4872 @ rax_v343+8]");
			Action<InputAction.CallbackContext> action15;
			((Delegate)action15).method = (((Delegate)action15).method_ptr = (IntPtr)0);
			IMenusActions menusActionsCallbackInterface15;
			((Delegate)action15).m_target = menusActionsCallbackInterface15;
			InputAction menus_MouseMove3;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray11 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_MouseMove3 + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray11)->Remove(action15);
			MenusActions menusActions39 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper123 = menusActions39.m_Wrapper;
			menus_MouseMove = wrapper123.m_Menus_MouseMove;
			GameInput wrapper124 = menusActions39.m_Wrapper;
			menusActionsCallbackInterface4 = wrapper124.m_MenusActionsCallbackInterface;
			action4 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num78 = (nint)menusActionsCallbackInterface4;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5058 @ r10_v17 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num79 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5058 @ r10_v17 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-13d9;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5058 @ r10_v17 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj31 = 0;
			int num80 = 0;
			while (true)
			{
				ushort num81 = (ushort)num80;
				int num82 = num81 + num81;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5087 @ rdx_v283+v5103 @ rcx_v374 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num80++;
				if ((uint)num80 >= (uint)num79)
				{
					goto IL-13d9;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v5087 @ rdx_v283+8+v5103 @ rcx_v374 (System.Int32)*8]");
			object obj32 = (nint)0 + (nint)5;
			int num83 = obj32 << 4;
			int num84 = num83 + 312;
			object obj33 = num84 + num78;
			goto IL-13e8;
			IL-0483:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0492;
			IL-0492:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1515 @ rax_v259+8]");
			((Delegate)action13).method = (((Delegate)action13).method_ptr = (IntPtr)0);
			((Delegate)action13).m_target = menusActionsCallbackInterface13;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray12 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_Navigate + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray12)->Remove(action13);
			MenusActions menusActions40 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper125 = menusActions40.m_Wrapper;
			InputAction menus_Navigate2 = wrapper125.m_Menus_Navigate;
			GameInput wrapper126 = menusActions40.m_Wrapper;
			IMenusActions menusActionsCallbackInterface16 = wrapper126.m_MenusActionsCallbackInterface;
			Action<InputAction.CallbackContext> action16 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num85 = (nint)menusActionsCallbackInterface16;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1700 @ r10_v5 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num86 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1700 @ r10_v5 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-05b1;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1700 @ r10_v5 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj34 = 0;
			int num87 = 0;
			while (true)
			{
				ushort num88 = (ushort)num87;
				int num89 = num88 + num88;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1728 @ rdx_v319+v1744 @ rcx_v446 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num87++;
				if ((uint)num87 >= (uint)num86)
				{
					goto IL-05b1;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1728 @ rdx_v319+8+v1744 @ rcx_v446 (System.Int32)*8]");
			object obj35 = (nint)0 + (nint)1;
			int num90 = obj35 << 4;
			int num91 = num90 + 312;
			object obj36 = num91 + num85;
			goto IL-05c0;
			IL-118c:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4618 @ rax_v336+8]");
			Action<InputAction.CallbackContext> action17;
			((Delegate)action17).method = (((Delegate)action17).method_ptr = (IntPtr)0);
			IMenusActions menusActionsCallbackInterface17;
			((Delegate)action17).m_target = menusActionsCallbackInterface17;
			InputAction menus_Cancel3;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray13 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_Cancel3 + 224);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray13)->Remove(action17);
			MenusActions menusActions41 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper127 = menusActions41.m_Wrapper;
			menus_MouseMove3 = wrapper127.m_Menus_MouseMove;
			GameInput wrapper128 = menusActions41.m_Wrapper;
			menusActionsCallbackInterface15 = wrapper128.m_MenusActionsCallbackInterface;
			action15 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num92 = (nint)menusActionsCallbackInterface15;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4814 @ r10_v16 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num93 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4814 @ r10_v16 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-12ab;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4814 @ r10_v16 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj37 = 0;
			int num94 = 0;
			while (true)
			{
				ushort num95 = (ushort)num94;
				int num96 = num95 + num95;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4835 @ rdx_v286+v4852 @ rcx_v380 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num94++;
				if ((uint)num94 >= (uint)num93)
				{
					goto IL-12ab;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4835 @ rdx_v286+8+v4852 @ rcx_v380 (System.Int32)*8]");
			object obj38 = (nint)0 + (nint)5;
			int num97 = obj38 << 4;
			int num98 = num97 + 312;
			object obj39 = num98 + num92;
			goto IL-12ba;
			IL-117d:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-118c;
			IL-13d9:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-13e8;
			IL-0f21:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0f30;
			IL-05b1:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-05c0;
			IL-05c0:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1764 @ rax_v266+8]");
			((Delegate)action16).method = (((Delegate)action16).method_ptr = (IntPtr)0);
			((Delegate)action16).m_target = menusActionsCallbackInterface16;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray14 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_Navigate2 + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray14)->Remove(action16);
			MenusActions menusActions42 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper129 = menusActions42.m_Wrapper;
			InputAction menus_Navigate3 = wrapper129.m_Menus_Navigate;
			GameInput wrapper130 = menusActions42.m_Wrapper;
			IMenusActions menusActionsCallbackInterface18 = wrapper130.m_MenusActionsCallbackInterface;
			Action<InputAction.CallbackContext> action18 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num99 = (nint)menusActionsCallbackInterface18;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1959 @ r10_v6 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num100 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1959 @ r10_v6 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-06df;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1959 @ r10_v6 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj40 = 0;
			int num101 = 0;
			while (true)
			{
				ushort num102 = (ushort)num101;
				int num103 = num102 + num102;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1980 @ rdx_v316+v1997 @ rcx_v440 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num101++;
				if ((uint)num101 >= (uint)num100)
				{
					goto IL-06df;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1980 @ rdx_v316+8+v1997 @ rcx_v440 (System.Int32)*8]");
			object obj41 = (nint)0 + (nint)1;
			int num104 = obj41 << 4;
			int num105 = num104 + 312;
			object obj42 = num105 + num99;
			goto IL-06ee;
			IL-0a69:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0a78;
			IL-0a78:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3106 @ rax_v294+8]");
			((Delegate)action14).method = (((Delegate)action14).method_ptr = (IntPtr)0);
			((Delegate)action14).m_target = menusActionsCallbackInterface14;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray15 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_Submit3 + 224);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray15)->Remove(action14);
			MenusActions menusActions43 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper131 = menusActions43.m_Wrapper;
			menus_Confirm3 = wrapper131.m_Menus_Confirm;
			GameInput wrapper132 = menusActions43.m_Wrapper;
			menusActionsCallbackInterface12 = wrapper132.m_MenusActionsCallbackInterface;
			action12 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num106 = (nint)menusActionsCallbackInterface12;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3302 @ r10_v10 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num107 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3302 @ r10_v10 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0b97;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3302 @ r10_v10 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj43 = 0;
			int num108 = 0;
			while (true)
			{
				ushort num109 = (ushort)num108;
				int num110 = num109 + num109;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3323 @ rdx_v304+v3340 @ rcx_v416 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num108++;
				if ((uint)num108 >= (uint)num107)
				{
					goto IL-0b97;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v3323 @ rdx_v304+8+v3340 @ rcx_v416 (System.Int32)*8]");
			object obj44 = (nint)0 + (nint)3;
			int num111 = obj44 << 4;
			int num112 = num111 + 312;
			object obj45 = num112 + num106;
			goto IL-0ba6;
			IL-0cc5:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0cd4;
			IL-105e:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4368 @ rax_v329+8]");
			((Delegate)action7).method = (((Delegate)action7).method_ptr = (IntPtr)0);
			((Delegate)action7).m_target = menusActionsCallbackInterface7;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray16 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_Cancel2 + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray16)->Remove(action7);
			MenusActions menusActions44 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper133 = menusActions44.m_Wrapper;
			menus_Cancel3 = wrapper133.m_Menus_Cancel;
			GameInput wrapper134 = menusActions44.m_Wrapper;
			menusActionsCallbackInterface17 = wrapper134.m_MenusActionsCallbackInterface;
			action17 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num113 = (nint)menusActionsCallbackInterface17;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4554 @ r10_v15 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num114 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4554 @ r10_v15 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-117d;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4554 @ r10_v15 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj46 = 0;
			int num115 = 0;
			while (true)
			{
				ushort num116 = (ushort)num115;
				int num117 = num116 + num116;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4582 @ rdx_v289+v4598 @ rcx_v386 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num115++;
				if ((uint)num115 >= (uint)num114)
				{
					goto IL-117d;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v4582 @ rdx_v289+8+v4598 @ rcx_v386 (System.Int32)*8]");
			object obj47 = (nint)0 + (nint)4;
			int num118 = obj47 << 4;
			int num119 = num118 + 312;
			object obj48 = num119 + num113;
			goto IL-118c;
			IL-06df:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-06ee;
			IL-06ee:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2017 @ rax_v273+8]");
			((Delegate)action18).method = (((Delegate)action18).method_ptr = (IntPtr)0);
			((Delegate)action18).m_target = menusActionsCallbackInterface18;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray17 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(menus_Navigate3 + 224);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray17)->Remove(action18);
			MenusActions menusActions45 = (MenusActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper135 = menusActions45.m_Wrapper;
			menus_Submit = wrapper135.m_Menus_Submit;
			GameInput wrapper136 = menusActions45.m_Wrapper;
			menusActionsCallbackInterface9 = wrapper136.m_MenusActionsCallbackInterface;
			action9 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num120 = (nint)menusActionsCallbackInterface9;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2207 @ r10_v7 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			int num121 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2207 @ r10_v7 (Il2CppClass<GameInput+IMenusActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-080d;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2207 @ r10_v7 (Il2CppClass<GameInput+IMenusActions>)+B0]");
			object obj49 = 0;
			int num122 = 0;
			while (true)
			{
				ushort num123 = (ushort)num122;
				int num124 = num123 + num123;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2235 @ rdx_v313+v2582 @ rcx_v434 (System.Int32)*8]");
				if (0 == (nint)typeof(IMenusActions))
				{
					break;
				}
				num122++;
				if ((uint)num122 >= (uint)num121)
				{
					goto IL-080d;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2235 @ rdx_v313+8+v2582 @ rcx_v434 (System.Int32)*8]");
			object obj50 = (nint)0 + (nint)2;
			int num125 = obj50 << 4;
			int num126 = num125 + 312;
			object obj51 = num126 + num120;
			goto IL-081c;
		}
	}

	public struct DialoguesActions
	{
		private GameInput m_Wrapper;

		public unsafe_Disabled InputAction MoveSelection
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Dialogues_MoveSelection;
			}
		}

		public unsafe_Disabled InputAction AdvanceDialogue
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Dialogues_AdvanceDialogue;
			}
		}

		public unsafe_Disabled bool enabled
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				InputActionMap dialogues = wrapper.m_Dialogues;
				return dialogues.m_EnabledActionsCount > 0;
			}
		}

		public DialoguesActions(GameInput wrapper)
		{
		}

		public unsafe_Disabled InputActionMap Get()
		{
			// IL-0005: Expected VT, but got Ref
			GameInput wrapper = ((DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			return wrapper.m_Dialogues;
		}

		public unsafe_Disabled void Enable()
		{
			// IL-0006: Expected VT, but got Ref
			GameInput wrapper = ((DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			InputActionMap dialogues = wrapper.m_Dialogues;
			InputAction[] actions = dialogues.m_Actions;
			if (dialogues.m_Actions != null && dialogues.m_EnabledActionsCount != actions.Length)
			{
				if (dialogues.m_State == null || dialogues.m_NeedToResolveBindings)
				{
					dialogues.ResolveBindings();
				}
				dialogues.m_State.EnableAllActions(dialogues);
			}
		}

		public unsafe_Disabled void Disable()
		{
			// IL-0005: Expected VT, but got Ref
			GameInput wrapper = ((DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			InputActionMap dialogues = wrapper.m_Dialogues;
			if (dialogues.m_EnabledActionsCount > 0)
			{
				dialogues.m_State.DisableAllActions(dialogues);
			}
		}

		public static implicit operator InputActionMap(DialoguesActions set)
		{
			GameInput wrapper = set.m_Wrapper;
			return wrapper.m_Dialogues;
		}

		public unsafe_Disabled void SetCallbacks(IDialoguesActions instance)
		{
			// IL-10bc: Expected VT, but got Ref
			// IL-0739: Expected VT, but got Ref
			// IL-0079: Expected I, but got Obj
			// IL-00c1: Expected Obj, but got I
			// IL-077b: Expected VT, but got Ref
			// IL-07ba: Expected I, but got Obj
			// IL-0e0c: Expected Obj, but got I
			// IL-110e: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-1113: Expected VT, but got Unknown
			// IL-1120: Expected Ref, but got VT
			// IL-1125: Expected VT, but got Ref
			// IL-0802: Expected Obj, but got I
			// IL-01a7: Expected I, but got Obj
			// IL-0f7a: Expected Obj, but got I
			// IL-1367: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-136c: Expected VT, but got Unknown
			// IL-1379: Expected Ref, but got VT
			// IL-1382: Expected VT, but got Ref
			// IL-01ef: Expected Obj, but got I
			// IL-08c9: Expected I, but got Obj
			// IL-0e42: Expected Obj, but got I
			// IL-0911: Expected Obj, but got I
			// IL-1173: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-1178: Expected VT, but got Unknown
			// IL-1185: Expected Ref, but got VT
			// IL-118a: Expected VT, but got Ref
			// IL-0fb0: Expected Obj, but got I
			// IL-02d5: Expected I, but got Obj
			// IL-13d0: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-13d5: Expected VT, but got Unknown
			// IL-13e2: Expected Ref, but got VT
			// IL-13eb: Expected VT, but got Ref
			// IL-09d8: Expected I, but got Obj
			// IL-031d: Expected Obj, but got I
			// IL-0a20: Expected Obj, but got I
			// IL-0e78: Expected Obj, but got I
			// IL-11d8: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-11dd: Expected VT, but got Unknown
			// IL-11ea: Expected Ref, but got VT
			// IL-11ef: Expected VT, but got Ref
			// IL-0fe6: Expected Obj, but got I
			// IL-1439: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-143e: Expected VT, but got Unknown
			// IL-144b: Expected Ref, but got VT
			// IL-1454: Expected VT, but got Ref
			// IL-0403: Expected I, but got Obj
			// IL-0ae7: Expected I, but got Obj
			// IL-044b: Expected Obj, but got I
			// IL-0b2f: Expected Obj, but got I
			// IL-0e93: Expected Obj, but got I
			// IL-0ea1: Expected I4, but got Obj
			// IL-0ebc: Expected Obj, but got I
			// IL-1001: Expected Obj, but got I
			// IL-100f: Expected I4, but got Obj
			// IL-102a: Expected Obj, but got I
			// IL-123d: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-1242: Expected VT, but got Unknown
			// IL-124f: Expected Ref, but got VT
			// IL-1254: Expected VT, but got Ref
			// IL-14a2: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-14a7: Expected VT, but got Unknown
			// IL-14b4: Expected Ref, but got VT
			// IL-14bd: Expected VT, but got Ref
			// IL-0bf6: Expected I, but got Obj
			// IL-0531: Expected I, but got Obj
			// IL-0c3e: Expected Obj, but got I
			// IL-0579: Expected Obj, but got I
			// IL-1045: Expected Obj, but got I
			// IL-1053: Expected I4, but got Obj
			// IL-106e: Expected Obj, but got I
			// IL-0ed7: Expected Obj, but got I
			// IL-0ee5: Expected I4, but got Obj
			// IL-0f00: Expected Obj, but got I
			// IL-150b: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-1510: Expected VT, but got Unknown
			// IL-151d: Expected Ref, but got VT
			// IL-1526: Expected VT, but got Ref
			// IL-12a2: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-12a7: Expected VT, but got Unknown
			// IL-12b4: Expected Ref, but got VT
			// IL-12b9: Expected VT, but got Ref
			// IL-0d05: Expected I, but got Obj
			// IL-065f: Expected I, but got Obj
			// IL-0d4d: Expected Obj, but got I
			// IL-06a7: Expected Obj, but got I
			// IL-1089: Expected Obj, but got I
			// IL-1097: Expected I4, but got Obj
			// IL-10b2: Expected Obj, but got I
			// IL-1574: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-1579: Expected VT, but got Unknown
			// IL-1586: Expected Ref, but got VT
			// IL-0f1b: Expected Obj, but got I
			// IL-0f29: Expected I4, but got Obj
			// IL-0f44: Expected Obj, but got I
			// IL-1307: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-130c: Expected VT, but got Unknown
			// IL-1319: Expected Ref, but got VT
			DialoguesActions dialoguesActions = (DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper = dialoguesActions.m_Wrapper;
			IDialoguesActions dialoguesActionsCallbackInterface = wrapper.m_DialoguesActionsCallbackInterface;
			InputAction dialogues_MoveSelection;
			Action<InputAction.CallbackContext> action;
			if (wrapper.m_DialoguesActionsCallbackInterface != null)
			{
				GameInput wrapper2 = dialoguesActions.m_Wrapper;
				dialogues_MoveSelection = wrapper2.m_Dialogues_MoveSelection;
				action = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
				nint num = (nint)dialoguesActionsCallbackInterface;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v234 @ r11_v4 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
				int num2 = 0;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v234 @ r11_v4 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
				if ((nuint)0u >= (nuint)0u)
				{
					goto IL-00f9;
				}
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v234 @ r11_v4 (Il2CppClass<GameInput+IDialoguesActions>)+B0]");
				object obj = 0;
				int num3 = 0;
				while (true)
				{
					ushort num4 = (ushort)num3;
					int num5 = num4 + num4;
					Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v273 @ r8_v90+v326 @ rdx_v93 (System.Int32)*8]");
					if (0 == (nint)typeof(IDialoguesActions))
					{
						break;
					}
					num3++;
					if ((uint)num3 >= (uint)num2)
					{
						goto IL-00f9;
					}
				}
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v273 @ r8_v90+8+v326 @ rdx_v93 (System.Int32)*8]");
				int num6 = (int)((nint)0 << 4);
				int num7 = num6 + 312;
				object obj2 = num7 + num;
				goto IL-0108;
			}
			goto IL-0734;
			IL-0849:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v573 @ rax_v7+8]");
			Action<InputAction.CallbackContext> action2;
			((Delegate)action2).method = (((Delegate)action2).method_ptr = (IntPtr)0);
			((Delegate)action2).m_target = instance;
			InputAction dialogues_MoveSelection2;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(dialogues_MoveSelection2 + 200);
			int num8 = ((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray)->Append(action2);
			GameInput wrapper3 = ((DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			InputAction dialogues_MoveSelection3 = wrapper3.m_Dialogues_MoveSelection;
			Action<InputAction.CallbackContext> action3 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num9 = (nint)instance;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v874 @ r11_v2 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			int num10 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v874 @ r11_v2 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0949;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v874 @ r11_v2 (Il2CppClass<GameInput+IDialoguesActions>)+B0]");
			object obj3 = 0;
			int num11 = 0;
			while (true)
			{
				ushort num12 = (ushort)num11;
				int num13 = num12 + num12;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v920 @ r8_v42+v939 @ rdx_v43 (System.Int32)*8]");
				if (0 == (nint)typeof(IDialoguesActions))
				{
					break;
				}
				num11++;
				if ((uint)num11 >= (uint)num10)
				{
					goto IL-0949;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v920 @ r8_v42+8+v939 @ rdx_v43 (System.Int32)*8]");
			int num14 = (int)((nint)0 << 4);
			int num15 = num14 + 312;
			object obj4 = num15 + num9;
			goto IL-0958;
			IL-0b67:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0b76;
			IL-0949:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0958;
			IL-0c76:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0c85;
			IL-0b76:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1724 @ rax_v28+8]");
			Action<InputAction.CallbackContext> action4;
			((Delegate)action4).method = (((Delegate)action4).method_ptr = (IntPtr)0);
			((Delegate)action4).m_target = instance;
			InputAction dialogues_AdvanceDialogue;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray2 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(dialogues_AdvanceDialogue + 200);
			int num16 = ((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray2)->Append(action4);
			GameInput wrapper4 = ((DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			InputAction dialogues_AdvanceDialogue2 = wrapper4.m_Dialogues_AdvanceDialogue;
			Action<InputAction.CallbackContext> action5 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num17 = (nint)instance;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1949 @ r10_v5 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			int num18 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1949 @ r10_v5 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0c76;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1949 @ r10_v5 (Il2CppClass<GameInput+IDialoguesActions>)+B0]");
			object obj5 = 0;
			int num19 = 0;
			while (true)
			{
				ushort num20 = (ushort)num19;
				int num21 = num20 + num20;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1976 @ rdx_v29+v1978 @ rax_v74 (System.Int32)*8]");
				if (0 == (nint)typeof(IDialoguesActions))
				{
					break;
				}
				num19++;
				if ((uint)num19 >= (uint)num18)
				{
					goto IL-0c76;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1976 @ rdx_v29+8+v1978 @ rax_v74 (System.Int32)*8]");
			object obj6 = (nint)0 + (nint)1;
			int num22 = obj6 << 4;
			int num23 = num22 + 312;
			object obj7 = num23 + num17;
			goto IL-0c85;
			IL-00f9:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0108;
			IL-0108:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v346 @ rax_v140+8]");
			((Delegate)action).method = (((Delegate)action).method_ptr = (IntPtr)0);
			((Delegate)action).m_target = dialoguesActionsCallbackInterface;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray3 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(dialogues_MoveSelection + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray3)->Remove(action);
			DialoguesActions dialoguesActions2 = (DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper5 = dialoguesActions2.m_Wrapper;
			InputAction dialogues_MoveSelection4 = wrapper5.m_Dialogues_MoveSelection;
			GameInput wrapper6 = dialoguesActions2.m_Wrapper;
			IDialoguesActions dialoguesActionsCallbackInterface2 = wrapper6.m_DialoguesActionsCallbackInterface;
			Action<InputAction.CallbackContext> action6 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num24 = (nint)dialoguesActionsCallbackInterface2;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v707 @ r10_v8 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			int num25 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v707 @ r10_v8 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0227;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v707 @ r10_v8 (Il2CppClass<GameInput+IDialoguesActions>)+B0]");
			object obj8 = 0;
			int num26 = 0;
			while (true)
			{
				ushort num27 = (ushort)num26;
				int num28 = num27 + num27;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v731 @ rdx_v88+v757 @ rcx_v121 (System.Int32)*8]");
				if (0 == (nint)typeof(IDialoguesActions))
				{
					break;
				}
				num26++;
				if ((uint)num26 >= (uint)num25)
				{
					goto IL-0227;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v731 @ rdx_v88+8+v757 @ rcx_v121 (System.Int32)*8]");
			int num29 = (int)((nint)0 << 4);
			int num30 = num29 + 312;
			object obj9 = num30 + num24;
			goto IL-0236;
			IL-05b1:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-05c0;
			IL-05c0:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2007 @ rax_v168+8]");
			Action<InputAction.CallbackContext> action7;
			((Delegate)action7).method = (((Delegate)action7).method_ptr = (IntPtr)0);
			IDialoguesActions dialoguesActionsCallbackInterface3;
			((Delegate)action7).m_target = dialoguesActionsCallbackInterface3;
			InputAction dialogues_AdvanceDialogue3;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray4 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(dialogues_AdvanceDialogue3 + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray4)->Remove(action7);
			DialoguesActions dialoguesActions3 = (DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper7 = dialoguesActions3.m_Wrapper;
			InputAction dialogues_AdvanceDialogue4 = wrapper7.m_Dialogues_AdvanceDialogue;
			GameInput wrapper8 = dialoguesActions3.m_Wrapper;
			IDialoguesActions dialoguesActionsCallbackInterface4 = wrapper8.m_DialoguesActionsCallbackInterface;
			Action<InputAction.CallbackContext> action8 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num31 = (nint)dialoguesActionsCallbackInterface4;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2361 @ r10_v12 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			int num32 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2361 @ r10_v12 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-06df;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2361 @ r10_v12 (Il2CppClass<GameInput+IDialoguesActions>)+B0]");
			object obj10 = 0;
			int num33 = 0;
			while (true)
			{
				ushort num34 = (ushort)num33;
				int num35 = num34 + num34;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2388 @ r8_v72+v2437 @ rcx_v97 (System.Int32)*8]");
				if (0 == (nint)typeof(IDialoguesActions))
				{
					break;
				}
				num33++;
				if ((uint)num33 >= (uint)num32)
				{
					goto IL-06df;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2388 @ r8_v72+8+v2437 @ rcx_v97 (System.Int32)*8]");
			object obj11 = (nint)0 + (nint)1;
			int num36 = obj11 << 4;
			int num37 = num36 + 312;
			object obj12 = num37 + num31;
			goto IL-06ee;
			IL-0958:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v959 @ rax_v14+8]");
			((Delegate)action3).method = (((Delegate)action3).method_ptr = (IntPtr)0);
			((Delegate)action3).m_target = instance;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray5 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(dialogues_MoveSelection3 + 248);
			int num38 = ((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray5)->Append(action3);
			GameInput wrapper9 = ((DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			InputAction dialogues_MoveSelection5 = wrapper9.m_Dialogues_MoveSelection;
			Action<InputAction.CallbackContext> action9 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num39 = (nint)instance;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1192 @ r11_v3 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			int num40 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1192 @ r11_v3 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0a58;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1192 @ r11_v3 (Il2CppClass<GameInput+IDialoguesActions>)+B0]");
			object obj13 = 0;
			int num41 = 0;
			while (true)
			{
				ushort num42 = (ushort)num41;
				int num43 = num42 + num42;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1290 @ r8_v38+v1331 @ rdx_v38 (System.Int32)*8]");
				if (0 == (nint)typeof(IDialoguesActions))
				{
					break;
				}
				num41++;
				if ((uint)num41 >= (uint)num40)
				{
					goto IL-0a58;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1290 @ r8_v38+8+v1331 @ rdx_v38 (System.Int32)*8]");
			int num44 = (int)((nint)0 << 4);
			int num45 = num44 + 312;
			object obj14 = num45 + num39;
			goto IL-0a67;
			IL-0a58:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0a67;
			IL-0227:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0236;
			IL-0236:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v777 @ rax_v147+8]");
			((Delegate)action6).method = (((Delegate)action6).method_ptr = (IntPtr)0);
			((Delegate)action6).m_target = dialoguesActionsCallbackInterface2;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray6 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(dialogues_MoveSelection4 + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray6)->Remove(action6);
			DialoguesActions dialoguesActions4 = (DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper10 = dialoguesActions4.m_Wrapper;
			InputAction dialogues_MoveSelection6 = wrapper10.m_Dialogues_MoveSelection;
			GameInput wrapper11 = dialoguesActions4.m_Wrapper;
			IDialoguesActions dialoguesActionsCallbackInterface5 = wrapper11.m_DialoguesActionsCallbackInterface;
			Action<InputAction.CallbackContext> action10 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num46 = (nint)dialoguesActionsCallbackInterface5;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1110 @ r10_v9 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			int num47 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1110 @ r10_v9 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0355;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1110 @ r10_v9 (Il2CppClass<GameInput+IDialoguesActions>)+B0]");
			object obj15 = 0;
			int num48 = 0;
			while (true)
			{
				ushort num49 = (ushort)num48;
				int num50 = num49 + num49;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1139 @ rdx_v84+v1157 @ rcx_v115 (System.Int32)*8]");
				if (0 == (nint)typeof(IDialoguesActions))
				{
					break;
				}
				num48++;
				if ((uint)num48 >= (uint)num47)
				{
					goto IL-0355;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1139 @ rdx_v84+8+v1157 @ rcx_v115 (System.Int32)*8]");
			int num51 = (int)((nint)0 << 4);
			int num52 = num51 + 312;
			object obj16 = num52 + num46;
			goto IL-0364;
			IL-0d94:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2420 @ rax_v42+8]");
			Action<InputAction.CallbackContext> action11;
			((Delegate)action11).method = (((Delegate)action11).method_ptr = (IntPtr)0);
			((Delegate)action11).m_target = instance;
			InputAction dialogues_AdvanceDialogue5;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray7 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(dialogues_AdvanceDialogue5 + 224);
			int num53 = ((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray7)->Append(action11);
			return;
			IL-083a:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0849;
			IL-0c85:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2045 @ rax_v35+8]");
			((Delegate)action5).method = (((Delegate)action5).method_ptr = (IntPtr)0);
			((Delegate)action5).m_target = instance;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray8 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(dialogues_AdvanceDialogue2 + 248);
			int num54 = ((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray8)->Append(action5);
			GameInput wrapper12 = ((DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			dialogues_AdvanceDialogue5 = wrapper12.m_Dialogues_AdvanceDialogue;
			action11 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num55 = (nint)instance;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2341 @ r10_v6 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			int num56 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2341 @ r10_v6 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0d85;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2341 @ r10_v6 (Il2CppClass<GameInput+IDialoguesActions>)+B0]");
			object obj17 = 0;
			int num57 = 0;
			while (true)
			{
				ushort num58 = (ushort)num57;
				int num59 = num58 + num58;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2380 @ rdx_v25+v2382 @ rax_v57 (System.Int32)*8]");
				if (0 == (nint)typeof(IDialoguesActions))
				{
					break;
				}
				num57++;
				if ((uint)num57 >= (uint)num56)
				{
					goto IL-0d85;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2380 @ rdx_v25+8+v2382 @ rax_v57 (System.Int32)*8]");
			object obj18 = (nint)0 + (nint)1;
			int num60 = obj18 << 4;
			int num61 = num60 + 312;
			object obj19 = num61 + num55;
			goto IL-0d94;
			IL-0a67:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1351 @ rax_v21+8]");
			((Delegate)action9).method = (((Delegate)action9).method_ptr = (IntPtr)0);
			((Delegate)action9).m_target = instance;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray9 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(dialogues_MoveSelection5 + 224);
			int num62 = ((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray9)->Append(action9);
			GameInput wrapper13 = ((DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			dialogues_AdvanceDialogue = wrapper13.m_Dialogues_AdvanceDialogue;
			action4 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num63 = (nint)instance;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1547 @ r10_v4 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			int num64 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1547 @ r10_v4 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0b67;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1547 @ r10_v4 (Il2CppClass<GameInput+IDialoguesActions>)+B0]");
			object obj20 = 0;
			int num65 = 0;
			while (true)
			{
				ushort num66 = (ushort)num65;
				int num67 = num66 + num66;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1604 @ rdx_v33+v1606 @ rax_v91 (System.Int32)*8]");
				if (0 == (nint)typeof(IDialoguesActions))
				{
					break;
				}
				num65++;
				if ((uint)num65 >= (uint)num64)
				{
					goto IL-0b67;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1604 @ rdx_v33+8+v1606 @ rax_v91 (System.Int32)*8]");
			object obj21 = (nint)0 + (nint)1;
			int num68 = obj21 << 4;
			int num69 = num68 + 312;
			object obj22 = num69 + num63;
			goto IL-0b76;
			IL-0355:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0364;
			IL-0364:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1177 @ rax_v154+8]");
			((Delegate)action10).method = (((Delegate)action10).method_ptr = (IntPtr)0);
			((Delegate)action10).m_target = dialoguesActionsCallbackInterface5;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray10 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(dialogues_MoveSelection6 + 224);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray10)->Remove(action10);
			DialoguesActions dialoguesActions5 = (DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper14 = dialoguesActions5.m_Wrapper;
			InputAction dialogues_AdvanceDialogue6 = wrapper14.m_Dialogues_AdvanceDialogue;
			GameInput wrapper15 = dialoguesActions5.m_Wrapper;
			IDialoguesActions dialoguesActionsCallbackInterface6 = wrapper15.m_DialoguesActionsCallbackInterface;
			Action<InputAction.CallbackContext> action12 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num70 = (nint)dialoguesActionsCallbackInterface6;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1518 @ r10_v10 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			int num71 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1518 @ r10_v10 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0483;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1518 @ r10_v10 (Il2CppClass<GameInput+IDialoguesActions>)+B0]");
			object obj23 = 0;
			int num72 = 0;
			while (true)
			{
				ushort num73 = (ushort)num72;
				int num74 = num73 + num73;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1539 @ r8_v80+v1569 @ rcx_v109 (System.Int32)*8]");
				if (0 == (nint)typeof(IDialoguesActions))
				{
					break;
				}
				num72++;
				if ((uint)num72 >= (uint)num71)
				{
					goto IL-0483;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1539 @ r8_v80+8+v1569 @ rcx_v109 (System.Int32)*8]");
			object obj24 = (nint)0 + (nint)1;
			int num75 = obj24 << 4;
			int num76 = num75 + 312;
			object obj25 = num76 + num70;
			goto IL-0492;
			IL-06df:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-06ee;
			IL-06ee:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v2458 @ rax_v175+8]");
			((Delegate)action8).method = (((Delegate)action8).method_ptr = (IntPtr)0);
			((Delegate)action8).m_target = dialoguesActionsCallbackInterface4;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray11 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(dialogues_AdvanceDialogue4 + 224);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray11)->Remove(action8);
			goto IL-0734;
			IL-0734:
			GameInput wrapper16 = ((DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			wrapper16.m_DialoguesActionsCallbackInterface = instance;
			if (instance == null)
			{
				return;
			}
			GameInput wrapper17 = ((DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			dialogues_MoveSelection2 = wrapper17.m_Dialogues_MoveSelection;
			action2 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num77 = (nint)instance;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v504 @ r11_v1 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			int num78 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v504 @ r11_v1 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-083a;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v504 @ r11_v1 (Il2CppClass<GameInput+IDialoguesActions>)+B0]");
			object obj26 = 0;
			int num79 = 0;
			while (true)
			{
				ushort num80 = (ushort)num79;
				int num81 = num80 + num80;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v528 @ r8_v46+v553 @ rdx_v48 (System.Int32)*8]");
				if (0 == (nint)typeof(IDialoguesActions))
				{
					break;
				}
				num79++;
				if ((uint)num79 >= (uint)num78)
				{
					goto IL-083a;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v528 @ r8_v46+8+v553 @ rdx_v48 (System.Int32)*8]");
			int num82 = (int)((nint)0 << 4);
			int num83 = num82 + 312;
			object obj27 = num83 + num77;
			goto IL-0849;
			IL-0d85:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0d94;
			IL-0483:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0492;
			IL-0492:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1589 @ rax_v161+8]");
			((Delegate)action12).method = (((Delegate)action12).method_ptr = (IntPtr)0);
			((Delegate)action12).m_target = dialoguesActionsCallbackInterface6;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray12 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(dialogues_AdvanceDialogue6 + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray12)->Remove(action12);
			DialoguesActions dialoguesActions6 = (DialoguesActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper18 = dialoguesActions6.m_Wrapper;
			dialogues_AdvanceDialogue3 = wrapper18.m_Dialogues_AdvanceDialogue;
			GameInput wrapper19 = dialoguesActions6.m_Wrapper;
			dialoguesActionsCallbackInterface3 = wrapper19.m_DialoguesActionsCallbackInterface;
			action7 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num84 = (nint)dialoguesActionsCallbackInterface3;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1931 @ r10_v11 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			int num85 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1931 @ r10_v11 (Il2CppClass<GameInput+IDialoguesActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-05b1;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1931 @ r10_v11 (Il2CppClass<GameInput+IDialoguesActions>)+B0]");
			object obj28 = 0;
			int num86 = 0;
			while (true)
			{
				ushort num87 = (ushort)num86;
				int num88 = num87 + num87;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1968 @ r8_v76+v1987 @ rcx_v103 (System.Int32)*8]");
				if (0 == (nint)typeof(IDialoguesActions))
				{
					break;
				}
				num86++;
				if ((uint)num86 >= (uint)num85)
				{
					goto IL-05b1;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1968 @ r8_v76+8+v1987 @ rcx_v103 (System.Int32)*8]");
			object obj29 = (nint)0 + (nint)1;
			int num89 = obj29 << 4;
			int num90 = num89 + 312;
			object obj30 = num90 + num84;
			goto IL-05c0;
		}
	}

	public struct CheatsActions
	{
		private GameInput m_Wrapper;

		public unsafe_Disabled InputAction OpenCheatMenu
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((CheatsActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				return wrapper.m_Cheats_OpenCheatMenu;
			}
		}

		public unsafe_Disabled bool enabled
		{
			get
			{
				// IL-0005: Expected VT, but got Ref
				GameInput wrapper = ((CheatsActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
				InputActionMap cheats = wrapper.m_Cheats;
				return cheats.m_EnabledActionsCount > 0;
			}
		}

		public CheatsActions(GameInput wrapper)
		{
		}

		public unsafe_Disabled InputActionMap Get()
		{
			// IL-0005: Expected VT, but got Ref
			GameInput wrapper = ((CheatsActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			return wrapper.m_Cheats;
		}

		public unsafe_Disabled void Enable()
		{
			// IL-0006: Expected VT, but got Ref
			GameInput wrapper = ((CheatsActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			InputActionMap cheats = wrapper.m_Cheats;
			InputAction[] actions = cheats.m_Actions;
			if (cheats.m_Actions != null && cheats.m_EnabledActionsCount != actions.Length)
			{
				if (cheats.m_State == null || cheats.m_NeedToResolveBindings)
				{
					cheats.ResolveBindings();
				}
				cheats.m_State.EnableAllActions(cheats);
			}
		}

		public unsafe_Disabled void Disable()
		{
			// IL-0005: Expected VT, but got Ref
			GameInput wrapper = ((CheatsActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			InputActionMap cheats = wrapper.m_Cheats;
			if (cheats.m_EnabledActionsCount > 0)
			{
				cheats.m_State.DisableAllActions(cheats);
			}
		}

		public static implicit operator InputActionMap(CheatsActions set)
		{
			GameInput wrapper = set.m_Wrapper;
			return wrapper.m_Cheats;
		}

		public unsafe_Disabled void SetCallbacks(ICheatsActions instance)
		{
			// IL-086d: Expected VT, but got Ref
			// IL-03af: Expected VT, but got Ref
			// IL-0079: Expected I, but got Obj
			// IL-00c1: Expected Obj, but got I
			// IL-03f1: Expected VT, but got Ref
			// IL-0430: Expected I, but got Obj
			// IL-0755: Expected Obj, but got I
			// IL-08bf: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-08c4: Expected VT, but got Unknown
			// IL-08d1: Expected Ref, but got VT
			// IL-08d6: Expected VT, but got Ref
			// IL-0478: Expected Obj, but got I
			// IL-01a7: Expected I, but got Obj
			// IL-07f7: Expected Obj, but got I
			// IL-09e9: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-09ee: Expected VT, but got Unknown
			// IL-09fb: Expected Ref, but got VT
			// IL-0a04: Expected VT, but got Ref
			// IL-01ef: Expected Obj, but got I
			// IL-053f: Expected I, but got Obj
			// IL-078b: Expected Obj, but got I
			// IL-0587: Expected Obj, but got I
			// IL-0924: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-0929: Expected VT, but got Unknown
			// IL-0936: Expected Ref, but got VT
			// IL-093b: Expected VT, but got Ref
			// IL-082d: Expected Obj, but got I
			// IL-02d5: Expected I, but got Obj
			// IL-0a52: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-0a57: Expected VT, but got Unknown
			// IL-0a64: Expected Ref, but got VT
			// IL-0a6d: Expected VT, but got Ref
			// IL-064e: Expected I, but got Obj
			// IL-031d: Expected Obj, but got I
			// IL-0696: Expected Obj, but got I
			// IL-07c1: Expected Obj, but got I
			// IL-0989: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-098e: Expected VT, but got Unknown
			// IL-099b: Expected Ref, but got VT
			// IL-0863: Expected Obj, but got I
			// IL-0abb: Unknown-result-type (might be due to invalid IL or missing references)
			// IL-0ac0: Expected VT, but got Unknown
			// IL-0acd: Expected Ref, but got VT
			CheatsActions cheatsActions = (CheatsActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper = cheatsActions.m_Wrapper;
			ICheatsActions cheatsActionsCallbackInterface = wrapper.m_CheatsActionsCallbackInterface;
			InputAction cheats_OpenCheatMenu;
			Action<InputAction.CallbackContext> action;
			if (wrapper.m_CheatsActionsCallbackInterface != null)
			{
				GameInput wrapper2 = cheatsActions.m_Wrapper;
				cheats_OpenCheatMenu = wrapper2.m_Cheats_OpenCheatMenu;
				action = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
				nint num = (nint)cheatsActionsCallbackInterface;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v162 @ r11_v4 (Il2CppClass<GameInput+ICheatsActions>)+12A]");
				int num2 = 0;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v162 @ r11_v4 (Il2CppClass<GameInput+ICheatsActions>)+12A]");
				if ((nuint)0u >= (nuint)0u)
				{
					goto IL-00f9;
				}
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v162 @ r11_v4 (Il2CppClass<GameInput+ICheatsActions>)+B0]");
				object obj = 0;
				int num3 = 0;
				while (true)
				{
					ushort num4 = (ushort)num3;
					int num5 = num4 + num4;
					Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v201 @ r8_v48+v254 @ rdx_v51 (System.Int32)*8]");
					if (0 == (nint)typeof(ICheatsActions))
					{
						break;
					}
					num3++;
					if ((uint)num3 >= (uint)num2)
					{
						goto IL-00f9;
					}
				}
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v201 @ r8_v48+8+v254 @ rdx_v51 (System.Int32)*8]");
				int num6 = (int)((nint)0 << 4);
				int num7 = num6 + 312;
				object obj2 = num7 + num;
				goto IL-0108;
			}
			goto IL-03aa;
			IL-04bf:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v501 @ rax_v7+8]");
			Action<InputAction.CallbackContext> action2;
			((Delegate)action2).method = (((Delegate)action2).method_ptr = (IntPtr)0);
			((Delegate)action2).m_target = instance;
			InputAction cheats_OpenCheatMenu2;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(cheats_OpenCheatMenu2 + 200);
			int num8 = ((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray)->Append(action2);
			GameInput wrapper3 = ((CheatsActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			InputAction cheats_OpenCheatMenu3 = wrapper3.m_Cheats_OpenCheatMenu;
			Action<InputAction.CallbackContext> action3 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num9 = (nint)instance;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v802 @ r11_v2 (Il2CppClass<GameInput+ICheatsActions>)+12A]");
			int num10 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v802 @ r11_v2 (Il2CppClass<GameInput+ICheatsActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-05bf;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v802 @ r11_v2 (Il2CppClass<GameInput+ICheatsActions>)+B0]");
			object obj3 = 0;
			int num11 = 0;
			while (true)
			{
				ushort num12 = (ushort)num11;
				int num13 = num12 + num12;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v848 @ r8_v21+v867 @ rdx_v22 (System.Int32)*8]");
				if (0 == (nint)typeof(ICheatsActions))
				{
					break;
				}
				num11++;
				if ((uint)num11 >= (uint)num10)
				{
					goto IL-05bf;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v848 @ r8_v21+8+v867 @ rdx_v22 (System.Int32)*8]");
			int num14 = (int)((nint)0 << 4);
			int num15 = num14 + 312;
			object obj4 = num15 + num9;
			goto IL-05ce;
			IL-06dd:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1282 @ rax_v21+8]");
			Action<InputAction.CallbackContext> action4;
			((Delegate)action4).method = (((Delegate)action4).method_ptr = (IntPtr)0);
			((Delegate)action4).m_target = instance;
			InputAction cheats_OpenCheatMenu4;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray2 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(cheats_OpenCheatMenu4 + 224);
			int num16 = ((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray2)->Append(action4);
			return;
			IL-04b0:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-04bf;
			IL-05ce:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v887 @ rax_v14+8]");
			((Delegate)action3).method = (((Delegate)action3).method_ptr = (IntPtr)0);
			((Delegate)action3).m_target = instance;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray3 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(cheats_OpenCheatMenu3 + 248);
			int num17 = ((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray3)->Append(action3);
			GameInput wrapper4 = ((CheatsActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			cheats_OpenCheatMenu4 = wrapper4.m_Cheats_OpenCheatMenu;
			action4 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num18 = (nint)instance;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1121 @ r11_v3 (Il2CppClass<GameInput+ICheatsActions>)+12A]");
			int num19 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1121 @ r11_v3 (Il2CppClass<GameInput+ICheatsActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-06ce;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1121 @ r11_v3 (Il2CppClass<GameInput+ICheatsActions>)+B0]");
			object obj5 = 0;
			int num20 = 0;
			while (true)
			{
				ushort num21 = (ushort)num20;
				int num22 = num21 + num21;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1220 @ r8_v17+v1261 @ rdx_v17 (System.Int32)*8]");
				if (0 == (nint)typeof(ICheatsActions))
				{
					break;
				}
				num20++;
				if ((uint)num20 >= (uint)num19)
				{
					goto IL-06ce;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1220 @ r8_v17+8+v1261 @ rdx_v17 (System.Int32)*8]");
			int num23 = (int)((nint)0 << 4);
			int num24 = num23 + 312;
			object obj6 = num24 + num18;
			goto IL-06dd;
			IL-06ce:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-06dd;
			IL-00f9:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0108;
			IL-0108:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v274 @ rax_v68+8]");
			((Delegate)action).method = (((Delegate)action).method_ptr = (IntPtr)0);
			((Delegate)action).m_target = cheatsActionsCallbackInterface;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray4 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(cheats_OpenCheatMenu + 200);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray4)->Remove(action);
			CheatsActions cheatsActions2 = (CheatsActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper5 = cheatsActions2.m_Wrapper;
			InputAction cheats_OpenCheatMenu5 = wrapper5.m_Cheats_OpenCheatMenu;
			GameInput wrapper6 = cheatsActions2.m_Wrapper;
			ICheatsActions cheatsActionsCallbackInterface2 = wrapper6.m_CheatsActionsCallbackInterface;
			Action<InputAction.CallbackContext> action5 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num25 = (nint)cheatsActionsCallbackInterface2;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v635 @ r10_v5 (Il2CppClass<GameInput+ICheatsActions>)+12A]");
			int num26 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v635 @ r10_v5 (Il2CppClass<GameInput+ICheatsActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0227;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v635 @ r10_v5 (Il2CppClass<GameInput+ICheatsActions>)+B0]");
			object obj7 = 0;
			int num27 = 0;
			while (true)
			{
				ushort num28 = (ushort)num27;
				int num29 = num28 + num28;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v659 @ rdx_v46+v685 @ rcx_v58 (System.Int32)*8]");
				if (0 == (nint)typeof(ICheatsActions))
				{
					break;
				}
				num27++;
				if ((uint)num27 >= (uint)num26)
				{
					goto IL-0227;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v659 @ rdx_v46+8+v685 @ rcx_v58 (System.Int32)*8]");
			int num30 = (int)((nint)0 << 4);
			int num31 = num30 + 312;
			object obj8 = num31 + num25;
			goto IL-0236;
			IL-0355:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0364;
			IL-0364:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1107 @ rax_v82+8]");
			Action<InputAction.CallbackContext> action6;
			((Delegate)action6).method = (((Delegate)action6).method_ptr = (IntPtr)0);
			ICheatsActions cheatsActionsCallbackInterface3;
			((Delegate)action6).m_target = cheatsActionsCallbackInterface3;
			InputAction cheats_OpenCheatMenu6;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray5 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(cheats_OpenCheatMenu6 + 224);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray5)->Remove(action6);
			goto IL-03aa;
			IL-03aa:
			GameInput wrapper7 = ((CheatsActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			wrapper7.m_CheatsActionsCallbackInterface = instance;
			if (instance == null)
			{
				return;
			}
			GameInput wrapper8 = ((CheatsActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this)).m_Wrapper;
			cheats_OpenCheatMenu2 = wrapper8.m_Cheats_OpenCheatMenu;
			action2 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num32 = (nint)instance;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v432 @ r11_v1 (Il2CppClass<GameInput+ICheatsActions>)+12A]");
			int num33 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v432 @ r11_v1 (Il2CppClass<GameInput+ICheatsActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-04b0;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v432 @ r11_v1 (Il2CppClass<GameInput+ICheatsActions>)+B0]");
			object obj9 = 0;
			int num34 = 0;
			while (true)
			{
				ushort num35 = (ushort)num34;
				int num36 = num35 + num35;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v456 @ r8_v25+v481 @ rdx_v27 (System.Int32)*8]");
				if (0 == (nint)typeof(ICheatsActions))
				{
					break;
				}
				num34++;
				if ((uint)num34 >= (uint)num33)
				{
					goto IL-04b0;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v456 @ r8_v25+8+v481 @ rdx_v27 (System.Int32)*8]");
			int num37 = (int)((nint)0 << 4);
			int num38 = num37 + 312;
			object obj10 = num38 + num32;
			goto IL-04bf;
			IL-05bf:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-05ce;
			IL-0227:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledMethod180225580");
			goto IL-0236;
			IL-0236:
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v705 @ rax_v75+8]");
			((Delegate)action5).method = (((Delegate)action5).method_ptr = (IntPtr)0);
			((Delegate)action5).m_target = cheatsActionsCallbackInterface2;
			UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>> inlinedArray6 = (UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>)(cheats_OpenCheatMenu5 + 248);
			((UnityEngine.InputSystem.Utilities.InlinedArray<Action<InputAction.CallbackContext>>*)inlinedArray6)->Remove(action5);
			CheatsActions cheatsActions3 = (CheatsActions)System.Runtime.CompilerServices.Unsafe_Disabled.AsPointer(ref this);
			GameInput wrapper9 = cheatsActions3.m_Wrapper;
			cheats_OpenCheatMenu6 = wrapper9.m_Cheats_OpenCheatMenu;
			GameInput wrapper10 = cheatsActions3.m_Wrapper;
			cheatsActionsCallbackInterface3 = wrapper10.m_CheatsActionsCallbackInterface;
			action6 = (Action<InputAction.CallbackContext>)RuntimeHelpers_Disabled.GetUninitializedObject(typeof(Action<InputAction.CallbackContext>));
			nint num39 = (nint)cheatsActionsCallbackInterface3;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1038 @ r10_v6 (Il2CppClass<GameInput+ICheatsActions>)+12A]");
			int num40 = 0;
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1038 @ r10_v6 (Il2CppClass<GameInput+ICheatsActions>)+12A]");
			if ((nuint)0u >= (nuint)0u)
			{
				goto IL-0355;
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1038 @ r10_v6 (Il2CppClass<GameInput+ICheatsActions>)+B0]");
			object obj11 = 0;
			int num41 = 0;
			while (true)
			{
				ushort num42 = (ushort)num41;
				int num43 = num42 + num42;
				Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1068 @ rdx_v42+v1086 @ rcx_v52 (System.Int32)*8]");
				if (0 == (nint)typeof(ICheatsActions))
				{
					break;
				}
				num41++;
				if ((uint)num41 >= (uint)num40)
				{
					goto IL-0355;
				}
			}
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v1068 @ rdx_v42+8+v1086 @ rcx_v52 (System.Int32)*8]");
			int num44 = (int)((nint)0 << 4);
			int num45 = num44 + 312;
			object obj12 = num45 + num39;
			goto IL-0364;
		}
	}

	public interface IGameplayActions
	{
		void OnMove(InputAction.CallbackContext context);

		void OnJump(InputAction.CallbackContext context);

		void OnAttack(InputAction.CallbackContext context);

		void OnInteract(InputAction.CallbackContext context);

		void OnPause(InputAction.CallbackContext context);

		void OnOpenInventory(InputAction.CallbackContext context);

		void OnRotateCamera(InputAction.CallbackContext context);

		void OnMouseControlCamera(InputAction.CallbackContext context);

		void OnRun(InputAction.CallbackContext context);
	}

	public interface IMenusActions
	{
		void OnMoveSelection(InputAction.CallbackContext context);

		void OnNavigate(InputAction.CallbackContext context);

		void OnSubmit(InputAction.CallbackContext context);

		void OnConfirm(InputAction.CallbackContext context);

		void OnCancel(InputAction.CallbackContext context);

		void OnMouseMove(InputAction.CallbackContext context);

		void OnUnpause(InputAction.CallbackContext context);

		void OnChangeTab(InputAction.CallbackContext context);

		void OnInventoryActionButton(InputAction.CallbackContext context);

		void OnSaveActionButton(InputAction.CallbackContext context);

		void OnResetActionButton(InputAction.CallbackContext context);

		void OnClick(InputAction.CallbackContext context);

		void OnPoint(InputAction.CallbackContext context);

		void OnRightClick(InputAction.CallbackContext context);

		void OnCloseInventory(InputAction.CallbackContext context);
	}

	public interface IDialoguesActions
	{
		void OnMoveSelection(InputAction.CallbackContext context);

		void OnAdvanceDialogue(InputAction.CallbackContext context);
	}

	public interface ICheatsActions
	{
		void OnOpenCheatMenu(InputAction.CallbackContext context);
	}

	[CompilerGenerated]
	private readonly InputActionAsset asset;

	private readonly InputActionMap m_Gameplay;

	private IGameplayActions m_GameplayActionsCallbackInterface;

	private readonly InputAction m_Gameplay_Move;

	private readonly InputAction m_Gameplay_Jump;

	private readonly InputAction m_Gameplay_Attack;

	private readonly InputAction m_Gameplay_Interact;

	private readonly InputAction m_Gameplay_Pause;

	private readonly InputAction m_Gameplay_OpenInventory;

	private readonly InputAction m_Gameplay_RotateCamera;

	private readonly InputAction m_Gameplay_MouseControlCamera;

	private readonly InputAction m_Gameplay_Run;

	private readonly InputActionMap m_Menus;

	private IMenusActions m_MenusActionsCallbackInterface;

	private readonly InputAction m_Menus_MoveSelection;

	private readonly InputAction m_Menus_Navigate;

	private readonly InputAction m_Menus_Submit;

	private readonly InputAction m_Menus_Confirm;

	private readonly InputAction m_Menus_Cancel;

	private readonly InputAction m_Menus_MouseMove;

	private readonly InputAction m_Menus_Unpause;

	private readonly InputAction m_Menus_ChangeTab;

	private readonly InputAction m_Menus_InventoryActionButton;

	private readonly InputAction m_Menus_SaveActionButton;

	private readonly InputAction m_Menus_ResetActionButton;

	private readonly InputAction m_Menus_Click;

	private readonly InputAction m_Menus_Point;

	private readonly InputAction m_Menus_RightClick;

	private readonly InputAction m_Menus_CloseInventory;

	private readonly InputActionMap m_Dialogues;

	private IDialoguesActions m_DialoguesActionsCallbackInterface;

	private readonly InputAction m_Dialogues_MoveSelection;

	private readonly InputAction m_Dialogues_AdvanceDialogue;

	private readonly InputActionMap m_Cheats;

	private ICheatsActions m_CheatsActionsCallbackInterface;

	private readonly InputAction m_Cheats_OpenCheatMenu;

	private int m_KeyboardOrGamepadSchemeIndex = -1;

	public InputActionAsset asset
	{
		[CompilerGenerated]
		get
		{
			return asset;
		}
	}

	public InputBinding? bindingMask
	{
		get
		{
			InputActionAsset inputActionAsset = asset;
			string path = inputActionAsset.m_BindingMask.value.m_Path;
			InputBinding? result = default;
			result.value = (InputBinding)inputActionAsset.m_BindingMask;
			string processors = inputActionAsset.m_BindingMask.value.m_Processors;
			result.value.m_Path = path;
			string action = inputActionAsset.m_BindingMask.value.m_Action;
			result.value.m_Processors = processors;
			string overridePath = inputActionAsset.m_BindingMask.value.m_OverridePath;
			result.value.m_Action = action;
			string overrideProcessors = inputActionAsset.m_BindingMask.value.m_OverrideProcessors;
			result.value.m_OverridePath = overridePath;
			result.value.m_OverrideProcessors = overrideProcessors;
			return result;
		}
		set
		{
			InputActionAsset inputActionAsset = asset;
			InputBinding value2 = value.value;
			string path = value.value.m_Path;
			string processors = value.value.m_Processors;
			string action = value.value.m_Action;
			string overridePath = value.value.m_OverridePath;
			string overrideProcessors = value.value.m_OverrideProcessors;
			if (inputActionAsset.m_BindingMask.has_value == value.has_value)
			{
				if (!inputActionAsset.m_BindingMask.has_value)
				{
					return;
				}
				InputBinding inputBinding = (InputBinding)inputActionAsset.m_BindingMask;
				inputBinding.m_OverrideProcessors = inputActionAsset.m_BindingMask.value.m_OverrideProcessors;
				InputBinding other = value2;
				other.m_OverrideProcessors = overrideProcessors;
				if (inputBinding.Equals(other))
				{
					return;
				}
			}
			inputActionAsset.m_BindingMask = value2;
			inputActionAsset.m_BindingMask.value.m_Path = path;
			inputActionAsset.m_BindingMask.value.m_Processors = processors;
			inputActionAsset.m_BindingMask.value.m_Action = action;
			inputActionAsset.m_BindingMask.value.m_OverridePath = overridePath;
			inputActionAsset.m_BindingMask.value.m_OverrideProcessors = overrideProcessors;
			if (inputActionAsset.m_SharedStateForAllMaps != null)
			{
				InputActionMap[] actionMaps = inputActionAsset.m_ActionMaps;
				if (actionMaps.Length == 0)
				{
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					throw ex;
				}
				bool flag = actionMaps[0].LazyResolveBindings();
			}
		}
	}

	public unsafe_Disabled ReadOnlyArray<InputDevice>? devices
	{
		get
		{
			ReadOnlyArray<InputDevice>? readOnlyArray = asset.devices;
			bool has_value = readOnlyArray.has_value;
			ReadOnlyArray<InputDevice>? result = default;
			result.value = readOnlyArray.value;
			result.has_value = has_value;
			return result;
		}
		set
		{
			// IL-0022: Expected VT, but got Ref
			ReadOnlyArray<InputDevice> value2 = value.value;
			asset.devices = (ReadOnlyArray<InputDevice>?)(object)(&value2);
		}
	}

	public ReadOnlyArray<InputControlScheme> controlSchemes => asset.controlSchemes;

	public unsafe_Disabled GameplayActions Gameplay
	{
		get
		{
			// IL-009e: Expected VT, but got Obj
			// IL-007e: Expected I4, but got I8
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [181594E60]");
			if ((nint)0 != 0)
			{
				object obj = default;
				int num = (int)((nuint)(&obj) >> 18);
				int num2 = num & 0x7FFF;
				GameplayActions result = default;
				int num3 = (int)((nuint)(&result) >> 12);
				int num4 = num3 & 0x3F;
				int num5 = num2 * 8;
				int num6 = (int)(6465410944L + num5);
				int num7;
				do
				{
					num7 = num6;
					int num8 = 1 << num4;
					int num9 = num6 | num8;
					if (num6 == num6)
					{
						Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledStore: [v34 @ rdx_v1 (System.Int32)]");
					}
				}
				while (num7 != num6);
				return result;
			}
			return (GameplayActions)this;
		}
	}

	public unsafe_Disabled MenusActions Menus
	{
		get
		{
			// IL-009e: Expected VT, but got Obj
			// IL-007e: Expected I4, but got I8
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [181594E60]");
			if ((nint)0 != 0)
			{
				object obj = default;
				int num = (int)((nuint)(&obj) >> 18);
				int num2 = num & 0x7FFF;
				MenusActions result = default;
				int num3 = (int)((nuint)(&result) >> 12);
				int num4 = num3 & 0x3F;
				int num5 = num2 * 8;
				int num6 = (int)(6465410944L + num5);
				int num7;
				do
				{
					num7 = num6;
					int num8 = 1 << num4;
					int num9 = num6 | num8;
					if (num6 == num6)
					{
						Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledStore: [v34 @ rdx_v1 (System.Int32)]");
					}
				}
				while (num7 != num6);
				return result;
			}
			return (MenusActions)this;
		}
	}

	public unsafe_Disabled DialoguesActions Dialogues
	{
		get
		{
			// IL-009e: Expected VT, but got Obj
			// IL-007e: Expected I4, but got I8
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [181594E60]");
			if ((nint)0 != 0)
			{
				object obj = default;
				int num = (int)((nuint)(&obj) >> 18);
				int num2 = num & 0x7FFF;
				DialoguesActions result = default;
				int num3 = (int)((nuint)(&result) >> 12);
				int num4 = num3 & 0x3F;
				int num5 = num2 * 8;
				int num6 = (int)(6465410944L + num5);
				int num7;
				do
				{
					num7 = num6;
					int num8 = 1 << num4;
					int num9 = num6 | num8;
					if (num6 == num6)
					{
						Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledStore: [v34 @ rdx_v1 (System.Int32)]");
					}
				}
				while (num7 != num6);
				return result;
			}
			return (DialoguesActions)this;
		}
	}

	public unsafe_Disabled CheatsActions Cheats
	{
		get
		{
			// IL-009e: Expected VT, but got Obj
			// IL-007e: Expected I4, but got I8
			Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [181594E60]");
			if ((nint)0 != 0)
			{
				object obj = default;
				int num = (int)((nuint)(&obj) >> 18);
				int num2 = num & 0x7FFF;
				CheatsActions result = default;
				int num3 = (int)((nuint)(&result) >> 12);
				int num4 = num3 & 0x3F;
				int num5 = num2 * 8;
				int num6 = (int)(6465410944L + num5);
				int num7;
				do
				{
					num7 = num6;
					int num8 = 1 << num4;
					int num9 = num6 | num8;
					if (num6 == num6)
					{
						Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledStore: [v34 @ rdx_v1 (System.Int32)]");
					}
				}
				while (num7 != num6);
				return result;
			}
			return (CheatsActions)this;
		}
	}

	public InputControlScheme KeyboardOrGamepadScheme
	{
		get
		{
			// IL-008b: Expected Obj, but got VT
			if (m_KeyboardOrGamepadSchemeIndex == -1)
			{
				int keyboardOrGamepadSchemeIndex = asset.FindControlSchemeIndex("KeyboardOrGamepad");
				m_KeyboardOrGamepadSchemeIndex = keyboardOrGamepadSchemeIndex;
			}
			ReadOnlyArray<InputControlScheme> readOnlyArray = asset.controlSchemes;
			if (m_KeyboardOrGamepadSchemeIndex >= 0 && m_KeyboardOrGamepadSchemeIndex < readOnlyArray.m_Length)
			{
				object obj = readOnlyArray;
				if (readOnlyArray.m_Array != null)
				{
					int num = readOnlyArray.m_StartIndex + m_KeyboardOrGamepadSchemeIndex;
					Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v117 @ rdx_v4+18]");
					if ((nuint)num < (nuint)0u)
					{
						int num2 = num * 2;
						int num3 = num + num2;
						Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v117 @ rdx_v4+30+v163 @ rcx_v17 (System.Int32)*8]");
						InputControlScheme.DeviceRequirement[] deviceRequirements = null;
						Cpp2ILHelpers_Disabled.NoteDecompilerIssue_Disabled("DisabledLoad: [v117 @ rdx_v4+20+v163 @ rcx_v17 (System.Int32)*8]");
						InputControlScheme result = default;
						result.m_Name = null;
						result.m_DeviceRequirements = deviceRequirements;
						return result;
					}
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					throw ex;
				}
				InvalidOperationException ex2 = new InvalidOperationException();
				throw ex2;
			}
			ArgumentOutOfRangeException ex3 = new ArgumentOutOfRangeException("index");
			ex3.CallConstructor_Disabled("index");
			throw ex3;
		}
	}

#endif
	public GameInput()
	{
		InputActionAsset inputActionAsset = InputActionAsset.FromJson("{\n    \"name\": \"GameInput\",\n    \"maps\": [\n        {\n            \"name\": \"Gameplay\",\n            \"id\": \"37734faa-64e4-48a4-901b-e0ff80b636be\",\n            \"actions\": [\n                {\n                    \"name\": \"Move\",\n                    \"type\": \"Value\",\n                    \"id\": \"103cf56a-d357-491a-8559-592da00641cc\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"StickDeadzone\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"Jump\",\n                    \"type\": \"Button\",\n                    \"id\": \"d603fc26-b424-4cff-a593-71ee48e3d0ef\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"Attack\",\n                    \"type\": \"Button\",\n                    \"id\": \"65a85ccc-c121-43d5-b6c9-83674e675ddc\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"Interact\",\n                    \"type\": \"Button\",\n                    \"id\": \"d0d85176-6fc5-486b-bc5c-36cdd4cb6a54\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"Pause\",\n                    \"type\": \"Button\",\n                    \"id\": \"f788c753-f77b-43bf-b5b7-bc98b77814ec\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"OpenInventory\",\n                    \"type\": \"Button\",\n                    \"id\": \"1b6ae4df-f5e6-42fc-92b6-3dcc2e126563\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"RotateCamera\",\n                    \"type\": \"Value\",\n                    \"id\": \"1c4a88b5-2474-4e49-8f10-f987bde2dee0\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"MouseControlCamera\",\n                    \"type\": \"Button\",\n                    \"id\": \"3172ea7f-84a3-4236-b03d-2beae11fa2e0\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"Run\",\n                    \"type\": \"Button\",\n                    \"id\": \"495f7a0f-88a3-4e91-92ce-2666f3f4c85e\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"Gamepad Left Stick\",\n                    \"id\": \"bb70cc63-ec03-4bda-b1f6-edc72656ba83\",\n                    \"path\": \"2DVector(mode=2)\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Move\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"39063a94-c3b3-4fd9-8dd6-f53600a700dd\",\n                    \"path\": \"<Gamepad>/leftStick/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"49ff05d5-0d8a-4f79-bd99-fd41cdf0d7bd\",\n                    \"path\": \"<Gamepad>/leftStick/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"1fc52241-074a-41ac-8a81-2ce840b0290b\",\n                    \"path\": \"<Gamepad>/leftStick/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"dfd22222-a8e3-4cdb-8f48-6cbffc53def7\",\n                    \"path\": \"<Gamepad>/leftStick/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"Keyboard WASD\",\n                    \"id\": \"f8b893c4-85c2-492d-89ab-41f8d1520def\",\n                    \"path\": \"2DVector\",\n                    \"interactions\": \"\",\n                    \"processors\": \"ScaleVector2(x=0.6,y=0.6)\",\n                    \"groups\": \"\",\n                    \"action\": \"Move\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"896f18e7-b01d-47a3-a018-7c2230b42022\",\n                    \"path\": \"<Keyboard>/w\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"2247f5b8-f6a1-4a90-89f4-9846090bd18c\",\n                    \"path\": \"<Keyboard>/s\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"204e90e1-b388-4636-9ba9-6f13df8ba19f\",\n                    \"path\": \"<Keyboard>/a\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"611822fd-3a0d-49e1-9c2b-960f877aba76\",\n                    \"path\": \"<Keyboard>/d\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"Keyboard Arrows\",\n                    \"id\": \"b437a09d-8ca4-4996-a2f1-edf980623f6e\",\n                    \"path\": \"2DVector\",\n                    \"interactions\": \"\",\n                    \"processors\": \"ScaleVector2(x=0.6,y=0.6)\",\n                    \"groups\": \"\",\n                    \"action\": \"Move\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"d0910d75-c140-4885-b9be-5bb8deae80e0\",\n                    \"path\": \"<Keyboard>/upArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"47380ccb-897f-4a93-bac4-3ea860b26105\",\n                    \"path\": \"<Keyboard>/downArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"42344a1d-be6c-4a9b-855c-bb33dd318651\",\n                    \"path\": \"<Keyboard>/leftArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"13a640b3-5350-4478-8218-495187c01f40\",\n                    \"path\": \"<Keyboard>/rightArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"265ab87e-ba29-4a65-8b54-518f12192e5d\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Jump\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"645ba428-0631-4e32-b9b0-eaac5d9ed36d\",\n                    \"path\": \"<Keyboard>/space\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Jump\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"95428e26-6672-49d7-b72b-ccbfd5b4267d\",\n                    \"path\": \"<Gamepad>/buttonWest\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Attack\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"91ce58d8-88e1-4ade-945b-59c4f0939828\",\n                    \"path\": \"<Keyboard>/f\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Attack\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"4c248131-d3fe-4545-b4dc-ba0690c01312\",\n                    \"path\": \"<Mouse>/leftButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Attack\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"8b85e5da-3435-4347-9595-50cc57356b80\",\n                    \"path\": \"<Gamepad>/buttonEast\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Interact\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"433e8393-e1b1-484a-af51-d084849fe7c3\",\n                    \"path\": \"<Keyboard>/e\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Interact\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"d0e5ef4e-a086-4861-be73-3ab5ea76521f\",\n                    \"path\": \"<Gamepad>/start\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Pause\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"cd45c714-729f-438c-bdda-bbfa1bfd66ca\",\n                    \"path\": \"<Keyboard>/escape\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Pause\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"937b421c-9467-4b47-a1fd-445b9b44d5c9\",\n                    \"path\": \"<Keyboard>/tab\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"OpenInventory\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ceb892d5-04df-4ccf-8ef6-2a5124d4a2e7\",\n                    \"path\": \"<Gamepad>/buttonNorth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"OpenInventory\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"2b832572-50ef-4dba-aaeb-964ed1c854bb\",\n                    \"path\": \"<Gamepad>/rightStick\",\n                    \"interactions\": \"\",\n                    \"processors\": \"StickDeadzone,ScaleVector2(x=8,y=8)\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"RotateCamera\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"Keyboard IJKL\",\n                    \"id\": \"8e17360e-f036-4963-93f6-05d14787dfb5\",\n                    \"path\": \"2DVector(mode=1)\",\n                    \"interactions\": \"\",\n                    \"processors\": \"ScaleVector2(x=8,y=8)\",\n                    \"groups\": \"\",\n                    \"action\": \"RotateCamera\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"9a4ec3f5-78bf-4f42-b7d7-f1edd7ce12dc\",\n                    \"path\": \"<Keyboard>/i\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"RotateCamera\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"5d82874e-55d8-4d54-84f5-c4d59dc3b39c\",\n                    \"path\": \"<Keyboard>/k\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"RotateCamera\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"13a13bd5-f4ec-4f5b-9a8e-ef1165cc9f5f\",\n                    \"path\": \"<Keyboard>/j\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"RotateCamera\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"78626b57-196b-4f24-9a3f-af2477d3633b\",\n                    \"path\": \"<Keyboard>/l\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"RotateCamera\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"88e5a69d-cf1d-43ce-b5ab-9db67f819255\",\n                    \"path\": \"<Mouse>/delta\",\n                    \"interactions\": \"\",\n                    \"processors\": \"ScaleVector2(x=2,y=2)\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"RotateCamera\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"55713f13-8452-439f-b87e-76d9f2839d7e\",\n                    \"path\": \"<Mouse>/rightButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MouseControlCamera\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"effcfcac-ef7a-475b-8b36-fba0eae0c360\",\n                    \"path\": \"<Keyboard>/shift\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Run\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"c12f6092-2567-4907-bf0c-cb3c67347a0f\",\n                    \"path\": \"<Keyboard>/rightShift\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Run\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                }\n            ]\n        },\n        {\n            \"name\": \"Menus\",\n            \"id\": \"a6b0dc37-2ef3-420d-990a-eef5df26ae21\",\n            \"actions\": [\n                {\n                    \"name\": \"MoveSelection\",\n                    \"type\": \"Value\",\n                    \"id\": \"ca8fee63-58a3-49c0-9b34-e74351e25113\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"StickDeadzone\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"Navigate\",\n                    \"type\": \"Value\",\n                    \"id\": \"41e1a9d3-6a1b-4ad8-83e5-bc91b00776d6\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"Submit\",\n                    \"type\": \"Button\",\n                    \"id\": \"b81d85ab-f624-432d-89ce-ad8ba0ccf287\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"Confirm\",\n                    \"type\": \"Button\",\n                    \"id\": \"96e1d616-4de6-46d2-9e46-9ba5a4430ff2\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"Cancel\",\n                    \"type\": \"Button\",\n                    \"id\": \"c0e250d4-50a1-4b32-a5e6-f4d8a75bdcd7\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"MouseMove\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"df62b304-145b-43af-9a21-8cfd14f72fdb\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"Unpause\",\n                    \"type\": \"Button\",\n                    \"id\": \"a33f8309-65f3-4f8a-8671-c7cb90ef798e\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"ChangeTab\",\n                    \"type\": \"Button\",\n                    \"id\": \"abff37db-1fb3-4f26-bceb-8ecdfc99fdef\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"InventoryActionButton\",\n                    \"type\": \"Button\",\n                    \"id\": \"60a66e41-5063-4c5c-b8db-de7aa1aaa1de\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"SaveActionButton\",\n                    \"type\": \"Button\",\n                    \"id\": \"3707d967-26ed-4b90-902c-15236e8aacc2\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"ResetActionButton\",\n                    \"type\": \"Button\",\n                    \"id\": \"c92e03f6-273c-4307-ae0f-de0e3a13e636\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"Click\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"3c44a1cc-f827-4160-814f-7ac94e688aa5\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"Point\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"554c5350-fb4a-4799-b522-67713993518b\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"RightClick\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"7f6dfbfa-5b44-4a95-bde3-feb4d1958c1e\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"CloseInventory\",\n                    \"type\": \"Button\",\n                    \"id\": \"43e7e8b3-1957-4ce6-9d0e-92ed54cb4e41\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"\",\n                    \"id\": \"66fe9f25-70cd-4276-8872-73b4d1e1a823\",\n                    \"path\": \"<Keyboard>/space\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Confirm\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"8fee561c-d3a4-460f-98fa-b3c1844f1245\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Jump\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"9efd6cbf-28cf-4873-accc-59f81c4d8704\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Confirm\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"77bc3cae-36d6-4cda-bbf3-5f245a50eca2\",\n                    \"path\": \"<Keyboard>/enter\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Confirm\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"b03f649e-d5ec-4fad-8614-6a69620c5345\",\n                    \"path\": \"<Mouse>/leftButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Confirm\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"Gamepad Left Stick\",\n                    \"id\": \"abfca31e-4360-48f9-89ac-897570e32b3c\",\n                    \"path\": \"2DVector(mode=1)\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"9911cc1d-66fd-4d0c-8c17-bffa1050d574\",\n                    \"path\": \"<Gamepad>/leftStick/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"4ac5ac47-6988-4dfd-87d2-8da3f9879982\",\n                    \"path\": \"<Gamepad>/leftStick/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"d07aa007-804a-421e-b73d-90d6f4c352d5\",\n                    \"path\": \"<Gamepad>/leftStick/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"eb46138f-9efd-4063-85f9-1f63a70e7d13\",\n                    \"path\": \"<Gamepad>/leftStick/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"Keyboard WASD\",\n                    \"id\": \"3d7e43b9-64e0-4b6a-b82e-6eb504598a57\",\n                    \"path\": \"2DVector(mode=1)\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"d351c5e4-c757-4781-af1d-ee5173546559\",\n                    \"path\": \"<Keyboard>/w\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"91ab3aad-c9f9-4d1c-be6f-6c4703800e3e\",\n                    \"path\": \"<Keyboard>/s\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"c037d50f-2813-4060-850d-da9525809452\",\n                    \"path\": \"<Keyboard>/a\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"e95b9649-71dc-4d05-8634-388360c5aee8\",\n                    \"path\": \"<Keyboard>/d\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"Keyboard Arrows\",\n                    \"id\": \"502d18cb-7ec6-408f-94c2-51c48f26b95e\",\n                    \"path\": \"2DVector(mode=1)\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"f2cd0574-12ba-4c7d-80ec-94d9646a00e4\",\n                    \"path\": \"<Keyboard>/upArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"65171f67-9d60-4a1b-9b0a-0e0db39f1dad\",\n                    \"path\": \"<Keyboard>/downArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"57f0f1a3-e2b7-4649-92d0-6336f20b6904\",\n                    \"path\": \"<Keyboard>/leftArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"a3ea2f5c-5bbb-4819-b9e0-64176a9e24fe\",\n                    \"path\": \"<Keyboard>/rightArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"Gamepad Dpad\",\n                    \"id\": \"7c942501-2d6d-4784-9939-abbe53f3baf9\",\n                    \"path\": \"2DVector(mode=1)\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"b8e01aae-a9c3-4ea9-9ade-8923eca414ff\",\n                    \"path\": \"<Gamepad>/dpad/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"7e359d14-3b28-4ec9-836a-d64662f05a0e\",\n                    \"path\": \"<Gamepad>/dpad/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"ac3f7d0f-447d-4f07-8b43-5799a109f525\",\n                    \"path\": \"<Gamepad>/dpad/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"a4179b2d-1260-409a-97bc-8179322d1f79\",\n                    \"path\": \"<Gamepad>/dpad/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"9041691b-5024-463a-b032-59d7f10c38b3\",\n                    \"path\": \"<Keyboard>/escape\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Cancel\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"1decef6d-d60a-486d-a7da-b0d20e2b18b3\",\n                    \"path\": \"<Gamepad>/buttonEast\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Cancel\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"10a96123-fa2f-43f5-b596-4ed4c93fd4b3\",\n                    \"path\": \"<Gamepad>/start\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Unpause\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"b8857ec1-9a5c-4cd2-af29-276683c9151e\",\n                    \"path\": \"<Keyboard>/escape\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Unpause\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"23583bb1-6dd5-4287-94bd-3028199fc088\",\n                    \"path\": \"<Mouse>/position\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard&Mouse;KeyboardOrGamepad\",\n                    \"action\": \"MouseMove\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"LeftRight Shoulder\",\n                    \"id\": \"97d06ecb-7982-4ca0-8cc2-3b6ad8c1a4da\",\n                    \"path\": \"1DAxis\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ChangeTab\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"Negative\",\n                    \"id\": \"d5251bc5-8e6d-4a72-ae0d-daf1dfb91ec1\",\n                    \"path\": \"<Gamepad>/leftShoulder\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"ChangeTab\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"Positive\",\n                    \"id\": \"7ef21289-1815-4412-9169-7c38cb932530\",\n                    \"path\": \"<Gamepad>/rightShoulder\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"ChangeTab\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"LeftRight [Keyboard]\",\n                    \"id\": \"f5ee1475-34c9-440e-97c2-81c7ba9165c9\",\n                    \"path\": \"1DAxis\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ChangeTab\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"negative\",\n                    \"id\": \"bffa4ad8-a1e1-492b-bcad-c12571cac8c4\",\n                    \"path\": \"<Keyboard>/t\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"ChangeTab\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"positive\",\n                    \"id\": \"23952932-013c-4b7c-ae49-c5c1fd00f5e8\",\n                    \"path\": \"<Keyboard>/y\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"ChangeTab\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"4306a7b2-67e8-4e85-9264-99218bea9eb4\",\n                    \"path\": \"<Keyboard>/q\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"InventoryActionButton\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"56d69440-226f-4a0e-bdfe-c5009b83d8cd\",\n                    \"path\": \"<Gamepad>/buttonWest\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"InventoryActionButton\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"35b2621b-540f-4596-b465-01509aeb1abd\",\n                    \"path\": \"<Mouse>/leftButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"Click\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"d31f29a9-70b0-46a6-a95a-8392785e17db\",\n                    \"path\": \"<Mouse>/position\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard&Mouse\",\n                    \"action\": \"Point\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"f0675aa2-5361-4e06-a931-2cdce6ca9082\",\n                    \"path\": \"<Mouse>/rightButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"RightClick\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"40812b22-b3cc-47df-9ce6-cafe7aa75194\",\n                    \"path\": \"*/{Submit}\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Submit\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"Gamepad\",\n                    \"id\": \"67ae7bfe-3e5d-4cd5-a72f-9885cfeb5531\",\n                    \"path\": \"2DVector\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"cb286e5c-9df3-47b6-bd47-ddf8793ba74d\",\n                    \"path\": \"<Gamepad>/leftStick/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"b7f48bc3-fe32-4ea1-9c3c-f56a1c44ed88\",\n                    \"path\": \"<Gamepad>/rightStick/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"ff94cc15-e60b-43c5-97f9-24649f412fe1\",\n                    \"path\": \"<Gamepad>/leftStick/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"e11acd3a-2071-4874-856a-7244781e5f5c\",\n                    \"path\": \"<Gamepad>/rightStick/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"ccfeaf5d-d0d9-4a01-8e61-df4e13790407\",\n                    \"path\": \"<Gamepad>/leftStick/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"d659f372-5110-4992-bc9d-4fc3797b31d6\",\n                    \"path\": \"<Gamepad>/rightStick/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"c3256c1e-f0ce-4eb5-8408-795413109627\",\n                    \"path\": \"<Gamepad>/leftStick/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"9042e334-f8b3-47a6-b402-500fe11c23c9\",\n                    \"path\": \"<Gamepad>/rightStick/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"65ab8341-18ca-457b-9d2b-f36f8ac848cd\",\n                    \"path\": \"<Gamepad>/dpad\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"Joystick\",\n                    \"id\": \"424384f8-2fd0-47bd-93e1-f217a4b03b7f\",\n                    \"path\": \"2DVector\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"c57cb9d7-2157-4352-a15b-79f6a1b3b911\",\n                    \"path\": \"<Joystick>/stick/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Joystick\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"974dad09-6c97-4c8c-89f1-893c958e1b79\",\n                    \"path\": \"<Joystick>/stick/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Joystick\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"64d85eb3-ca00-4bbc-967c-c259ccdb4a5b\",\n                    \"path\": \"<Joystick>/stick/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Joystick\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"b7cec2e3-9f06-4c50-83f5-2d8341498f27\",\n                    \"path\": \"<Joystick>/stick/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Joystick\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"Keyboard\",\n                    \"id\": \"0130a7a5-c304-414e-b8d7-bd3f5db033f7\",\n                    \"path\": \"2DVector\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"979ca574-fc98-4d35-9e47-a5258f40003e\",\n                    \"path\": \"<Keyboard>/w\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard&Mouse\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"c996d74d-2ee9-48af-a1ee-7d2122e2f001\",\n                    \"path\": \"<Keyboard>/upArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard&Mouse\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"83a23568-8971-4bbd-866a-ac2bbc1e9e10\",\n                    \"path\": \"<Keyboard>/s\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard&Mouse\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"56560a2e-e901-4bb5-8061-5796ca328497\",\n                    \"path\": \"<Keyboard>/downArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard&Mouse\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"31cc18d0-fc0e-476e-9989-edc489c531f5\",\n                    \"path\": \"<Keyboard>/a\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard&Mouse\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"ef804a9f-b2e5-4da4-92c4-424f39f25e5e\",\n                    \"path\": \"<Keyboard>/leftArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard&Mouse\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"dab0b27a-77b5-4d0a-8d3c-deb8ac27fb33\",\n                    \"path\": \"<Keyboard>/d\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard&Mouse\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"4579dbe7-abf7-4fd3-82d3-fb68f3ddd73e\",\n                    \"path\": \"<Keyboard>/rightArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard&Mouse\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"0c4a1130-8e0c-4035-a7ea-22f8e8e802b8\",\n                    \"path\": \"<Keyboard>/tab\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"CloseInventory\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"f135a32f-88e8-4fc1-807b-4d428a2da2e0\",\n                    \"path\": \"<Gamepad>/buttonNorth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"CloseInventory\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"aa5835ba-5794-4b0d-a9e1-758f1f155560\",\n                    \"path\": \"<Keyboard>/q\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"SaveActionButton\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"b1e73345-2bb0-47b9-8692-54a929aa9516\",\n                    \"path\": \"<Gamepad>/buttonWest\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"SaveActionButton\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"85fed4bd-eeca-4bb2-a0ab-eec73cab776a\",\n                    \"path\": \"<Keyboard>/r\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"ResetActionButton\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"0f41a27d-da4f-4d33-b8cc-9fa543b4e4cf\",\n                    \"path\": \"<Gamepad>/buttonEast\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"ResetActionButton\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                }\n            ]\n        },\n        {\n            \"name\": \"Dialogues\",\n            \"id\": \"53768bd8-c94e-4805-abee-e6c15ca1fa64\",\n            \"actions\": [\n                {\n                    \"name\": \"MoveSelection\",\n                    \"type\": \"Value\",\n                    \"id\": \"321a676a-1117-48f9-87de-5137dbc7ff36\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"StickDeadzone\",\n                    \"interactions\": \"\"\n                },\n                {\n                    \"name\": \"AdvanceDialogue\",\n                    \"type\": \"Button\",\n                    \"id\": \"9ace3f39-c79b-4bbc-ac18-26cafae1f479\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"\",\n                    \"id\": \"7fdec36e-9182-4c02-b692-3025d78c8431\",\n                    \"path\": \"<Keyboard>/space\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"AdvanceDialogue\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"08979c15-12c2-4736-962a-03eec0bff52f\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"Jump\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"79fef163-a828-41ee-a93a-f048723efc24\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"AdvanceDialogue\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"Gamepad Left Stick\",\n                    \"id\": \"e394ce70-6a98-45cb-98ee-3b20d27a398a\",\n                    \"path\": \"2DVector(mode=1)\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"8bc6adce-3a54-42ce-8517-eece88cb661f\",\n                    \"path\": \"<Gamepad>/leftStick/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"5aff7603-0943-4b26-b8cc-d6eac659e263\",\n                    \"path\": \"<Gamepad>/leftStick/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"Gamepad Dpad\",\n                    \"id\": \"acc1b4ce-fbf1-42e8-b5bc-adbd2d6683e7\",\n                    \"path\": \"2DVector(mode=1)\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"e3bf74b2-d43d-4388-9799-ea5cfb9a5f0e\",\n                    \"path\": \"<Gamepad>/dpad/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"3feb6021-6cda-4c4c-8c3a-5759797818b7\",\n                    \"path\": \"<Gamepad>/dpad/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"ff186dd7-80dc-45d5-abed-2a1508fdea05\",\n                    \"path\": \"<Gamepad>/dpad/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"ccaa05f6-5ae3-415e-8aca-2979f97ed110\",\n                    \"path\": \"<Gamepad>/dpad/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"434b8802-4e6f-4fd8-b9a3-29259beb030e\",\n                    \"path\": \"<Gamepad>/leftStick/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"c3b4dc99-5a17-4abf-bd3b-0dff6bee59e5\",\n                    \"path\": \"<Gamepad>/leftStick/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"Keyboard WASD\",\n                    \"id\": \"eb995151-9fec-4a96-982d-35630997a2db\",\n                    \"path\": \"2DVector(mode=1)\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"e7ae5426-fddc-4538-8b11-02f3775e8a94\",\n                    \"path\": \"<Keyboard>/w\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"67eae0cd-5651-4dd3-ae9a-d77e8b6ccfc0\",\n                    \"path\": \"<Keyboard>/s\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"42a182be-4f7a-4b9e-b71f-e40bbfda9d65\",\n                    \"path\": \"<Keyboard>/a\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"86e17316-e711-4701-946b-a1dfbccae2dc\",\n                    \"path\": \"<Keyboard>/d\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"Keyboard Arrows\",\n                    \"id\": \"96e37e7c-b10b-4cd5-bf7e-fde7c8245ecb\",\n                    \"path\": \"2DVector(mode=1)\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"8fe5410a-1366-4abc-98fd-0eb547c66d6c\",\n                    \"path\": \"<Keyboard>/upArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"38e85ec9-d601-4e86-acbe-6f61ff72476a\",\n                    \"path\": \"<Keyboard>/downArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"46038b59-6fc5-4cad-b0c3-78728baa916b\",\n                    \"path\": \"<Keyboard>/leftArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"26ea8a5e-e77d-416c-aa81-28deef164ae9\",\n                    \"path\": \"<Keyboard>/rightArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"MoveSelection\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                }\n            ]\n        },\n        {\n            \"name\": \"Cheats\",\n            \"id\": \"a58ec1e7-2c80-488a-a58c-690c816dd1f7\",\n            \"actions\": [\n                {\n                    \"name\": \"OpenCheatMenu\",\n                    \"type\": \"Button\",\n                    \"id\": \"92c80776-a34c-4bc5-896a-36fddfe5c93d\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\"\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"\",\n                    \"id\": \"c1aafc6a-35bc-409b-a9e6-7ab5681ea9f8\",\n                    \"path\": \"<Gamepad>/rightTrigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"OpenCheatMenu\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"df4ce7ca-8bf4-4389-b9e6-2988b8aa1963\",\n                    \"path\": \"<Gamepad>/leftTrigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"OpenCheatMenu\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"8e8b3a36-9a8d-4480-a51d-66e7fa933cf1\",\n                    \"path\": \"<Keyboard>/c\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"KeyboardOrGamepad\",\n                    \"action\": \"OpenCheatMenu\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                }\n            ]\n        }\n    ],\n    \"controlSchemes\": [\n        {\n            \"name\": \"KeyboardOrGamepad\",\n            \"bindingGroup\": \"KeyboardOrGamepad\",\n            \"devices\": [\n                {\n                    \"devicePath\": \"<Gamepad>\",\n                    \"isOptional\": true,\n                    \"isOR\": false\n                },\n                {\n                    \"devicePath\": \"<Keyboard>\",\n                    \"isOptional\": false,\n                    \"isOR\": false\n                },\n                {\n                    \"devicePath\": \"<Mouse>\",\n                    \"isOptional\": false,\n                    \"isOR\": false\n                }\n            ]\n        }\n    ]\n}");
		asset = inputActionAsset;
		InputActionMap gameplay = asset.FindActionMap("Gameplay", throwIfNotFound: true);
		m_Gameplay = gameplay;
		InputAction gameplay_Move = m_Gameplay.FindAction("Move", throwIfNotFound: true);
		m_Gameplay_Move = gameplay_Move;
		InputAction gameplay_Jump = m_Gameplay.FindAction("Jump", throwIfNotFound: true);
		m_Gameplay_Jump = gameplay_Jump;
		InputAction gameplay_Attack = m_Gameplay.FindAction("Attack", throwIfNotFound: true);
		m_Gameplay_Attack = gameplay_Attack;
		InputAction gameplay_Interact = m_Gameplay.FindAction("Interact", throwIfNotFound: true);
		m_Gameplay_Interact = gameplay_Interact;
		InputAction gameplay_Pause = m_Gameplay.FindAction("Pause", throwIfNotFound: true);
		m_Gameplay_Pause = gameplay_Pause;
		InputAction gameplay_OpenInventory = m_Gameplay.FindAction("OpenInventory", throwIfNotFound: true);
		m_Gameplay_OpenInventory = gameplay_OpenInventory;
		InputAction gameplay_RotateCamera = m_Gameplay.FindAction("RotateCamera", throwIfNotFound: true);
		m_Gameplay_RotateCamera = gameplay_RotateCamera;
		InputAction gameplay_MouseControlCamera = m_Gameplay.FindAction("MouseControlCamera", throwIfNotFound: true);
		m_Gameplay_MouseControlCamera = gameplay_MouseControlCamera;
		InputAction gameplay_Run = m_Gameplay.FindAction("Run", throwIfNotFound: true);
		m_Gameplay_Run = gameplay_Run;
		InputActionMap menus = asset.FindActionMap("Menus", throwIfNotFound: true);
		m_Menus = menus;
		InputAction menus_MoveSelection = m_Menus.FindAction("MoveSelection", throwIfNotFound: true);
		m_Menus_MoveSelection = menus_MoveSelection;
		InputAction menus_Navigate = m_Menus.FindAction("Navigate", throwIfNotFound: true);
		m_Menus_Navigate = menus_Navigate;
		InputAction menus_Submit = m_Menus.FindAction("Submit", throwIfNotFound: true);
		m_Menus_Submit = menus_Submit;
		InputAction menus_Confirm = m_Menus.FindAction("Confirm", throwIfNotFound: true);
		m_Menus_Confirm = menus_Confirm;
		InputAction menus_Cancel = m_Menus.FindAction("Cancel", throwIfNotFound: true);
		m_Menus_Cancel = menus_Cancel;
		InputAction menus_MouseMove = m_Menus.FindAction("MouseMove", throwIfNotFound: true);
		m_Menus_MouseMove = menus_MouseMove;
		InputAction menus_Unpause = m_Menus.FindAction("Unpause", throwIfNotFound: true);
		m_Menus_Unpause = menus_Unpause;
		InputAction menus_ChangeTab = m_Menus.FindAction("ChangeTab", throwIfNotFound: true);
		m_Menus_ChangeTab = menus_ChangeTab;
		InputAction menus_InventoryActionButton = m_Menus.FindAction("InventoryActionButton", throwIfNotFound: true);
		m_Menus_InventoryActionButton = menus_InventoryActionButton;
		InputAction menus_SaveActionButton = m_Menus.FindAction("SaveActionButton", throwIfNotFound: true);
		m_Menus_SaveActionButton = menus_SaveActionButton;
		InputAction menus_ResetActionButton = m_Menus.FindAction("ResetActionButton", throwIfNotFound: true);
		m_Menus_ResetActionButton = menus_ResetActionButton;
		InputAction menus_Click = m_Menus.FindAction("Click", throwIfNotFound: true);
		m_Menus_Click = menus_Click;
		InputAction menus_Point = m_Menus.FindAction("Point", throwIfNotFound: true);
		m_Menus_Point = menus_Point;
		InputAction menus_RightClick = m_Menus.FindAction("RightClick", throwIfNotFound: true);
		m_Menus_RightClick = menus_RightClick;
		InputAction menus_CloseInventory = m_Menus.FindAction("CloseInventory", throwIfNotFound: true);
		m_Menus_CloseInventory = menus_CloseInventory;
		InputActionMap dialogues = asset.FindActionMap("Dialogues", throwIfNotFound: true);
		m_Dialogues = dialogues;
		InputAction dialogues_MoveSelection = m_Dialogues.FindAction("MoveSelection", throwIfNotFound: true);
		m_Dialogues_MoveSelection = dialogues_MoveSelection;
		InputAction dialogues_AdvanceDialogue = m_Dialogues.FindAction("AdvanceDialogue", throwIfNotFound: true);
		m_Dialogues_AdvanceDialogue = dialogues_AdvanceDialogue;
		InputActionMap cheats = asset.FindActionMap("Cheats", throwIfNotFound: true);
		m_Cheats = cheats;
		InputAction cheats_OpenCheatMenu = m_Cheats.FindAction("OpenCheatMenu", throwIfNotFound: true);
		m_Cheats_OpenCheatMenu = cheats_OpenCheatMenu;
	}
}

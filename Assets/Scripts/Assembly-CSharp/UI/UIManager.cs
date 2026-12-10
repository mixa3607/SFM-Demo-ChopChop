using UnityEngine;
using UnityEngine.Localization;

/// <summary>Central UI facade that subscribes to event channels and input events to toggle the dialogue, pause, settings, inventory, popup and cooking screens and to drive game-state transitions.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class UIManager : MonoBehaviour
{
	[SerializeField]
	private MenuSelectionHandler _selectionHandler;

	[SerializeField]
	private UIPopup _popupPanel;

	[SerializeField]
	private UIDialogueManager _dialogueController;

	[SerializeField]
	private UIInventory _inventoryPanel;

	[SerializeField]
	private UIInteraction _interactionPanel;

	/// <summary>Tab-switching UI shown only while the inventory screen is open.</summary>
	[SerializeField]
	private GameObject _switchTabDisplay;

	[SerializeField]
	private UIItemForAnimation _cookingAnimation;

	[SerializeField]
	private UIPause _pauseScreen;

	[SerializeField]
	private UISettingsController _settingScreen;

	[SerializeField]
	private GameStateSO _gameStateManager;

	[SerializeField]
	private MenuSO _mainMenu;

	[SerializeField]
	private InputReader _inputReader;

	[SerializeField]
	private ActorSO _mainProtagonist;

	[SerializeField]
	private VoidEventChannelSO _onSceneReady;

	[SerializeField]
	private DialogueLineChannelSO _openUIDialogueEvent;

	[SerializeField]
	private IntEventChannelSO _closeUIDialogueEvent;

	[SerializeField]
	private VoidEventChannelSO _openInventoryScreenForCookingEvent;

	[SerializeField]
	private ItemEventChannelSO _cookRecipeEvent;

	[SerializeField]
	private InteractionUIEventChannelSO _setInteractionEvent;

	[SerializeField]
	private LoadEventChannelSO _loadMenuEvent;

	[SerializeField]
	private VoidEventChannelSO _onInteractionEndedEvent;

	/// <summary>True when the inventory screen was opened from the cooking flow, selecting the recipe tab and re-raising interaction-ended on close.</summary>
	private bool isForCooking;

	private void OnEnable()
	{
		_onSceneReady.OnEventRaised += ResetUI;
		_openUIDialogueEvent.OnEventRaised += OpenUIDialogue;
		_closeUIDialogueEvent.OnEventRaised += CloseUIDialogue;
		_inputReader.MenuPauseEvent += OpenUIPause;
		_openInventoryScreenForCookingEvent.OnEventRaised += SetInventoryScreenForCooking;
		_setInteractionEvent.OnEventRaised += SetInteractionPanel;
		_inputReader.OpenInventoryEvent += SetInventoryScreen;
		_inventoryPanel.Closed += CloseInventoryScreen;
		_cookRecipeEvent.OnEventRaised += PlayCookingAnimation;
	}

	private void OnDisable()
	{
		_onSceneReady.OnEventRaised -= ResetUI;
		_openUIDialogueEvent.OnEventRaised -= OpenUIDialogue;
		_closeUIDialogueEvent.OnEventRaised -= CloseUIDialogue;
		_inputReader.MenuPauseEvent -= OpenUIPause;
		_openInventoryScreenForCookingEvent.OnEventRaised -= SetInventoryScreenForCooking;
		_setInteractionEvent.OnEventRaised -= SetInteractionPanel;
		_inputReader.OpenInventoryEvent -= SetInventoryScreen;
		_inventoryPanel.Closed -= CloseInventoryScreen;
		_cookRecipeEvent.OnEventRaised -= PlayCookingAnimation;
	}

	/// <summary>Hides every managed UI screen, stops the cooking animation and restores normal time scale when a scene becomes ready.</summary>
	private void ResetUI()
	{
		_dialogueController.gameObject.SetActive(false);
		_inventoryPanel.gameObject.SetActive(false);
		_pauseScreen.gameObject.SetActive(false);
		_interactionPanel.gameObject.SetActive(false);
		_switchTabDisplay.SetActive(false);
		_cookingAnimation.gameObject.SetActive(false);
		Time.timeScale = 1f;
	}

	private void OpenUIDialogue(LocalizedString dialogueLine, ActorSO actor)
	{
		bool isMainProtagonist = actor == _mainProtagonist;
		_dialogueController.SetDialogue(dialogueLine, actor, isMainProtagonist);
		_interactionPanel.gameObject.SetActive(false);
		_dialogueController.gameObject.SetActive(true);
	}

	private void CloseUIDialogue(int dialogueType)
	{
		_selectionHandler.Unselect();
		_dialogueController.gameObject.SetActive(false);
		_onInteractionEndedEvent.OnEventRaised?.Invoke();
	}

	private void OpenUIPause()
	{
		_inputReader.MenuPauseEvent -= OpenUIPause;
		Time.timeScale = 0f;
		_pauseScreen.SettingsScreenOpened += OpenSettingScreen;
		_pauseScreen.BackToMainRequested += ShowBackToMenuConfirmationPopup;
		_pauseScreen.Resumed += CloseUIPause;
		_pauseScreen.gameObject.SetActive(true);
		_inputReader.EnableMenuInput();
		_gameStateManager.UpdateGameState(GameState.Pause);
	}

	private void CloseUIPause()
	{
		Time.timeScale = 1f;
		_inputReader.MenuPauseEvent += OpenUIPause;
		_pauseScreen.SettingsScreenOpened -= OpenSettingScreen;
		_pauseScreen.BackToMainRequested -= ShowBackToMenuConfirmationPopup;
		_pauseScreen.Resumed -= CloseUIPause;
		_pauseScreen.gameObject.SetActive(false);
		_gameStateManager.ResetToPreviousGameState();
		GameState currentGameState = _gameStateManager.CurrentGameState;
		if (currentGameState == GameState.Gameplay || currentGameState == GameState.Combat)
		{
			_inputReader.EnableGameplayInput();
		}
		_selectionHandler.Unselect();
	}

	private void OpenSettingScreen()
	{
		_settingScreen.Closed += CloseSettingScreen;
		_pauseScreen.gameObject.SetActive(false);
		_settingScreen.gameObject.SetActive(true);
	}

	private void CloseSettingScreen()
	{
		_settingScreen.Closed -= CloseSettingScreen;
		_selectionHandler.Unselect();
		_pauseScreen.gameObject.SetActive(true);
		_settingScreen.gameObject.SetActive(false);
	}

	private void ShowBackToMenuConfirmationPopup()
	{
		_pauseScreen.gameObject.SetActive(false);
		_popupPanel.ClosePopupAction += HideBackToMenuConfirmationPopup;
		_popupPanel.ConfirmationResponseAction += BackToMainMenu;
		_inputReader.EnableMenuInput();
		_popupPanel.gameObject.SetActive(true);
		_popupPanel.SetPopup(PopupType.BackToMenu);
	}

	private void BackToMainMenu(bool confirm)
	{
		HideBackToMenuConfirmationPopup();
		if (confirm)
		{
			CloseUIPause();
			_loadMenuEvent.RaiseEvent(_mainMenu);
		}
	}

	private void HideBackToMenuConfirmationPopup()
	{
		_popupPanel.ClosePopupAction -= HideBackToMenuConfirmationPopup;
		_popupPanel.ConfirmationResponseAction -= BackToMainMenu;
		_popupPanel.gameObject.SetActive(false);
		_selectionHandler.Unselect();
		_pauseScreen.gameObject.SetActive(true);
	}

	private void SetInventoryScreenForCooking()
	{
		if (_gameStateManager.CurrentGameState == GameState.Gameplay)
		{
			isForCooking = true;
			_interactionPanel.gameObject.SetActive(false);
			OpenInventoryScreen();
		}
	}

	private void SetInventoryScreen()
	{
		if (_gameStateManager.CurrentGameState == GameState.Gameplay)
		{
			isForCooking = false;
			OpenInventoryScreen();
		}
	}

	/// <summary>Opens the inventory in the recipe or cooking-item tab based on isForCooking, switching to menu input and the Inventory game state.</summary>
	private void OpenInventoryScreen()
	{
		_inputReader.MenuPauseEvent -= OpenUIPause;
		_inputReader.MenuUnpauseEvent -= CloseUIPause;
		_inputReader.MenuCloseEvent += CloseInventoryScreen;
		_inputReader.CloseInventoryEvent += CloseInventoryScreen;
		InventoryTabType selectedTabType = isForCooking ? InventoryTabType.Recipe : InventoryTabType.CookingItem;
		_inventoryPanel.FillInventory(selectedTabType, isForCooking);
		_inventoryPanel.gameObject.SetActive(true);
		_switchTabDisplay.SetActive(true);
		_inputReader.EnableMenuInput();
		_gameStateManager.UpdateGameState(GameState.Inventory);
	}

	private void CloseInventoryScreen()
	{
		_inputReader.MenuPauseEvent += OpenUIPause;
		_inputReader.MenuCloseEvent -= CloseInventoryScreen;
		_inputReader.CloseInventoryEvent -= CloseInventoryScreen;
		_switchTabDisplay.SetActive(false);
		_inventoryPanel.gameObject.SetActive(false);
		if (isForCooking)
		{
			_onInteractionEndedEvent.OnEventRaised?.Invoke();
		}
		_selectionHandler.Unselect();
		_gameStateManager.ResetToPreviousGameState();
		GameState currentGameState = _gameStateManager.CurrentGameState;
		if (currentGameState == GameState.Gameplay || currentGameState == GameState.Combat)
		{
			_inputReader.EnableGameplayInput();
		}
	}

	/// <summary>Fills and shows the interaction panel outside combat; during combat it only hides the panel.</summary>
	private void SetInteractionPanel(bool isOpen, InteractionType interactionType)
	{
		if (_gameStateManager.CurrentGameState == GameState.Combat)
		{
			if (!isOpen)
			{
				_interactionPanel.gameObject.SetActive(isOpen);
			}
			return;
		}
		if (isOpen)
		{
			_interactionPanel.FillInteractionPanel(interactionType);
		}
		_interactionPanel.gameObject.SetActive(isOpen);
	}

	public void PlayCookingAnimation(ItemSO itemToCook)
	{
		CloseInventoryScreen();
		_cookingAnimation.SetItem(itemToCook);
		_cookingAnimation.gameObject.SetActive(true);
		_cookingAnimation.AnimationEnded += StopCookingAnimation;
	}

	public void StopCookingAnimation()
	{
		_cookingAnimation.AnimationEnded -= StopCookingAnimation;
		_cookingAnimation.gameObject.SetActive(false);
	}
}

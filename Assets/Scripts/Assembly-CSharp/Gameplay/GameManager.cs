using UnityEngine;

/// <summary>Session bootstrap: sets gameplay state and starts the quest manager on launch, then grants recipe items whenever the configured narrative event channels fire.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-44-37-689Z-66639b42", Notes = 0)]
public class GameManager : MonoBehaviour
{
	[SerializeField]
	private QuestManagerSO _questManager;

	[SerializeField]
	private GameStateSO _gameState;

	[SerializeField]
	private ItemSO _rockCandyRecipe;

	[SerializeField]
	private ItemSO _sweetDoughRecipe;

	[SerializeField]
	private ItemSO[] _finalRecipes;

	[SerializeField]
	private InventorySO _inventory;

	/// <summary>Raised when the rock candy recipe is unlocked; its handler adds that recipe to the inventory.</summary>
	[SerializeField]
	private VoidEventChannelSO _addRockCandyRecipeEvent;

	/// <summary>Raised when Cerise's memory is restored; its handler grants the sweet dough recipe.</summary>
	[SerializeField]
	private VoidEventChannelSO _cerisesMemoryEvent;

	/// <summary>Raised once the player has decided on the dishes; its handler grants every recipe in _finalRecipes.</summary>
	[SerializeField]
	private VoidEventChannelSO _decideOnDishesEvent;

	private void Start()
	{
		StartGame();
	}

	private void OnEnable()
	{
		_addRockCandyRecipeEvent.OnEventRaised += AddRockCandyRecipe;
		_cerisesMemoryEvent.OnEventRaised += AddSweetDoughRecipe;
		_decideOnDishesEvent.OnEventRaised += AddFinalRecipes;
	}

	private void OnDisable()
	{
		_addRockCandyRecipeEvent.OnEventRaised -= AddRockCandyRecipe;
		_cerisesMemoryEvent.OnEventRaised -= AddSweetDoughRecipe;
		_decideOnDishesEvent.OnEventRaised -= AddFinalRecipes;
	}

	private void AddRockCandyRecipe()
	{
		_inventory.Add(_rockCandyRecipe);
	}

	private void AddSweetDoughRecipe()
	{
		_inventory.Add(_sweetDoughRecipe);
	}

	private void AddFinalRecipes()
	{
		foreach (ItemSO recipe in _finalRecipes)
		{
			_inventory.Add(recipe);
		}
	}

	private void StartGame()
	{
		_gameState.UpdateGameState(GameState.Gameplay);
		_questManager.StartGame();
	}
}

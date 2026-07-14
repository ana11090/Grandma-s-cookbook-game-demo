// GameData.cs
// Global game state manager (Singleton/Autoload)
// Manages all ingredients, recipes, player progress, and game logic
// Access from anywhere: GetNode<GameData>("/root/GameData")

using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using CookingGame.Data;       // For Ingredient, Recipe, CookingMethod
using CookingGame.Systems;    // For DataLoader

namespace CookingGame.Managers
{
	/// <summary>
	/// Global game data manager (Singleton).
	/// Stores all game data and handles core game logic.
	///
	/// To use this from any script:
	/// var gameData = GetNode<GameData>("/root/GameData");
	/// </summary>
	public partial class GameData : Node
	{
		// Gama data (Loaded from JSON) 

		/// <summary>All ingredients defined in the game</summary>
		public List<Ingredient> AllIngredients { get; private set; } = new();

		/// <summary>All cooking methods defined in the game</summary>
		public List<CookingMethod> AllCookingMethods { get; private set; } = new();

		/// <summary>All recipes defined in the game</summary>
		public List<Recipe> AllRecipes { get; private set; } = new();

		// ========== PLAYER PROGRESS ==========

		/// <summary>IDs of ingredients the player has unlocked</summary>
		public HashSet<string> UnlockedIngredientIds { get; private set; } = new();

		/// <summary>IDs of recipes the player has unlocked</summary>
		public HashSet<string> UnlockedRecipeIds { get; private set; } = new();

		/// <summary>Player's current chapter in the story</summary>
		public int CurrentChapter { get; set; } = 1;

		/// <summary>Story triggers the player has completed</summary>
		public HashSet<string> CompletedTriggers { get; private set; } = new();

		// ========== CURRENT SELECTION (During Gameplay) ==========

		/// <summary>Ingredient IDs currently selected by player</summary>
		public List<string> SelectedIngredientIds { get; private set; } = new();

		/// <summary>Cooking method ID currently selected by player</summary>
		public string SelectedCookingMethodId { get; set; } = "";

		/// <summary>Maximum number of ingredients that can be selected (0 = unlimited)</summary>
		[Export] public int MaxIngredientSelection { get; set; } = 0;  // 0 = no limit

		/// <summary>Minimum number of ingredients required to cook</summary>
		[Export] public int MinIngredientSelection { get; set; } = 2;

		// ========== SIGNALS (Events) ==========
		// These notify the UI when something changes

		[Signal]
		public delegate void IngredientSelectedEventHandler(string ingredientId);

		[Signal]
		public delegate void IngredientDeselectedEventHandler(string ingredientId);

		[Signal]
		public delegate void CookingMethodSelectedEventHandler(string cookingMethodId);

		[Signal]
		public delegate void RecipeUnlockedEventHandler(string recipeId);

		[Signal]
		public delegate void SelectionClearedEventHandler();

		// ========== INITIALIZATION ==========

		/// <summary>
		/// Called when GameData is loaded (Autoload).
		/// Loads all JSON data.
		/// </summary>
		public override void _Ready()
		{ 
			GD.Print("GameData Initializing..."); 

			// Load all data from JSON files
			LoadGameData(); 
			// Initialize player progress
			InitializePlayerProgress(); 
			GD.Print(" GameData Ready!"); 
		}

		/// <summary>
		/// Load all game data from JSON files
		/// </summary>
		private void LoadGameData()
		{
			AllIngredients = DataLoader.LoadIngredients();
			AllCookingMethods = DataLoader.LoadCookingMethods();
			AllRecipes = DataLoader.LoadRecipes();

			GD.Print($"\n Loaded: {AllIngredients.Count} ingredients, {AllCookingMethods.Count} cooking methods, {AllRecipes.Count} recipes");
		}

		/// <summary>
		/// Initialize player progress (unlock starting ingredients)
		/// </summary>
		private void InitializePlayerProgress()
		{
			GD.Print("\nbInitializing player progress...");

			// Unlock all ingredients that are unlocked by default
			foreach (var ingredient in AllIngredients)
			{
				if (ingredient.UnlockCondition.UnlockedByDefault)
				{
					UnlockedIngredientIds.Add(ingredient.Id);
					GD.Print($"   ✓ Unlocked: {ingredient.DisplayName}");
				}
			}

			GD.Print($"Total unlocked ingredients: {UnlockedIngredientIds.Count}");
		}

		// ========== INGREDIENT SELECTION ==========

		/// <summary>
		/// Try to select an ingredient. Returns false if can't select.
		/// </summary>
		public bool SelectIngredient(string ingredientId)
		{
			// Already selected?
			if (SelectedIngredientIds.Contains(ingredientId))
			{
				GD.Print($"⚠️ Ingredient '{ingredientId}' already selected");
				return false;
			}

			// Check max selection limit
			if (MaxIngredientSelection > 0 && SelectedIngredientIds.Count >= MaxIngredientSelection)
			{
				GD.Print($"⚠️ Cannot select more than {MaxIngredientSelection} ingredients");
				return false;
			}

			// Is ingredient unlocked?
			if (!UnlockedIngredientIds.Contains(ingredientId))
			{
				GD.Print($"⚠️ Ingredient '{ingredientId}' is not unlocked yet");
				return false;
			}

			// Add to selection
			SelectedIngredientIds.Add(ingredientId);
			GD.Print($"✓ Selected: {ingredientId} (Total: {SelectedIngredientIds.Count})");

			// Notify listeners (UI will update)
			EmitSignal(SignalName.IngredientSelected, ingredientId);

			return true;
		}

		/// <summary>
		/// Deselect an ingredient
		/// </summary>
		public bool DeselectIngredient(string ingredientId)
		{
			if (SelectedIngredientIds.Contains(ingredientId))
			{
				SelectedIngredientIds.Remove(ingredientId);
				GD.Print($"✗ Deselected: {ingredientId}");

				// Notify listeners
				EmitSignal(SignalName.IngredientDeselected, ingredientId);
				return true;
			}

			return false;
		}

		/// <summary>
		/// Toggle ingredient selection (select if not selected, deselect if selected)
		/// </summary>
		public bool ToggleIngredient(string ingredientId)
		{
			if (SelectedIngredientIds.Contains(ingredientId))
			{
				return DeselectIngredient(ingredientId);
			}
			else
			{
				return SelectIngredient(ingredientId);
			}
		}

		/// <summary>
		/// Check if an ingredient is currently selected
		/// </summary>
		public bool IsIngredientSelected(string ingredientId)
		{
			return SelectedIngredientIds.Contains(ingredientId);
		}

		/// <summary>
		/// Clear all selected ingredients and cooking method
		/// </summary>
		public void ClearSelection()
		{
			SelectedIngredientIds.Clear();
			SelectedCookingMethodId = "";
			GD.Print("🗑️ Selection cleared");

			// Notify listeners
			EmitSignal(SignalName.SelectionCleared);
		}

		// ========== COOKING METHOD SELECTION ==========

		/// <summary>
		/// Select a cooking method
		/// </summary>
		public void SelectCookingMethod(string cookingMethodId)
		{
			SelectedCookingMethodId = cookingMethodId;
			GD.Print($"🍳 Cooking method selected: {cookingMethodId}");

			// Notify listeners
			EmitSignal(SignalName.CookingMethodSelected, cookingMethodId);
		}

		// ========== RECIPE MATCHING ==========

		/// <summary>
		/// Find a recipe that matches current selection.
		/// Returns null if no match found.
		/// </summary>
		public Recipe FindMatchingRecipe()
		{
			// Need at least min ingredients
			if (SelectedIngredientIds.Count < MinIngredientSelection)
			{
				GD.Print($"⚠️ Need at least {MinIngredientSelection} ingredients");
				return null;
			}

			// Need a cooking method
			if (string.IsNullOrEmpty(SelectedCookingMethodId))
			{
				GD.Print("⚠️ No cooking method selected");
				return null;
			}

			GD.Print("\n Searching for matching recipe...");
			GD.Print($"   Ingredients: [{string.Join(", ", SelectedIngredientIds)}]");
			GD.Print($"   Cooking Method: {SelectedCookingMethodId}");

			// Check each recipe
			foreach (var recipe in AllRecipes)
			{
				// Skip already unlocked recipes
				if (UnlockedRecipeIds.Contains(recipe.Id))
				{
					continue;
				}

				// Check if selection matches this recipe
				if (recipe.MatchesSelection(SelectedIngredientIds, SelectedCookingMethodId))
				{
					GD.Print($"Match found: {recipe.DisplayName}!");
					return recipe;
				}
			}

			GD.Print("No matching recipe found");
			return null;
		}

		/// <summary>
		/// Submit current selection as a cooking attempt.
		/// Returns the unlocked recipe if successful, null if failed.
		/// </summary>
		public Recipe SubmitAttempt()
		{
			GD.Print("\n" + "=".PadRight(50, '='));
			GD.Print("Cooking");
			GD.Print("=".PadRight(50, '='));

			// Find matching recipe
			var matchedRecipe = FindMatchingRecipe();

			if (matchedRecipe != null)
			{
				//  Unlock the recipe
				UnlockRecipe(matchedRecipe.Id);
				GD.Print($"Recipe unlocked: {matchedRecipe.DisplayName}");
				GD.Print("=".PadRight(50, '=') + "\n");

				// Clear selection for next attempt
				ClearSelection();

				return matchedRecipe;
			}
			else
			{
				// FAILED - no match
				GD.Print("No recipe discovered. Try again!");
				GD.Print("=".PadRight(50, '=') + "\n");

				// Clear selection for next attempt
				ClearSelection();

				return null;
			}
		}

		// ========== UNLOCK SYSTEM ==========

		/// <summary>
		/// Unlock a recipe by ID
		/// </summary>
		public void UnlockRecipe(string recipeId)
		{
			if (!UnlockedRecipeIds.Contains(recipeId))
			{
				UnlockedRecipeIds.Add(recipeId);
				GD.Print($" Recipe unlocked: {recipeId}");

				// Notify listeners
				EmitSignal(SignalName.RecipeUnlocked, recipeId);
			}
		}

		/// <summary>
		/// Unlock an ingredient by ID
		/// </summary>
		public void UnlockIngredient(string ingredientId)
		{
			if (!UnlockedIngredientIds.Contains(ingredientId))
			{
				UnlockedIngredientIds.Add(ingredientId);
				GD.Print($"Ingredient unlocked: {ingredientId}");
			}
		}

		/// <summary>
		/// Check if a recipe is unlocked
		/// </summary>
		public bool IsRecipeUnlocked(string recipeId)
		{
			return UnlockedRecipeIds.Contains(recipeId);
		}

		/// <summary>
		/// Check if an ingredient is unlocked
		/// </summary>
		public bool IsIngredientUnlocked(string ingredientId)
		{
			return UnlockedIngredientIds.Contains(ingredientId);
		}

		// ========== HELPER METHODS ==========

		/// <summary>
		/// Get ingredient by ID
		/// </summary>
		public Ingredient GetIngredient(string ingredientId)
		{
			return AllIngredients.FirstOrDefault(i => i.Id == ingredientId);
		}

		/// <summary>
		/// Get recipe by ID
		/// </summary>
		public Recipe GetRecipe(string recipeId)
		{
			return AllRecipes.FirstOrDefault(r => r.Id == recipeId);
		}

		/// <summary>
		/// Get cooking method by ID
		/// </summary>
		public CookingMethod GetCookingMethod(string cookingMethodId)
		{
			return AllCookingMethods.FirstOrDefault(cm => cm.Id == cookingMethodId);
		}

		/// <summary>
		/// Get all unlocked ingredients
		/// </summary>
		public List<Ingredient> GetUnlockedIngredients()
		{
			return AllIngredients.Where(i => UnlockedIngredientIds.Contains(i.Id)).ToList();
		}

		/// <summary>
		/// Get all unlocked recipes
		/// </summary>
		public List<Recipe> GetUnlockedRecipes()
		{
			return AllRecipes.Where(r => UnlockedRecipeIds.Contains(r.Id)).ToList();
		}
	}
}

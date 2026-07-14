// Recipe.cs
// Represents a recipe that can be unlocked by combining ingredients
// This class maps to the JSON structure in recipes.json

using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace CookingGame.Data
{
	/// <summary>
	/// Represents a recipe in grandma's recipe book.
	/// Each recipe requires specific ingredients and a cooking method to unlock.
	/// Some recipes can be upgraded with additional ingredients.
	/// </summary>
	public  class Recipe
	{
		/// <summary>Unique identifier for this recipe</summary>
		[JsonPropertyName("id")]
		public string Id { get; set; } = "";

		/// <summary>Internal name</summary>
		[JsonPropertyName("name")]
		public string Name { get; set; } = "";

		/// <summary>Name shown to player</summary>
		[JsonPropertyName("display_name")]
		public string DisplayName { get; set; } = "";

		/// <summary>Short description of the recipe</summary>
		[JsonPropertyName("description")]
		public string Description { get; set; } = "";

		/// <summary>Grandma's memory/story associated with this recipe</summary>
		[JsonPropertyName("memory_text")]
		public string MemoryText { get; set; } = "";

		// Recipe requirment

		/// <summary>ID of the required cooking method (cutting_board, oven, pan, etc.)</summary>
		[JsonPropertyName("cooking_method_id")]
		public string CookingMethodId { get; set; } = "";

		/// <summary>List of ingredient IDs required to make this recipe</summary>
		[JsonPropertyName("required_ingredient_ids")]
		public List<string> RequiredIngredientIds { get; set; } = new();

		// Information about the game

		/// <summary>Difficulty level (easy, medium, hard)</summary>
		[JsonPropertyName("difficulty")]
		public string Difficulty { get; set; } = "easy";

		/// <summary>Which chapter this recipe appears in</summary>
		[JsonPropertyName("chapter")]
		public int Chapter { get; set; } = 1;

		// Upgrade recipe

		/// <summary>Can this recipe be upgraded to a better version?</summary>
		[JsonPropertyName("is_upgradable")]
		public bool IsUpgradable { get; set; } = false;

		/// <summary>ID of the upgraded recipe (if upgradable)</summary>
		[JsonPropertyName("upgrade_recipe_id")]
		public string UpgradeRecipeId { get; set; } = "";

		/// <summary>Hint text shown to player about the upgrade</summary>
		[JsonPropertyName("upgrade_hint")]
		public string UpgradeHint { get; set; } = "";

		/// <summary>Ingredient needed to unlock the upgrade</summary>
		[JsonPropertyName("upgrade_required_ingredient")]
		public string UpgradeRequiredIngredient { get; set; } = "";

		/// <summary>Is this recipe an upgrade of another recipe?</summary>
		[JsonPropertyName("is_upgrade_of")]
		public string IsUpgradeOf { get; set; } = "";

		// visuals

		/// <summary>Path to recipe image</summary>
		[JsonPropertyName("image_path")]
		public string ImagePath { get; set; } = "";

		// Matching logic ingredient / cooking method (pan, etc.)

		/// <summary>
		/// Check if the given ingredients and cooking method match this recipe.
		/// Must match EXACTLY - all required ingredients, no more, no less.
		/// </summary>
		/// <param name="selectedIngredientIds">Ingredients the player selected</param>
		/// <param name="selectedCookingMethodId">Cooking method the player selected</param>
		/// <returns>True if this recipe matches the selection</returns>
		public bool MatchesSelection(List<string> selectedIngredientIds, string selectedCookingMethodId)
		{
			// Check cooking method first (quick fail)
			if (selectedCookingMethodId != CookingMethodId)
			{
				return false;
			}

			// Check ingredient count (must be exact)
			if (selectedIngredientIds.Count != RequiredIngredientIds.Count)
			{
				return false;
			}

			// Check if all required ingredients are present
			// Order doesn't matter: [egg, flour, milk] = [milk, egg, flour]
			foreach (string requiredId in RequiredIngredientIds)
			{
				if (!selectedIngredientIds.Contains(requiredId))
				{
					return false; // Missing a required ingredient
				}
			}

			// Check for extra ingredients (shouldn't happen if count matches, but be safe)
			foreach (string selectedId in selectedIngredientIds)
			{
				if (!RequiredIngredientIds.Contains(selectedId))
				{
					return false; // Extra ingredient that shouldn't be there
				}
			}

			return true; // Perfect match
		}

		/// <summary>
		/// Get a human-readable list of required ingredients.
		/// Example: "egg, flour, milk"
		/// </summary>
		public string GetIngredientsList()
		{
			return string.Join(", ", RequiredIngredientIds);
		}

		/// <summary>For debugging - shows recipe info</summary>
		public override string ToString()
		{
			string ingredients = string.Join(", ", RequiredIngredientIds);
			return $"Recipe: {DisplayName} ({CookingMethodId} + {ingredients})";
		}
	}
}

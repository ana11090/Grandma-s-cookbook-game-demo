// DataLoader.cs
// Loads JSON files and converts them to C# objects
// Uses System.Text.Json for parsing

using Godot;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CookingGame.Data;    // For Ingredient, Recipe, CookingMethod classes

namespace CookingGame.Systems
{
	/// <summary>
	/// Loads game data from JSON files.
	/// Handles parsing and converting JSON to C# objects.
	/// </summary>
	public static class DataLoader
	{
		// ========== JSON CONTAINER CLASSES ==========
		// These classes match the structure of our JSON files

		/// <summary>Root object for ingredients.json</summary>
		private class IngredientsFile
		{
			[JsonPropertyName("ingredients")]
			public List<Ingredient> Ingredients { get; set; } = new();
		}

		/// <summary>Root object for cooking_methods.json</summary>
		private class CookingMethodsFile
		{
			[JsonPropertyName("cooking_methods")]
			public List<CookingMethod> CookingMethods { get; set; } = new();
		}

		/// <summary>Root object for recipes.json</summary>
		private class RecipesFile
		{
			[JsonPropertyName("recipes")]
			public List<Recipe> Recipes { get; set; } = new();
		}

		// ========== JSON OPTIONS ==========
		// Configure how JSON is parsed

		private static readonly JsonSerializerOptions JsonOptions = new()
		{
			PropertyNameCaseInsensitive = true,  // Ignore case when matching properties
			ReadCommentHandling = JsonCommentHandling.Skip,  // Allow comments in JSON
			AllowTrailingCommas = true  // Allow trailing commas in arrays
		};

		// ========== LOAD METHODS ==========

		/// <summary>
		/// Load all ingredients from ingredients.json
		/// </summary>
		/// <returns>List of all ingredients in the game</returns>
		public static List<Ingredient> LoadIngredients()
		{
			try
			{
				// Read the JSON file
				string jsonPath = "res://Data/ingredients.json";
				var file = FileAccess.Open(jsonPath, FileAccess.ModeFlags.Read);

				if (file == null)
				{
					GD.PrintErr($"Failed to open {jsonPath}: {FileAccess.GetOpenError()}");
					return new List<Ingredient>();
				}

				string jsonText = file.GetAsText();
				file.Close();

				// Parse JSON
				var ingredientsFile = JsonSerializer.Deserialize<IngredientsFile>(jsonText, JsonOptions);

				if (ingredientsFile == null || ingredientsFile.Ingredients == null)
				{
					GD.PrintErr("Failed to parse ingredients.json");
					return new List<Ingredient>();
				}

				GD.Print($" Loaded {ingredientsFile.Ingredients.Count} ingredients from JSON");

				// Log each ingredient for debugging
				foreach (var ingredient in ingredientsFile.Ingredients)
				{
					GD.Print($"   - {ingredient.DisplayName} ({ingredient.Id})");
				}

				return ingredientsFile.Ingredients;
			}
			catch (Exception ex)
			{
				GD.PrintErr($"Error loading ingredients: {ex.Message}");
				return new List<Ingredient>();
			}
		}

		/// <summary>
		/// Load all cooking methods from cooking_methods.json
		/// </summary>
		/// <returns>List of all cooking methods in the game</returns>
		public static List<CookingMethod> LoadCookingMethods()
		{
			try
			{
				string jsonPath = "res://Data/cooking_methods.json";
				var file = FileAccess.Open(jsonPath, FileAccess.ModeFlags.Read);

				if (file == null)
				{
					GD.PrintErr($"Failed to open {jsonPath}: {FileAccess.GetOpenError()}");
					return new List<CookingMethod>();
				}

				string jsonText = file.GetAsText();
				file.Close();

				var methodsFile = JsonSerializer.Deserialize<CookingMethodsFile>(jsonText, JsonOptions);

				if (methodsFile == null || methodsFile.CookingMethods == null)
				{
					GD.PrintErr("Failed to parse cooking_methods.json");
					return new List<CookingMethod>();
				}

				GD.Print($"Loaded {methodsFile.CookingMethods.Count} cooking methods from JSON");

				foreach (var method in methodsFile.CookingMethods)
				{
					GD.Print($"   - {method.DisplayName} ({method.Id})");
				}

				return methodsFile.CookingMethods;
			}
			catch (Exception ex)
			{
				GD.PrintErr($"Error loading cooking methods: {ex.Message}");
				return new List<CookingMethod>();
			}
		}

		/// <summary>
		/// Load all recipes from recipes.json
		/// </summary>
		/// <returns>List of all recipes in the game</returns>
		public static List<Recipe> LoadRecipes()
		{
			try
			{
				string jsonPath = "res://Data/recipes.json";
				var file = FileAccess.Open(jsonPath, FileAccess.ModeFlags.Read);

				if (file == null)
				{
					GD.PrintErr($"Failed to open {jsonPath}: {FileAccess.GetOpenError()}");
					return new List<Recipe>();
				}

				string jsonText = file.GetAsText();
				file.Close();

				var recipesFile = JsonSerializer.Deserialize<RecipesFile>(jsonText, JsonOptions);

				if (recipesFile == null || recipesFile.Recipes == null)
				{
					GD.PrintErr("Failed to parse recipes.json");
					return new List<Recipe>();
				}

				GD.Print($" Loaded {recipesFile.Recipes.Count} recipes from JSON");

				foreach (var recipe in recipesFile.Recipes)
				{
					string ingredients = string.Join(", ", recipe.RequiredIngredientIds);
					GD.Print($"   - {recipe.DisplayName}: {recipe.CookingMethodId} + [{ingredients}]");
				}

				return recipesFile.Recipes;
			}
			catch (Exception ex)
			{
				GD.PrintErr($"Error loading recipes: {ex.Message}");
				return new List<Recipe>();
			}
		}
	}
}

// Ingredient.cs
// Represents a single ingredient in the game (egg, flour, milk, etc.)
// This class maps to the JSON structure in ingredients.json

using Godot;
using System;
using System.Text.Json.Serialization;

namespace CookingGame.Data
{
	/// <summary>
	/// Represents a single ingredient that can be used in recipes.
	/// Examples: bread, jam, butter, egg, flour, etc.
	/// </summary>
	public  class Ingredient
	{
		/// <summary>Unique identifier (used in code and recipes)</summary>
		[JsonPropertyName("id")]
		public string Id { get; set; } = "";

		/// <summary>Internal name</summary>
		[JsonPropertyName("name")]
		public string Name { get; set; } = "";

		/// <summary>Name shown to player in UI</summary>
		[JsonPropertyName("display_name")]
		public string DisplayName { get; set; } = "";

		/// <summary>Description text</summary>
		[JsonPropertyName("description")]
		public string Description { get; set; } = "";

		/// <summary>Category for organization</summary>
		[JsonPropertyName("category")]
		public string Category { get; set; } = "";

		/// <summary>Path to ingredient icon/image</summary>
		[JsonPropertyName("icon_path")]
		public string IconPath { get; set; } = "";

		// ========== UNLOCK SYSTEM ==========

		/// <summary>When/how this ingredient unlocks in the game</summary>
		[JsonPropertyName("unlock_condition")]
		public UnlockCondition UnlockCondition { get; set; } = new();

		// ========== HELPER METHODS ==========

		/// <summary>
		/// Check if this ingredient should be unlocked based on game state.
		/// </summary>
		/// <param name="currentChapter">Player's current chapter</param>
		/// <param name="completedTriggers">List of completed trigger events</param>
		/// <returns>True if ingredient should be unlocked</returns>
		public bool ShouldBeUnlocked(int currentChapter, System.Collections.Generic.List<string> completedTriggers)
		{
			// Always unlocked by default?
			if (UnlockCondition.UnlockedByDefault)
				return true;

			// Check chapter requirement
			if (currentChapter < UnlockCondition.Chapter)
				return false;

			// Check trigger requirement (if any)
			if (!string.IsNullOrEmpty(UnlockCondition.UnlockTrigger))
			{
				return completedTriggers.Contains(UnlockCondition.UnlockTrigger);
			}

			return true;
		}

		/// <summary>For debugging - shows ingredient info</summary>
		public override string ToString()
		{
			return $"Ingredient: {DisplayName} ({Id})";
		}
	}

	/// <summary>
	/// Defines when and how an ingredient unlocks during gameplay.
	/// </summary>
	public partial class UnlockCondition
	{
		/// <summary>Type of unlock (default, story, achievement, etc.)</summary>
		[JsonPropertyName("type")]
		public string Type { get; set; } = "default";

		/// <summary>Chapter when this ingredient becomes available</summary>
		[JsonPropertyName("chapter")]
		public int Chapter { get; set; } = 1;

		/// <summary>Is this ingredient available from the start?</summary>
		[JsonPropertyName("unlocked_by_default")]
		public bool UnlockedByDefault { get; set; } = true;

		/// <summary>Optional: Specific trigger event needed (e.g., "complete_first_recipe")</summary>
		[JsonPropertyName("unlock_trigger")]
		public string UnlockTrigger { get; set; } = "";
	}
}

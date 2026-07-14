// CookingMethod.cs
// Represents a cooking method/tool (cutting board, oven, pan, pot, etc.)
// This class maps to the JSON structure in cooking_methods.json

using Godot;
using System;
using System.Text.Json.Serialization;

namespace CookingGame.Data
{
	/// <summary>
	/// Represents a cooking method or tool used to prepare recipes.
	/// Examples: Cutting Board, Oven, Pan, Pot, Bowl, etc.
	/// Each recipe requires a specific cooking method.
	/// </summary>
	public  class CookingMethod
	{
		[JsonPropertyName("id")]
		public string Id { get; set; } = "";

		/// <summary>Internal name</summary>
		[JsonPropertyName("name")]
		public string Name { get; set; } = "";

		/// <summary>Name shown to player in UI</summary>
		[JsonPropertyName("display_name")]
		public string DisplayName { get; set; } = "";

		/// <summary>Description of what this cooking method does</summary>
		[JsonPropertyName("description")]
		public string Description { get; set; } = "";

		/// <summary>Path to cooking method icon/image</summary>
		[JsonPropertyName("icon_path")]
		public string IconPath { get; set; } = "";

		// ========== UNLOCK SYSTEM ==========

		/// <summary>Is this cooking method available from the start?</summary>
		[JsonPropertyName("unlocked_by_default")]
		public bool UnlockedByDefault { get; set; } = true;

		// ========== HELPER METHODS ==========

		/// <summary>For debugging - shows cooking method info</summary>
		public override string ToString()
		{
			return $"CookingMethod: {DisplayName} ({Id})";
		}
	}
}

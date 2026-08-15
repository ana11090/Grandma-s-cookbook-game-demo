using Godot;
using System.Collections.Generic;
using CookingGame.Managers;
using CookingGame.Data;

public partial class CookingScene : Control
{
	private GameData _gameData;
	private Dictionary<string, TextureButton> _ingredientButtons = new();
	private Dictionary<string, TextureButton> _methodButtons = new();

	private Label _titleLabel;
	private GridContainer _ingredientsGrid;
	private HBoxContainer _methodsGrid;
	private Label _selectionLabel;
	private Button _cookButton;
	private ColorRect _popupBg;
	private Panel _popup;
	private Label _popupTitle;
	private TextureRect _popupImage;
	private Label _popupDesc;
	private Label _popupMemory;
	private Button _popupClose;

	public override void _Ready()
	{
		_gameData = GetNode<GameData>("/root/GameData");
		BuildUI();
		ConnectSignals();
	}

	private void BuildUI()
	{
		var root = new VBoxContainer();
		root.AnchorRight = 1;
		root.AnchorBottom = 1;
		root.AddThemeConstantOverride("separation", 20);
		AddChild(root);

		_titleLabel = new Label();
		_titleLabel.Text = "Grandma's Recipe Book";
		_titleLabel.HorizontalAlignment = HorizontalAlignment.Center;
		_titleLabel.AddThemeFontSizeOverride("font_size", 40);
		root.AddChild(_titleLabel);

		var ingredientsLabel = new Label();
		ingredientsLabel.Text = "Select Ingredients:";
		ingredientsLabel.AddThemeFontSizeOverride("font_size", 20);
		root.AddChild(ingredientsLabel);

		_ingredientsGrid = new GridContainer();
		_ingredientsGrid.Columns = 3;
		_ingredientsGrid.AddThemeConstantOverride("h_separation", 15);
		_ingredientsGrid.AddThemeConstantOverride("v_separation", 15);
		root.AddChild(_ingredientsGrid);

		foreach (var ing in _gameData.AllIngredients)
		{
			if (!_gameData.IsIngredientUnlocked(ing.Id))
				continue;

			var container = new VBoxContainer();
			container.AddThemeConstantOverride("separation", 5);

			var btn = new TextureButton();
			btn.CustomMinimumSize = new Vector2(128, 128);
			btn.ToggleMode = true;
			btn.StretchMode = TextureButton.StretchModeEnum.KeepAspectCentered;

			if (!string.IsNullOrEmpty(ing.IconPath))
			{
				GD.Print($"Loading ingredient image: {ing.IconPath}");
				var texture = GD.Load<Texture2D>(ing.IconPath);
				if (texture != null)
				{
					GD.Print($"  SUCCESS: Loaded texture for {ing.DisplayName}");
					btn.TextureNormal = texture;
				}
				else
				{
					GD.PrintErr($"  FAILED: Could not load texture for {ing.DisplayName} at {ing.IconPath}");
				}
			}
			else
			{
				GD.PrintErr($"  NO PATH: {ing.DisplayName} has no icon path");
			}

			string ingredientId = ing.Id;
			btn.Toggled += (pressed) => ToggleIngredient(ingredientId, pressed);
			_ingredientButtons[ing.Id] = btn;

			var label = new Label();
			label.Text = ing.DisplayName;
			label.HorizontalAlignment = HorizontalAlignment.Center;

			container.AddChild(btn);
			container.AddChild(label);
			_ingredientsGrid.AddChild(container);
		}

		var methodsLabel = new Label();
		methodsLabel.Text = "Select Cooking Method:";
		methodsLabel.AddThemeFontSizeOverride("font_size", 20);
		root.AddChild(methodsLabel);

		_methodsGrid = new HBoxContainer();
		_methodsGrid.AddThemeConstantOverride("separation", 15);
		root.AddChild(_methodsGrid);

		var btnGroup = new ButtonGroup();

		foreach (var method in _gameData.AllCookingMethods)
		{
			var container = new VBoxContainer();
			container.AddThemeConstantOverride("separation", 5);

			var btn = new TextureButton();
			btn.CustomMinimumSize = new Vector2(128, 128);
			btn.ToggleMode = true;
			btn.ButtonGroup = btnGroup;
			btn.StretchMode = TextureButton.StretchModeEnum.KeepAspectCentered;

			if (!string.IsNullOrEmpty(method.IconPath))
			{
				GD.Print($"Loading cooking method image: {method.IconPath}");
				var texture = GD.Load<Texture2D>(method.IconPath);
				if (texture != null)
				{
					GD.Print($"  SUCCESS: Loaded texture for {method.DisplayName}");
					btn.TextureNormal = texture;
				}
				else
				{
					GD.PrintErr($"  FAILED: Could not load texture for {method.DisplayName} at {method.IconPath}");
				}
			}
			else
			{
				GD.PrintErr($"  NO PATH: {method.DisplayName} has no icon path");
			}

			string methodId = method.Id;
			btn.Toggled += (pressed) => ToggleMethod(methodId, pressed);
			_methodButtons[method.Id] = btn;

			var label = new Label();
			label.Text = method.DisplayName;
			label.HorizontalAlignment = HorizontalAlignment.Center;

			container.AddChild(btn);
			container.AddChild(label);
			_methodsGrid.AddChild(container);
		}

		_selectionLabel = new Label();
		_selectionLabel.Text = "Selected: None";
		_selectionLabel.AddThemeFontSizeOverride("font_size", 18);
		root.AddChild(_selectionLabel);

		_cookButton = new Button();
		_cookButton.Text = "COOK!";
		_cookButton.CustomMinimumSize = new Vector2(250, 70);
		_cookButton.AddThemeFontSizeOverride("font_size", 28);
		_cookButton.Pressed += OnCook;
		root.AddChild(_cookButton);

		BuildPopup();
	}

	private void BuildPopup()
	{
		_popupBg = new ColorRect();
		_popupBg.Color = new Color(0, 0, 0, 0.8f);
		_popupBg.AnchorRight = 1;
		_popupBg.AnchorBottom = 1;
		_popupBg.Visible = false;
		AddChild(_popupBg);

		_popup = new Panel();
		_popup.AnchorLeft = 0.15f;
		_popup.AnchorTop = 0.1f;
		_popup.AnchorRight = 0.85f;
		_popup.AnchorBottom = 0.9f;
		_popupBg.AddChild(_popup);

		var margin = new MarginContainer();
		margin.AddThemeConstantOverride("margin_left", 30);
		margin.AddThemeConstantOverride("margin_top", 30);
		margin.AddThemeConstantOverride("margin_right", 30);
		margin.AddThemeConstantOverride("margin_bottom", 30);
		margin.AnchorRight = 1;
		margin.AnchorBottom = 1;
		_popup.AddChild(margin);

		var vbox = new VBoxContainer();
		vbox.AddThemeConstantOverride("separation", 15);
		margin.AddChild(vbox);

		_popupTitle = new Label();
		_popupTitle.HorizontalAlignment = HorizontalAlignment.Center;
		_popupTitle.AddThemeFontSizeOverride("font_size", 32);
		vbox.AddChild(_popupTitle);

		_popupImage = new TextureRect();
		_popupImage.CustomMinimumSize = new Vector2(200, 200);
		_popupImage.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
		_popupImage.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
		vbox.AddChild(_popupImage);

		_popupDesc = new Label();
		_popupDesc.HorizontalAlignment = HorizontalAlignment.Center;
		_popupDesc.AutowrapMode = TextServer.AutowrapMode.Word;
		_popupDesc.AddThemeFontSizeOverride("font_size", 18);
		vbox.AddChild(_popupDesc);

		_popupMemory = new Label();
		_popupMemory.HorizontalAlignment = HorizontalAlignment.Center;
		_popupMemory.AutowrapMode = TextServer.AutowrapMode.Word;
		_popupMemory.AddThemeFontSizeOverride("font_size", 16);
		vbox.AddChild(_popupMemory);

		_popupClose = new Button();
		_popupClose.Text = "Continue";
		_popupClose.CustomMinimumSize = new Vector2(150, 50);
		_popupClose.Pressed += () => _popupBg.Visible = false;
		vbox.AddChild(_popupClose);
	}

	private void ConnectSignals()
	{
		_gameData.RecipeUnlocked += OnRecipeUnlocked;
		_gameData.SelectionCleared += OnSelectionCleared;
	}

	private void ToggleIngredient(string id, bool pressed)
	{
		if (pressed)
			_gameData.SelectIngredient(id);
		else
			_gameData.DeselectIngredient(id);

		UpdateSelection();
	}

	private void ToggleMethod(string id, bool pressed)
	{
		if (pressed)
			_gameData.SelectCookingMethod(id);

		UpdateSelection();
	}

	private void OnCook()
	{
		_gameData.SubmitAttempt();
	}

	private void OnRecipeUnlocked(string recipeId)
	{
		var recipe = _gameData.GetRecipe(recipeId);
		if (recipe == null) return;

		_popupTitle.Text = $"Recipe Unlocked!\n{recipe.DisplayName}";
		_popupDesc.Text = recipe.Description;
		_popupMemory.Text = $"\"{recipe.MemoryText}\"";

		if (!string.IsNullOrEmpty(recipe.ImagePath))
		{
			var texture = GD.Load<Texture2D>(recipe.ImagePath);
			if (texture != null)
			{
				_popupImage.Texture = texture;
				_popupImage.Visible = true;
			}
			else
			{
				_popupImage.Visible = false;
			}
		}
		else
		{
			_popupImage.Visible = false;
		}

		_popupBg.Visible = true;
	}

	private void OnSelectionCleared()
	{
		foreach (var btn in _ingredientButtons.Values)
			btn.ButtonPressed = false;
		foreach (var btn in _methodButtons.Values)
			btn.ButtonPressed = false;

		UpdateSelection();
	}

	private void UpdateSelection()
	{
		var parts = new List<string>();

		if (_gameData.SelectedIngredientIds.Count > 0)
		{
			var names = new List<string>();
			foreach (var id in _gameData.SelectedIngredientIds)
			{
				var ing = _gameData.GetIngredient(id);
				if (ing != null) names.Add(ing.DisplayName);
			}
			parts.Add($"Ingredients: {string.Join(", ", names)}");
		}

		if (!string.IsNullOrEmpty(_gameData.SelectedCookingMethodId))
		{
			var method = _gameData.GetCookingMethod(_gameData.SelectedCookingMethodId);
			if (method != null)
				parts.Add($"Method: {method.DisplayName}");
		}

		_selectionLabel.Text = parts.Count > 0 ? string.Join(" | ", parts) : "Selected: None";
	}
}

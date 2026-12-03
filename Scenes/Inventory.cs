using Godot;
using CookingGame.Managers;

public partial class Inventory : Control
{
		private GameData _gameData;
		private GridContainer _slots;

		public override void _Ready()
		{
				_gameData = GetNode<GameData>("/root/GameData");
				_slots = GetNode<GridContainer>("Slots");
				FillSlots();
		}

		/// <summary>
		/// Puts each unlocked ingredient's picture into the next slot, in order.
		/// Slots with no ingredient are emptied and can't be clicked.
		/// </summary>
		private void FillSlots()
		{
				var unlocked = _gameData.GetUnlockedIngredients();
				var slotNodes = _slots.GetChildren();

				for (int i = 0; i < slotNodes.Count; i++)
				{
						var slot = (TextureButton)slotNodes[i];

						if (i < unlocked.Count)
						{
								slot.TextureNormal = GD.Load<Texture2D>(unlocked[i].IconPath);
								slot.Disabled = false;
						}
						else
						{
								slot.TextureNormal = null;
								slot.Disabled = true;
						}
				}
		}
}

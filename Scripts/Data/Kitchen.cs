using Godot;
using System;

public partial class Kitchen : Node
{ // ========== TUNABLE SETTINGS ==========
	  // [Export] makes these appear in the Inspector, so they can be changed
	  // while the game is running without editing this file.

	  /// <summary>How fast the camera slides, in pixels per second.</summary>
	  [Export] public float ScrollSpeed { get; set; } = 900.0f;

	  /// <summary>How close to the screen edge the mouse must be to start scrolling, in pixels.</summary>
	  [Export] public float EdgeMargin { get; set; } = 120.0f;

	  // ========== NODE RE

	  private Camera2D _camera;

	  /// <summary>
	  /// Called once when the scene loads. Grabs the Camera2D child node.
	  /// </summary>
	  public override void _Ready()
	  {
			  _camera = GetNode<Camera2D>("Camera2D");
	  }

	  /// <summary>
	  /// Called automatically every single frame.
	  /// 'delta' is how many seconds passed since the previous frame.
	  /// </summary>
	  public override void _Process(double delta)
	  {
			  // Where is the mouse ON THE SCREEN? (0,0) is the top-left of the window,
			  // not of the world. Using the world position here would loop forever.
			  Vector2 mousePos = GetViewport().GetMousePosition();

			  // How big is the visible area? (1920 x 1080 here) - read it rather than
			  // hard-coding, so the code survives a resolution change.
			  Vector2 screenSize = GetViewport().GetVisibleRect().Size;

			  // Which way should we scroll? -1 = left, +1 = right, 0 = stay still.
			  float direction = 0.0f;

			  if (mousePos.X < EdgeMargin)
			  {
					  direction = -1.0f;
			  }
			  else if (mousePos.X > screenSize.X - EdgeMargin)
			  {
					  direction = 1.0f;
			  }

			  // Mouse is in the middle dead zone - nothing to do this frame.
			  if (direction == 0.0f)
			  {
					  return;
			  }

			  // Multiplying by delta makes this frame-rate independent: the camera
			  // travels ScrollSpeed pixels per SECOND, at 30fps or at 144fps.
			  float newX = _camera.Position.X + direction * ScrollSpeed * (float)delta;

			  // Camera limits clamp what is DRAWN, not Position - so clamp it ourselves,
			  // or Position drifts off into the thousands and scrolling back stalls.
			  // Half a screen of margin, because Position is the CENTRE of the view.
			  float halfScreen = screenSize.X * 0.5f;
			  newX = Mathf.Clamp(newX, _camera.LimitLeft + halfScreen, _camera.LimitRight - halfScreen);

			  // Only X changes - the kitchen does not scroll vertically.
			  _camera.Position = new Vector2(newX, _camera.Position.Y);
	  }
}

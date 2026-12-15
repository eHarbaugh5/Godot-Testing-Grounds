using Godot;
using System;

public partial class Script_Player : CharacterBody2D
{
	[Export] public float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		if (direction != Vector2.Zero)
		{
			velocity.X = direction.X * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}



	public void On_Coin_Pickup()
	{
		Speed = Speed * 2;
	}

	public void On_Portal_Enter()
	{

		GlobalPosition = new Vector2(192, 115);

	}

	public void Player_Dies()
	{

		GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile, "res://Scene_old/game_scene.tscn");

	}

}

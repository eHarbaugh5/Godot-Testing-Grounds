using Godot;
using System;

public partial class Fireball : Area2D
{


	public const float Speed = 175.0f;
	Vector2 direction = new Vector2(-1, 0);

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//  body entered signal
		//  += connects it to the function
		BodyEntered += OnBodyEntered;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

		Position += direction * Speed * (float)delta;

	}



	private void OnBodyEntered(Node2D body)
	{

		GD.Print("You Died");


		if (body.IsInGroup("Player"))
		{
			//  call player collect
			body.Call("Player_Dies");
		}

	}


}

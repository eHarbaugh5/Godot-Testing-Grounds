using Godot;
using System;

public partial class Coin_Pickup : Area2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}


	private void OnBodyEntered(Node2D body)
	{
		GD.Print("You HIT the coin");


		if (body.IsInGroup("Player"))
		{
			GD.Print("PLAYER GOT FOUND");

			//  call player collect
			body.Call("On_Coin_Pickup");
		}

		//  remove the coin
		QueueFree();

	}

}

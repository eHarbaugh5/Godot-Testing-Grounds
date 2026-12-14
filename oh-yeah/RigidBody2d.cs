using Godot;
using System;

public partial class RigidBody2d : RigidBody2D
{


	public const float Speed = 600.0f;
	public const float JumpVelocity = -400.0f;

	
	Vector2 velocity = new Vector2(0, 0);
	// Called when the node enters the scene tree for the first time.


	public override void _PhysicsProcess(double delta)
	{
		//  gravity
		

		velocity.X = -Speed;

		ApplyCentralForce(velocity);

	}


	public override void _Ready()
	{
			//  guy lives


	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

		
		


	}
}

using Godot;
using System;

public partial class Jack_Script : RigidBody2D
{


	private float attack_delay = 3.00f;
	private float attack = 0f;

	// [ExportPackedScene] public scene Fireball;
	[Export] public PackedScene Fireball;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

		attack += 1f*(float)delta;
		if (attack >= attack_delay) {

			Node spawnedFireball = Fireball.Instantiate();
			AddChild(spawnedFireball);
			attack = 0.00f;
		}

	}





}

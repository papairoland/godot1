using Godot;
using System;

public partial class Player : CharacterBody2D
{
	public const float Speed = 100f;



	public override void _PhysicsProcess(double delta)
	{
	Vector2 inputDirection = Vector2.Zero;
	
	//jobbra
	if (Input.IsActionPressed("ui-right"));
	inputDirection.X+=1;
	
	//balra
	if (Input.IsActionPressed("ui-left"));
	inputDirection.X-=1;
	//fel
	if (Input.IsActionPressed("ui-up"));
	inputDirection.Y-=1;
	//le
	if (Input.IsActionPressed("ui-down"));
	inputDirection.Y+=1;
	
	Velocity = inputDirection*Speed;
	MoveAndSlide();
	}
}

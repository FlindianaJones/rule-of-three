using Godot;
using System;

enum RollType
{
	None,
	Right,
	Left,
	Back,
	Forward,
	SpinRight,
	SpinLeft
}

public partial class PlayerController : CharacterBody3D
{
	[Export]
	public float MoveSpeed = 6f;

	[Export]
	public float JumpForce = 8f;

	[Export]
	public float Gravity = 25f;

	[Export]
	public Camera3D Camera = null;

	public Node3D Pivot;
	public MeshInstance3D Model;

	[Export]
	public int health = 3;

	[Export]
	public float LookSpeed = 0.1f;

	[Export]
	public float RollSpeed = 3.5f;

 	private RollType Rolling = RollType.None;
	// public Node3D RollPivot;
	public Vector3 RollTarget;
	public Vector3 RollStart;
	public ulong RollStartTime = 0;

	[Signal] // These also have to end in "EventHandler" in order for the magic to happen
	public delegate void OnTakeDamageEventHandler(int hp);

	public AudioStreamPlayer Audio;
	public readonly AudioStream CoinSFX = ResourceLoader.Load<AudioStream>("res://Tutorial/Audio/coin.wav");
	public readonly AudioStream TakeDamageSFX = ResourceLoader.Load<AudioStream>("res://Tutorial/Audio/take_damage.wav");
	
    public override void _Ready()
    {
        Audio = GetNode<AudioStreamPlayer>("AudioStreamPlayer");
		Pivot = GetNode<Node3D>("Pivot");
		Model = GetNode<MeshInstance3D>("Model");
		Input.MouseMode = Input.MouseModeEnum.Captured;
    }


    public override void _Process(double delta)
    {
        if (GlobalPosition.Y < -5)
		{
			GameOver();
		}
    }

    public override void _Input(InputEvent @event)
    {
        if(@event is InputEventMouseMotion eventMouseMotion && Input.MouseMode != Input.MouseModeEnum.Visible)
		{
			this.GlobalRotate(Vector3.Down, Mathf.DegToRad(LookSpeed * eventMouseMotion.ScreenRelative.X));
			Pivot.Rotate(Vector3.Right, Mathf.DegToRad(LookSpeed * -eventMouseMotion.ScreenRelative.Y));
		}
		else if (@event is InputEventMouseButton eventMouseButton && eventMouseButton.ButtonIndex == MouseButton.Left)
		{
			if (Input.MouseMode != Input.MouseModeEnum.Captured)
			{
				Input.MouseMode = Input.MouseModeEnum.Captured;
			}
		}
    }

    public override void _UnhandledKeyInput(InputEvent @event)
	{
		if(Input.IsActionJustPressed("escape_mouse") && Input.MouseMode == Input.MouseModeEnum.Captured)
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
	}


	public override void _PhysicsProcess(double delta)
	{
		// Apply gravity
		double VerticalSpeed = Velocity.Y - Gravity * delta;

		if (IsOnFloor() && Rolling == RollType.None)
		{
			if (Input.IsActionJustPressed("jump")) {
				VerticalSpeed = JumpForce;
			}
			else if (Input.IsActionJustPressed("roll_right"))
			{
				Rolling = RollType.Right;
				RollTarget = new(Model.Rotation.X, Model.Rotation.Y, Model.Rotation.Z - (float)Math.PI / 2);
				RollStart = new(Model.Rotation.X, Model.Rotation.Y, Model.Rotation.Z);
				RollStartTime = Time.GetTicksMsec();
			}
			else if (Input.IsActionJustPressed("roll_left"))
			{
				Rolling = RollType.Left;
				RollTarget = new(Model.Rotation.X, Model.Rotation.Y, Model.Rotation.Z + (float)Math.PI / 2);
				RollStart = new(Model.Rotation.X, Model.Rotation.Y, Model.Rotation.Z);
				RollStartTime = Time.GetTicksMsec();
			}
			else if (Input.IsActionJustPressed("roll_forward"))
			{
				Rolling = RollType.Forward;
				RollTarget = new(Model.Rotation.X - (float)Math.PI / 2, Model.Rotation.Y, Model.Rotation.Z);
				RollStart = new(Model.Rotation.X, Model.Rotation.Y, Model.Rotation.Z);
				RollStartTime = Time.GetTicksMsec();
			}
			else if (Input.IsActionJustPressed("roll_back"))
			{
				Rolling = RollType.Back;
				RollTarget = new(Model.Rotation.X + (float)Math.PI / 2, Model.Rotation.Y, Model.Rotation.Z);
				RollStart = new(Model.Rotation.X, Model.Rotation.Y, Model.Rotation.Z);
				RollStartTime = Time.GetTicksMsec();
			}
			// TODO: Other rolling options go here
		}
		if (Rolling == RollType.None) // rolling is mutually exclusive from normal movement, for now; we'll adjust this if it feels bad
		{
			// Implement Normal Movement
			Vector2 MoveInput =  Input.GetVector("strafe_left", "strafe_right", "move_forward", "move_back").Normalized();
			Vector3 MoveDir = new(MoveInput.X * MoveSpeed * (float)delta, 0, MoveInput.Y * MoveSpeed * (float)delta);
			TranslateObjectLocal(MoveDir);
			Velocity = new(Velocity.X, (float)VerticalSpeed, Velocity.Z);
		} else
		{
			switch(Rolling)
			{
				case RollType.Right:
				case RollType.Left:
					Model.Transform = Model.Transform.Rotated(new(0, 0, 1), (float)Mathf.LerpAngle(RollStart.Z, RollTarget.Z, RollSpeed * delta));
					break;
				case RollType.Back:
				case RollType.Forward:
					Model.Transform = Model.Transform.Rotated(new(1, 0, 0), (float)Mathf.LerpAngle(RollStart.X, RollTarget.X, RollSpeed * delta));
					break;
			}
			if (Time.GetTicksMsec() - RollStartTime > 250)
			{
				Rolling = RollType.None;
				Model.Rotation = RollTarget;
			}
		}

		MoveAndSlide();
	}

	public void TakeDamage(int amount)
	{
		health -= amount;
		PlaySound(TakeDamageSFX);
		EmitSignal(SignalName.OnTakeDamage, health);
		if (health <=0)
		{
			GameOver();
		}
	}

	public void GameOver()
	{
		Input.MouseMode = Input.MouseModeEnum.Visible;
		Callable.From(() => { GetTree().ChangeSceneToFile("res://Scenes/MainMenu.tscn"); }).CallDeferred();
	}


	public void PlaySound(AudioStream sound)
	{
		Audio.Stream = sound;
		Audio.Play();
	}
}

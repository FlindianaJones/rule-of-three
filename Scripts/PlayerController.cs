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
	public Vector3 RollTarget;
	public Vector3 RollStart;
	public ulong RollStartTime = 0;
	// Ugh, I really don't love doing this, but with how transform works (which is obviously best way to accomplish the movement as you roll sides) you can't just rely on a fun equation.
	public double LastRollHeight = 0;
	public bool LeftCheck;
	public bool RightCheck;
	public bool ForwardCheck;
	public bool BackCheck;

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
			else if (Input.IsActionJustPressed("roll_right") && !RightCheck)
			{
				Rolling = RollType.Right;
				RollTarget = new(Model.Rotation.X, Model.Rotation.Y, Model.Rotation.Z - (float)Math.PI / 2);
				RollStart = new(Model.Rotation.X, Model.Rotation.Y, Model.Rotation.Z);
				RollStartTime = Time.GetTicksMsec();
			}
			else if (Input.IsActionJustPressed("roll_left") && !LeftCheck)
			{
				Rolling = RollType.Left;
				RollTarget = new(Model.Rotation.X, Model.Rotation.Y, Model.Rotation.Z + (float)Math.PI / 2);
				RollStart = new(Model.Rotation.X, Model.Rotation.Y, Model.Rotation.Z);
				RollStartTime = Time.GetTicksMsec();
			}
			else if (Input.IsActionJustPressed("roll_forward") && !ForwardCheck)
			{
				Rolling = RollType.Forward;
				RollTarget = new(Model.Rotation.X - (float)Math.PI / 2, Model.Rotation.Y, Model.Rotation.Z);
				RollStart = new(Model.Rotation.X, Model.Rotation.Y, Model.Rotation.Z);
				RollStartTime = Time.GetTicksMsec();
			}
			else if (Input.IsActionJustPressed("roll_back") && !BackCheck)
			{
				Rolling = RollType.Back;
				RollTarget = new(Model.Rotation.X + (float)Math.PI / 2, Model.Rotation.Y, Model.Rotation.Z);
				RollStart = new(Model.Rotation.X, Model.Rotation.Y, Model.Rotation.Z);
				RollStartTime = Time.GetTicksMsec();
			}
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
			double x = Time.GetTicksMsec() - RollStartTime;
			// This is NOT what the math promised; I suspect the math didn't survive contact with floating point precision. (-1.326 would have been what the math indicated)
			// But that led to the roll being imperceptible, so increased by 50% which looked better.
			double height = (-1.989 / 100000) * Mathf.Pow(x - 125, 2) + (1 / Math.Sqrt(2) - 0.5);
			switch(Rolling)
			{
				case RollType.Right:
					TranslateObjectLocal(new(3.5f * (float)delta, (float)(height - LastRollHeight), 0));
					Model.Transform = Model.Transform.Rotated(new(0, 0, 1), (float)Mathf.LerpAngle(RollStart.Z, RollTarget.Z, RollSpeed * delta));
					break;
				case RollType.Left:
					TranslateObjectLocal(new(-3.5f * (float)delta, (float)(height - LastRollHeight), 0));
					Model.Transform = Model.Transform.Rotated(new(0, 0, 1), (float)Mathf.LerpAngle(RollStart.Z, RollTarget.Z, RollSpeed * delta));
					break;
				case RollType.Back:
					TranslateObjectLocal(new(0, (float)(height - LastRollHeight), 3.5f * (float)delta));
					Model.Transform = Model.Transform.Rotated(new(1, 0, 0), (float)Mathf.LerpAngle(RollStart.X, RollTarget.X, RollSpeed * delta));
					break;
				case RollType.Forward:
					TranslateObjectLocal(new(0, (float)(height - LastRollHeight), -3.5f * (float)delta));
					Model.Transform = Model.Transform.Rotated(new(1, 0, 0), (float)Mathf.LerpAngle(RollStart.X, RollTarget.X, RollSpeed * delta));
					break;
			}
			LastRollHeight = height;
			if (Time.GetTicksMsec() - RollStartTime > 250)
			{
				Rolling = RollType.None;
				Model.Rotation = RollTarget;
				LastRollHeight = 0;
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

	public void OnLeftCheckAreaEntered(Area3D area)
	{
		LeftCheck = true;
	}

	public void OnLeftCheckAreaExited(Area3D area)
	{
		LeftCheck = false;
	}

	public void OnLeftCheckBodyEntered(Node3D body)
	{
		LeftCheck = true;
	}

	public void OnLeftCheckBodyExited(Node3D body)
	{
		LeftCheck = false;
	}

	public void OnRightCheckAreaEntered(Area3D area)
	{
		RightCheck = true;
	}

	public void OnRightCheckAreaExited(Area3D area)
	{
		RightCheck = false;
	}

	public void OnRightCheckBodyEntered(Node3D body)
	{
		RightCheck = true;
	}

	public void OnRightCheckBodyExited(Node3D body)
	{
		RightCheck = false;
	}

	public void OnForwardCheckAreaEntered(Area3D area)
	{
		ForwardCheck = true;
	}

	public void OnForwardCheckAreaExited(Area3D area)
	{
		ForwardCheck = false;
	}

	public void OnForwardCheckBodyEntered(Node3D body)
	{
		ForwardCheck = true;
	}

	public void OnForwardCheckBodyExited(Node3D body)
	{
		ForwardCheck = false;
	}

	public void OnBackCheckAreaEntered(Area3D area)
	{
		BackCheck = true;
	}

	public void OnBackCheckAreaExited(Area3D area)
	{
		BackCheck = false;
	}

	public void OnBackCheckBodyEntered(Node3D body)
	{
		BackCheck = true;
	}

	public void OnBackCheckBodyExited(Node3D body)
	{
		BackCheck = false;
	}
}

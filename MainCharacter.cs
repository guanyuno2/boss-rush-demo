using Godot;
using System;

public partial class MainCharacter : CharacterBody2D
{
	private CollisionShape2D _hitbox;
	private Area2D _damageArea;
	private AnimationPlayer _animationPlayer;
	private Sprite2D _sprite;
	private float _baseSpriteScaleX;
	
	public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
	public float moveSpeed = 200f;
	public float jumpForce = -300f;
	private bool isAttacking = false;
	private float attackCooldown = 0f;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Lấy các component con
		_animationPlayer = GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
		_hitbox = GetNodeOrNull<CollisionShape2D>("Hitbox");
		_sprite = GetNodeOrNull<Sprite2D>("Sprite2D");

		if (_sprite != null)
		{
			_baseSpriteScaleX = _sprite.Scale.X;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		// Giảm cooldown tấn công
		if (attackCooldown > 0)
		{
			attackCooldown -= (float)delta;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_sprite == null || _animationPlayer == null)
		{
			return;
		}

		// Lấy input di chuyển (W/A/S/D hoặc Arrow keys)
		float moveDirection = 0f;
		if (Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right))
		{
			moveDirection += 1f;
		}
		if (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left))
		{
			moveDirection -= 1f;
		}
		
		// Thêm trọng lực
		if (!IsOnFloor())
		{
			Velocity += new Vector2(0, gravity * (float)delta);
		}
		else if (Input.IsKeyPressed(Key.Space)) // Space để nhảy
		{
			Velocity = new Vector2(Velocity.X, jumpForce);
		}

		// Di chuyển theo hướng
		Velocity = new Vector2(moveDirection * moveSpeed, Velocity.Y);

		// Xoay sprite theo hướng di chuyển
		if (moveDirection != 0f)
		{
			_sprite.Scale = new Vector2(_baseSpriteScaleX * Mathf.Sign(moveDirection), _sprite.Scale.Y);
		}

		// Phát animation chạy
		if (moveDirection != 0 && IsOnFloor() && !isAttacking)
		{
			_animationPlayer.Play("Run");
		}
		else if (moveDirection == 0 && !isAttacking && IsOnFloor())
		{
			_animationPlayer.Stop();
		}

		// Thực sự di chuyển nhân vật
		MoveAndSlide();
	}

	// Kiểm tra nếu character đang bị va chạm
	public bool IsHitboxOverlapping(Area2D other)
	{
		if (_damageArea == null) return false;
		return _damageArea.OverlapsArea(other);
	}

	// Xử lý tấn công bằng chuột
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
		{
			if (attackCooldown <= 0 && !isAttacking)
			{
				Attack();
				// GetTree().Root.GuiReleaseFocus();
			}
		}
	}

	private void Attack()
	{
		isAttacking = true;
		_animationPlayer.Play("Attack_Light");
		attackCooldown = 0.6f; // Cooldown 0.6 giây
		
		// Kết thúc trạng thái tấn công sau khi animation chạy xong
		GetTree().CreateTimer(0.6).Timeout += () => { isAttacking = false; };
	}

	// Lấy hitbox
	public CollisionShape2D GetHitbox()
	{
		return _hitbox;
	}
}

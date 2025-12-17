using Godot;
using System.Collections.Generic;
using System;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed { get; set; }
	[Export] public float JumpVelocity { get; set; }
	[Export] public float GravityMultiplier { get; set; }

	// [ExportGroup("Animations")]
	// [Export] public SpriteFrames IdleFrame { get; set; }
	// [Export] public SpriteFrames RunFrame { get; set; }
	// [Export] public SpriteFrames JumpFrame { get; set; }
	// [Export] public SpriteFrames FallFrame { get; set; }
	// [Export] public SpriteFrames AttackFrame { get; set; }

	private float _gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
	private AnimatedSprite2D _animatedSprite;
	private Dictionary<string, SpriteFrames> _animationDic;
	private string _currentAnimation = "";
	private bool _isAttacking = false;

	public override void _Ready()
	{
		_animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_animatedSprite.AnimationFinished += OnAnimationFinished;
		// _animationDic = new Dictionary<string, SpriteFrames>
		// {
		// 	["idle"] = IdleFrame,
		// 	["run"] = RunFrame,
		// 	["jump"] = JumpFrame,
		// 	["fall"] = FallFrame,
		// 	["attack"] = AttackFrame,
		// };
	}

	public void OnAnimationFinished()
	{
		if (_animatedSprite.Animation == "attack1")
			_isAttacking = false;
	}

	/// <summary>
	/// 물리 엔진 틱마다 호출
	/// 호출 주기 고정 (60 ticks/sec)
	/// 프레임 레이트와 무관하게 일정한 간격으로 호출
	/// 물리 기반 이동, 충돌, 캐릭터 이동 등 사용
	/// </summary>
	/// <param name="delta"></param>
	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// 공격
		if (Input.IsActionJustPressed("attack"))
			Attack();

		// 중력
		if (!IsOnFloor())
			velocity.Y += _gravity * GravityMultiplier * (float)delta;

		// 공격 상태일 땐 이동/점프 불가능
		// 이동 또는 공중에서 이동 중 공격시 즉시 제자리에서 멈춤
		if (_isAttacking)
		{
			velocity.X = 0;
		}
		else
		{
			// 점프
			if (Input.IsActionJustPressed("jump") && IsOnFloor())
				velocity.Y -= JumpVelocity;

			// 좌우 이동
			float direction = Input.GetAxis("move_left", "move_right");
			velocity.X = direction * Speed;
			ChangeAnimation(velocity);
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	private void ChangeAnimation(Vector2 velocity)
	{
		if (IsOnFloor())
			if (velocity.X == 0)
				_animatedSprite.Animation = "idle";
			else
				_animatedSprite.Animation = "run";
		else
			if (velocity.Y < 0)
				_animatedSprite.Animation = "jump";
			else
				_animatedSprite.Animation = "fall";

		if (velocity.X != 0)
			_animatedSprite.FlipH = velocity.X < 0;

		_animatedSprite.Play();
	}

	private void Attack()
	{
		_isAttacking = true;
		_animatedSprite.Animation = "attack1";
	}
}

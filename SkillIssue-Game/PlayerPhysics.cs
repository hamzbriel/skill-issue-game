using System;
using Microsoft.Xna.Framework;

namespace SkillIssue;

public sealed class PlayerPhysics
{
    private const float MoveSpeed = 105f;
    private const float Gravity = 650f;
    private const float JumpSpeed = -235f;
    private const float MaxFallSpeed = 300f;
    private const float CoyoteTime = 0.1f;
    private const float JumpBuffer = 0.1f;
    private const float JumpCutMultiplier = 0.5f;
    private float _coyoteRemaining;
    private float _jumpBufferRemaining;

    public Vector2 Position { get; set; }
    public Vector2 Velocity { get; private set; }

    public void Reset(Vector2 position)
    {
        Position = position;
        Velocity = Vector2.Zero;
        _coyoteRemaining = 0;
        _jumpBufferRemaining = 0;
    }

    public void Update(float dt, int horizontal, bool jumpPressed, bool jumpReleased, bool grounded)
    {
        _coyoteRemaining = grounded ? CoyoteTime : Math.Max(0f, _coyoteRemaining - dt);
        _jumpBufferRemaining = jumpPressed ? JumpBuffer : Math.Max(0f, _jumpBufferRemaining - dt);

        float vertical = Velocity.Y;
        if (_jumpBufferRemaining > 0f && _coyoteRemaining > 0f)
        {
            vertical = JumpSpeed;
            _jumpBufferRemaining = 0f;
            _coyoteRemaining = 0f;
        }

        if (jumpReleased && vertical < 0f) vertical *= JumpCutMultiplier;
        vertical = Math.Min(vertical + Gravity * dt, MaxFallSpeed);
        Velocity = new Vector2(horizontal * MoveSpeed, vertical);
        Position += Velocity * dt;
    }

    public bool ResolveCollision(Vector2 previousPosition, float dt, Rectangle[] solids)
    {
        var result = SolidCollision.Move(previousPosition, Velocity, dt, solids);
        Position = result.Position;
        Velocity = result.Velocity;
        return result.Grounded;
    }
}

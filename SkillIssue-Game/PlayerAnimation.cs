using System;

namespace SkillIssue;

public enum PlayerAnimationState { Idle, Run, Jump, Fall, Death }

public sealed class PlayerAnimation
{
    private float _elapsed;
    public PlayerAnimationState State { get; private set; } = PlayerAnimationState.Idle;
    public int Frame { get; private set; }

    public void Update(float dt, bool grounded, float velocityX, float velocityY, bool dead)
    {
        var state = dead ? PlayerAnimationState.Death
            : !grounded ? (velocityY < 0 ? PlayerAnimationState.Jump : PlayerAnimationState.Fall)
            : velocityX != 0 ? PlayerAnimationState.Run : PlayerAnimationState.Idle;
        if (state != State)
        {
            State = state;
            _elapsed = 0f;
        }
        else
        {
            _elapsed += dt;
        }

        Frame = state switch
        {
            PlayerAnimationState.Idle => (int)(_elapsed / 0.25f) % 4,
            PlayerAnimationState.Run => (int)(_elapsed / 0.1f) % 6,
            PlayerAnimationState.Death => Math.Min((int)(_elapsed / 0.1f), 3),
            _ => 0
        };
    }
}

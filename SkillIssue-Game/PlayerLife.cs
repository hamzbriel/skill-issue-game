#nullable enable
using System;

namespace SkillIssue;

public sealed class PlayerLife
{
    private const double RespawnDelay = 0.65;
    private double _remaining;

    public int Deaths { get; private set; }
    public bool IsDying { get; private set; }
    public double DeathElapsedSeconds => IsDying ? RespawnDelay - _remaining : 0;

    public bool ResolveFrame(bool lethal, LevelRuntime level, PlayerPhysics player, string cause, string? trapId)
    {
        if (IsDying) return false;
        if (lethal)
        {
            IsDying = true;
            _remaining = RespawnDelay;
            Deaths++;
            level.Events.Publish(new PlayerDiedEvent(level.Id, cause, trapId, Deaths));
            return true;
        }
        level.Update(player.Position);
        return false;
    }

    public bool Update(double dt, LevelRuntime level, PlayerPhysics player)
    {
        if (!double.IsFinite(dt) || dt < 0) throw new ArgumentOutOfRangeException(nameof(dt));
        if (!IsDying) return false;
        _remaining -= dt;
        if (_remaining > 0) return false;
        level.ResetTraps();
        player.Reset(level.RespawnFeet);
        IsDying = false;
        return true;
    }
}

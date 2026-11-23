using System;
using Microsoft.Xna.Framework;

namespace SkillIssue;

public sealed class MovingPlatform
{
    private readonly LevelMovingPlatform _definition;
    private double _phase;
    public MovingPlatform(LevelMovingPlatform definition) { _definition = definition; Reset(); }
    public Rectangle Bounds { get; private set; }
    public void Update(double dt)
    {
        if (!double.IsFinite(dt) || dt < 0) throw new ArgumentOutOfRangeException(nameof(dt));
        _phase = (_phase + dt % _definition.PeriodSeconds) % _definition.PeriodSeconds;
        double fraction = _phase / _definition.PeriodSeconds;
        int x = _definition.Rect.X + (int)Math.Round((fraction <= 0.5 ? fraction * 2 : (1 - fraction) * 2) * _definition.Distance);
        Bounds = new Rectangle(x, _definition.Rect.Y, _definition.Rect.W, _definition.Rect.H);
    }
    public void Reset() { _phase = 0; Bounds = new Rectangle(_definition.Rect.X, _definition.Rect.Y, _definition.Rect.W, _definition.Rect.H); }
}

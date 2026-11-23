using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace SkillIssue;

public enum TrapState { Dormant, Telegraphing, Active, Resolved }

public sealed class TrapStateMachine
{
    private readonly string _triggerType;
    private readonly Rectangle _trigger;
    private readonly double _warningSeconds;
    private readonly double _activeSeconds;
    private double _remaining;

    public TrapStateMachine(string id, string triggerType, Rectangle trigger, double warningSeconds, double activeSeconds)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Trap id is required.", nameof(id));
        if (triggerType != "on_player_enter" && triggerType != "on_player_land" && triggerType != "on_proximity") throw new ArgumentException("Unsupported trigger type.", nameof(triggerType));
        if (trigger.Width <= 0 || trigger.Height <= 0) throw new ArgumentOutOfRangeException(nameof(trigger));
        if (!double.IsFinite(warningSeconds) || warningSeconds < 0) throw new ArgumentOutOfRangeException(nameof(warningSeconds));
        if (!double.IsFinite(activeSeconds) || activeSeconds < 0) throw new ArgumentOutOfRangeException(nameof(activeSeconds));
        Id = id;
        _triggerType = triggerType;
        _trigger = trigger;
        _warningSeconds = warningSeconds;
        _activeSeconds = activeSeconds;
    }

    public string Id { get; }
    public TrapState State { get; private set; }
    public bool InLateWarning => State == TrapState.Telegraphing && _remaining <= _warningSeconds / 2;
    public double ActiveElapsed => State == TrapState.Active || State == TrapState.Resolved ? Math.Clamp(_activeSeconds - _remaining, 0, _activeSeconds) : 0;

    public void Update(double dt, Vector2 previousFeet, Vector2 currentFeet, bool landed)
    {
        if (!double.IsFinite(dt) || dt < 0) throw new ArgumentOutOfRangeException(nameof(dt));
        if (State == TrapState.Dormant)
        {
            bool triggered = _triggerType != "on_player_land"
                ? !Overlaps(previousFeet) && Overlaps(currentFeet)
                : landed && currentFeet.X + SolidCollision.Width / 2f > _trigger.Left && currentFeet.X - SolidCollision.Width / 2f < _trigger.Right &&
                  previousFeet.Y <= _trigger.Bottom && currentFeet.Y >= _trigger.Top && currentFeet.Y <= _trigger.Bottom;
            if (triggered)
            {
                State = TrapState.Telegraphing;
                _remaining = _warningSeconds;
            }
            return;
        }

        if (State == TrapState.Resolved) return;
        _remaining -= dt;
        if (State == TrapState.Telegraphing && _remaining <= 0)
        {
            State = TrapState.Active;
            _remaining += _activeSeconds;
        }
        if (State == TrapState.Active && _remaining <= 0) State = TrapState.Resolved;
    }

    public void Reset()
    {
        State = TrapState.Dormant;
        _remaining = 0;
    }

    private bool Overlaps(Vector2 feet) =>
        feet.X + SolidCollision.Width / 2f > _trigger.Left && feet.X - SolidCollision.Width / 2f < _trigger.Right &&
        feet.Y >= _trigger.Top && feet.Y - SolidCollision.Height < _trigger.Bottom;
}

public sealed class TrapSystem
{
    private readonly TrapStateMachine[] _traps;

    public TrapSystem(params TrapStateMachine[] traps) => _traps = (TrapStateMachine[])traps.Clone();
    public IReadOnlyList<TrapStateMachine> Traps => _traps;

    public void Update(double dt, Vector2 previousFeet, Vector2 currentFeet, bool landed)
    {
        if (!double.IsFinite(dt) || dt < 0) throw new ArgumentOutOfRangeException(nameof(dt));
        foreach (var trap in _traps) trap.Update(dt, previousFeet, currentFeet, landed);
    }

    public void Reset()
    {
        foreach (var trap in _traps) trap.Reset();
    }
}

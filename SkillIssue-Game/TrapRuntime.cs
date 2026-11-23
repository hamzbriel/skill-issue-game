using System;
using Microsoft.Xna.Framework;

namespace SkillIssue;

public sealed class TrapRuntime
{
    private readonly LevelTrap _definition;
    private readonly TrapStateMachine _state;
    private bool _stopped;
    private bool _briefSpike;
    private double _fakeExitReactionRemaining;
    private Rectangle _previousBounds;
    private double _phase;
    private double _previousPhase;
    private double _elapsed;

    public TrapRuntime(LevelTrap definition)
    {
        _definition = definition;
        var rect = definition.Trigger.Rect;
        _state = new TrapStateMachine(definition.Id, (definition.Family is "moving_hazard" or "piston") ? "on_player_enter" : definition.Trigger.Type, new Rectangle(rect.X, rect.Y, rect.W, rect.H), definition.WarningSeconds, definition.ActiveSeconds);
        Bounds = definition.Area;
        _previousBounds = Bounds;
    }

    public string Id => _definition.Id;
    public string Family => _definition.Family;
    public TrapState State => _state.State;
    public bool InLateWarning => _state.InLateWarning;
    public Rectangle Bounds { get; private set; }
    public Rectangle Trigger => new(_definition.Trigger.Rect.X, _definition.Trigger.Rect.Y, _definition.Trigger.Rect.W, _definition.Trigger.Rect.H);
    public int TravelDistance => _definition.Distance;
    public int TravelStart => _definition.Area.X;
    public bool HasHitFloor => _stopped;
    public bool FakeExitReacting => _fakeExitReactionRemaining > 0;
    public bool PlatformCollapsed => Family == "fake_platform" && (State == TrapState.Active || State == TrapState.Resolved);
    public bool HazardActive => (Family == "hidden_spikes" || Family == "fake_coin") && (State == TrapState.Active || _briefSpike);

    public void Update(double dt, Vector2 previousFeet, Vector2 currentFeet, bool landed, Rectangle[] solids)
    {
        _previousBounds = Bounds;
        if (Family is "moving_hazard" or "piston")
        {
            if (!double.IsFinite(dt) || dt < 0) throw new ArgumentOutOfRangeException(nameof(dt));
            _previousPhase = _phase;
            _elapsed = dt;
            _phase = (_phase + dt % _definition.PeriodSeconds) % _definition.PeriodSeconds;
            Bounds = PatrolBounds(_phase);
            return;
        }
        var previousState = State;
        _state.Update(dt, previousFeet, currentFeet, landed);
        if (Family == "fake_exit")
        {
            _fakeExitReactionRemaining = previousState == TrapState.Dormant && State == TrapState.Telegraphing
                ? 0.24 : Math.Max(0, _fakeExitReactionRemaining - dt);
            return;
        }
        _briefSpike = (Family == "hidden_spikes" || Family == "fake_coin") && previousState == TrapState.Telegraphing && State == TrapState.Resolved;
        if (Family is "charge_box" or "phantom_diver")
        {
            var box = _definition.Area;
            double progress = _state.ActiveElapsed / _definition.ActiveSeconds;
            box.X += (int)Math.Round(TravelDistance * progress);
            box.Y += (int)Math.Round(_definition.DropDistance * progress);
            Bounds = box;
            return;
        }
        if (Family != "falling_block" || _stopped || (State != TrapState.Active && State != TrapState.Resolved)) return;
        double desired = Math.Min(_definition.DropDistance, _state.ActiveElapsed * _definition.Speed);
        int targetY = _definition.Area.Y + (int)Math.Floor(desired);
        foreach (var solid in solids)
        {
            if (Bounds.Right <= solid.Left || Bounds.Left >= solid.Right || Bounds.Bottom > solid.Top || (long)targetY + Bounds.Height < solid.Top) continue;
            targetY = Math.Min(targetY, solid.Top - Bounds.Height);
            _stopped = true;
        }
        Bounds = new Rectangle(Bounds.X, targetY, Bounds.Width, Bounds.Height);
    }

    public bool IsLethal(Vector2 previousFeet, Vector2 currentFeet)
    {
        if ((Family is "charge_box" or "phantom_diver") && State != TrapState.Active && !(State == TrapState.Resolved && Bounds != _previousBounds)) return false;
        if (Family == "fake_platform" || Family == "fake_exit" || ((Family == "hidden_spikes" || Family == "fake_coin") && !HazardActive) ||
            (Family == "falling_block" && State != TrapState.Active && State != TrapState.Resolved)) return false;
        if ((Family is "moving_hazard" or "piston") && _elapsed > 0)
        {
            double half = _definition.PeriodSeconds / 2;
            // shortcut: unusually large updates use conservative collision after 256 segments; fixed-step gameplay never reaches this limit.
            if (_elapsed / half > 256)
                return Swept(previousFeet, currentFeet, Rectangle.Union(_definition.Area, PatrolBounds(half)), 0, 0);
            double elapsed = 0, phase = _previousPhase;
            while (elapsed < _elapsed)
            {
                double nextTurn = phase < half ? half - phase : _definition.PeriodSeconds - phase;
                double step = Math.Min(_elapsed - elapsed, nextTurn);
                if (step <= 0) break;
                double endPhase = phase + step;
                var startBounds = PatrolBounds(phase);
                var endBounds = PatrolBounds(endPhase);
                var start = Vector2.Lerp(previousFeet, currentFeet, (float)(elapsed / _elapsed));
                var end = Vector2.Lerp(previousFeet, currentFeet, (float)((elapsed + step) / _elapsed));
                if (Swept(start, end, startBounds, endBounds.X - startBounds.X, endBounds.Y - startBounds.Y)) return true;
                elapsed += step;
                phase = endPhase >= _definition.PeriodSeconds ? 0 : endPhase;
            }
            return false;
        }
        return Swept(previousFeet, currentFeet, _previousBounds, Bounds.X - _previousBounds.X, Bounds.Y - _previousBounds.Y);
    }

    private Rectangle PatrolBounds(double phase)
    {
        double fraction = phase / _definition.PeriodSeconds;
        int offset = (int)Math.Round((fraction <= 0.5 ? fraction * 2 : (1 - fraction) * 2) * TravelDistance);
        var bounds = _definition.Area;
        if (Family == "piston") bounds.Y += offset;
        else bounds.X += offset;
        return bounds;
    }

    private static bool Swept(Vector2 previousFeet, Vector2 currentFeet, Rectangle target, int targetDx, int targetDy)
    {
        float enter = 0f, exit = 1f;
        float dx = currentFeet.X - previousFeet.X - targetDx;
        float dy = currentFeet.Y - previousFeet.Y - targetDy;
        return Sweep(previousFeet.X - 7, previousFeet.X + 7, target.Left, target.Right, dx, ref enter, ref exit) &&
               Sweep(previousFeet.Y - 20, previousFeet.Y, target.Top, target.Bottom, dy, ref enter, ref exit) && enter < exit && exit > 0 && enter < 1;
    }

    private static bool Sweep(float min, float max, float targetMin, float targetMax, float velocity, ref float enter, ref float exit)
    {
        if (velocity == 0) return max > targetMin && min < targetMax;
        float first = (targetMin - max) / velocity;
        float last = (targetMax - min) / velocity;
        if (first > last) (first, last) = (last, first);
        enter = Math.Max(enter, first);
        exit = Math.Min(exit, last);
        return enter < exit;
    }

    public void Reset()
    {
        _state.Reset();
        Bounds = _definition.Area;
        _previousBounds = Bounds;
        _stopped = false;
        _briefSpike = false;
        _fakeExitReactionRemaining = 0;
        _phase = 0;
        _previousPhase = 0;
        _elapsed = 0;
    }
}

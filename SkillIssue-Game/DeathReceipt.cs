#nullable enable
using System;
using System.Collections.Generic;

namespace SkillIssue;

public sealed class DeathReceipt : IDisposable
{
    private const double DisplaySeconds = 3;
    private readonly EventBus _events;
    private readonly HashSet<string> _seenFamilies = new(StringComparer.Ordinal);
    private double _remaining;

    public DeathReceipt(EventBus events) { _events = events; _events.Published += Handle; }
    public string? Cause { get; private set; }
    public int DeathNumber { get; private set; }

    private void Handle(GameEvent gameEvent)
    {
        if (gameEvent is LevelCompletedEvent) { Dismiss(); return; }
        if (gameEvent is not PlayerDiedEvent death) return;
        bool newFamily = death.TrapId is not null && _seenFamilies.Add(death.Cause);
        if (!newFamily && death.DeathNumber != 10 && death.DeathNumber != 25) return;
        Cause = death.Cause switch
        {
            "hidden_spikes" => "HIDDEN SPIKES",
            "fake_platform" => "FAKE PLATFORM",
            "falling_block" => "FALLING BLOCK",
            "fake_coin" => "FAKE COIN",
            "phantom_diver" => "PHANTOM DIVER",
            "charge_box" => "CHARGING BOX",
            "piston" => "PISTON",
            "moving_hazard" => "MOVING HAZARD",
            _ => "FALL"
        };
        DeathNumber = death.DeathNumber;
        _remaining = DisplaySeconds;
    }

    public void Update(double dt)
    {
        if (!double.IsFinite(dt) || dt < 0) throw new ArgumentOutOfRangeException(nameof(dt));
        if (Cause is null) return;
        _remaining -= dt;
        if (_remaining <= 0) Dismiss();
    }

    public void Dismiss() { Cause = null; _remaining = 0; }
    public void Dispose() { _events.Published -= Handle; Dismiss(); }
}

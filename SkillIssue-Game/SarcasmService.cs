#nullable enable
using System;
using System.Collections.Generic;

namespace SkillIssue;

public sealed class SarcasmService : IDisposable
{
    private const double CooldownSeconds = 4;
    private const double DisplaySeconds = 2.5;
    private static readonly Dictionary<string, string[]> Lines = new()
    {
        ["sarcasm.l1.intro"] = new[] { "WELCOME! NOTHING BAD WILL HAPPEN.", "WELCOME BACK. WE MISSED YOU." },
        ["sarcasm.l2.intro"] = new[] { "FREE STUFF! WHAT COULD GO WRONG?" },
        ["sarcasm.l3.intro"] = new[] { "PHYSICS IS MORE OF A SUGGESTION." },
        ["sarcasm.l4.intro"] = new[] { "YOU SEEM UPSET. INTERESTING." },
        ["sarcasm.l5.intro"] = new[] { "FINAL LEVEL. TRY NOT TO EMBARRASS YOURSELF." },
        ["sarcasm.trap.fake_coin"] = new[] { "SUCH A SHINY OPPORTUNITY.", "THAT COIN LOOKS DIFFERENT." },
        ["sarcasm.death.new_coin"] = new[] { "GREEDY, AREN'T WE?" },
        ["sarcasm.trap.fake_platform"] = new[] { "THAT FLOOR SEEMS TRUSTWORTHY.", "SOLID CHOICE. PROBABLY." },
        ["sarcasm.trap.phantom_diver"] = new[] { "THAT STAR BLINKED." },
        ["sarcasm.trap.charge_box"] = new[] { "EXPRESS DELIVERY." },
        ["sarcasm.trap.hidden_spikes"] = new[] { "THE GRASS LOOKS SHARP.", "MIND YOUR STEP." },
        ["sarcasm.trap.falling_block"] = new[] { "LOOK UP. OR DON'T.", "THAT SHADOW IS NORMAL." },
        ["sarcasm.trap.fake_exit"] = new[] { "NICE TRY. THAT IS NOT THE EXIT.", "THE REAL EXIT IS STILL OUT THERE." },
        ["sarcasm.checkpoint"] = new[] { "CHECKPOINT. KEEP YOUR RECEIPT.", "CHECKPOINT. STAMPED AND FILED." },
        ["sarcasm.death.new_spikes"] = new[] { "SHARP OBSERVATION.", "THAT WAS POINTED." },
        ["sarcasm.death.new_fake"] = new[] { "THAT FLOOR HAD COMMITMENT ISSUES.", "THE FLOOR HAS LEFT THE CHAT." },
        ["sarcasm.death.new_block"] = new[] { "LOOK UP. OH, TOO LATE.", "YOUR HEAD FOUND IT." },
        ["sarcasm.death.new"] = new[] { "FIRST TIME? HOW ADORABLE.", "THAT WAS EDUCATIONAL." },
        ["sarcasm.death.repeated"] = new[] { "SAME TRAP. SAME YOU. INCREDIBLE.", "CONSISTENCY IS A SKILL." },
        ["sarcasm.death.generic"] = new[] { "ONE BOB. SLIGHTLY DENTED.", "ANOTHER COPY FOR YOUR RECORDS." },
        ["sarcasm.death.milestone"] = new[] { "A MILESTONE. WE ARE SO PROUD.", "COMMITMENT IS ALSO A SKILL." },
        ["sarcasm.death.new_moving"] = new[] { "THE PATTERN WAS RIGHT THERE.", "TIMING IS A SUGGESTION TOO." },
        ["sarcasm.level.completed"] = new[] { "ACCEPTABLE PERFORMANCE.", "YOU GOT LUCKY." }
    };

    private readonly EventBus _events;
    private readonly HashSet<string> _seenFamilies = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _trapDeaths = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _nextLine = new(StringComparer.Ordinal);
    private double _cooldown;
    private double _remaining;
    private int _priority;
    private string? _lastText;

    public SarcasmService(EventBus events)
    {
        _events = events;
        _events.Published += Handle;
    }

    public string? CurrentKey { get; private set; }
    public string? CurrentText { get; private set; }

    public void Update(double dt)
    {
        if (!double.IsFinite(dt) || dt < 0) throw new ArgumentOutOfRangeException(nameof(dt));
        _cooldown = Math.Max(0, _cooldown - dt);
        _remaining = Math.Max(0, _remaining - dt);
        if (_remaining == 0) { CurrentKey = null; CurrentText = null; _priority = 0; }
    }

    private void Handle(GameEvent gameEvent)
    {
        string key;
        int priority;
        switch (gameEvent)
        {
            case LevelStartedEvent started when started.LevelId == "l1_trust_issues":
                key = "sarcasm.l1.intro"; priority = 1; break;
            case LevelStartedEvent started when started.LevelId == "l2_greed_issues":
                key = "sarcasm.l2.intro"; priority = 1; break;
            case LevelStartedEvent started when started.LevelId == "l3_gravity_issues":
                key = "sarcasm.l3.intro"; priority = 1; break;
            case LevelStartedEvent started when started.LevelId == "l4_anger_issues":
                key = "sarcasm.l4.intro"; priority = 1; break;
            case LevelStartedEvent started when started.LevelId == "l5_skill_issue":
                key = "sarcasm.l5.intro"; priority = 1; break;
            case LevelCompletedEvent:
                key = "sarcasm.level.completed"; priority = 6; break;
            case PlayerDiedEvent death:
                int count = 0;
                if (death.TrapId is not null)
                {
                    _trapDeaths.TryGetValue(death.TrapId, out count);
                    _trapDeaths[death.TrapId] = ++count;
                }
                bool newFamily = death.TrapId is not null && _seenFamilies.Add(death.Cause);
                if (death.DeathNumber == 10 || death.DeathNumber == 25) { key = "sarcasm.death.milestone"; priority = 5; }
                else if (newFamily)
                {
                    key = death.Cause switch
                    {
                        "hidden_spikes" => "sarcasm.death.new_spikes",
                        "fake_platform" => "sarcasm.death.new_fake",
                        "falling_block" => "sarcasm.death.new_block",
                        "fake_coin" => "sarcasm.death.new_coin",
                        "moving_hazard" => "sarcasm.death.new_moving",
                        _ => "sarcasm.death.new"
                    };
                    priority = 4;
                }
                else if (count >= 3) { key = "sarcasm.death.repeated"; priority = 3; }
                else { key = "sarcasm.death.generic"; priority = 2; }
                break;
            case TrapTriggeredEvent triggered:
                key = $"sarcasm.trap.{triggered.Family}"; priority = 1; break;
            case CheckpointReachedEvent:
                key = "sarcasm.checkpoint"; priority = 1; break;
            default: return;
        }

        if (!Lines.TryGetValue(key, out var choices) || (CurrentText is not null && priority <= _priority) || (_cooldown > 0 && priority < 4)) return;
        _nextLine.TryGetValue(key, out int index);
        int selected = index % choices.Length;
        if (choices[selected] == _lastText) selected = (selected + 1) % choices.Length;
        if (choices[selected] == _lastText) return;
        CurrentKey = key;
        CurrentText = choices[selected];
        _lastText = CurrentText;
        _nextLine[key] = selected + 1;
        _remaining = DisplaySeconds;
        _cooldown = CooldownSeconds;
        _priority = priority;
    }

    public void Dispose() => _events.Published -= Handle;
}

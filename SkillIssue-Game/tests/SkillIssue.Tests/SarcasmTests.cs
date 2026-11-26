namespace SkillIssue.Tests;

public class SarcasmTests
{
    [Fact]
    public void MilestoneCommentYieldsToLevelCompletion()
    {
        var events = new EventBus();
        using var sarcasm = new SarcasmService(events);
        events.Publish(new PlayerDiedEvent("l1", "fall", null, 10));
        Assert.Equal("sarcasm.death.milestone", sarcasm.CurrentKey);
        events.Publish(new LevelCompletedEvent("l1"));
        Assert.Equal("sarcasm.level.completed", sarcasm.CurrentKey);
    }

    [Fact]
    public void LevelOneStartsWithWelcomeToast()
    {
        var events = new EventBus();
        using var sarcasm = new SarcasmService(events);
        events.Publish(new LevelStartedEvent("l1_trust_issues"));
        Assert.Equal("sarcasm.l1.intro", sarcasm.CurrentKey);
        Assert.Equal("WELCOME! NOTHING BAD WILL HAPPEN.", sarcasm.CurrentText);
    }

    [Fact]
    public void ImportantEventsReplaceLowerPriorityAndCompletionBypassesCooldown()
    {
        var events = new EventBus();
        using var sarcasm = new SarcasmService(events);
        events.Publish(new TrapTriggeredEvent("level", "spike_1", "hidden_spikes"));
        Assert.Equal("sarcasm.trap.hidden_spikes", sarcasm.CurrentKey);
        events.Publish(new PlayerDiedEvent("level", "hidden_spikes", "spike_1", 1));
        Assert.Equal("sarcasm.death.new_spikes", sarcasm.CurrentKey);
        events.Publish(new CheckpointReachedEvent("level", "cp_1"));
        Assert.Equal("sarcasm.death.new_spikes", sarcasm.CurrentKey);
        events.Publish(new LevelCompletedEvent("level"));
        Assert.Equal("sarcasm.level.completed", sarcasm.CurrentKey);
        Assert.False(string.IsNullOrWhiteSpace(sarcasm.CurrentText));
    }

    [Fact]
    public void CooldownSuppressesSpamAndSuccessiveShownLinesDiffer()
    {
        var events = new EventBus();
        using var sarcasm = new SarcasmService(events);
        events.Publish(new TrapTriggeredEvent("level", "trap_1", "fake_platform"));
        string first = sarcasm.CurrentText!;
        events.Publish(new TrapTriggeredEvent("level", "trap_2", "fake_platform"));
        Assert.Equal(first, sarcasm.CurrentText);
        sarcasm.Update(4.1);
        Assert.Null(sarcasm.CurrentText);
        events.Publish(new TrapTriggeredEvent("level", "trap_2", "fake_platform"));
        Assert.NotEqual(first, sarcasm.CurrentText);
    }

    [Fact]
    public void ThirdDeathOnSameTrapUsesRepeatedDeathContext()
    {
        var events = new EventBus();
        using var sarcasm = new SarcasmService(events);
        events.Publish(new PlayerDiedEvent("level", "hidden_spikes", "spike_1", 1));
        sarcasm.Update(4.1);
        events.Publish(new PlayerDiedEvent("level", "hidden_spikes", "spike_1", 2));
        sarcasm.Update(4.1);
        events.Publish(new PlayerDiedEvent("level", "hidden_spikes", "spike_1", 3));
        Assert.Equal("sarcasm.death.repeated", sarcasm.CurrentKey);
    }

    [Fact]
    public void DisposedServiceStopsReceivingEvents()
    {
        var events = new EventBus();
        var sarcasm = new SarcasmService(events);
        sarcasm.Dispose();
        events.Publish(new LevelCompletedEvent("level"));
        Assert.Null(sarcasm.CurrentText);
    }
}

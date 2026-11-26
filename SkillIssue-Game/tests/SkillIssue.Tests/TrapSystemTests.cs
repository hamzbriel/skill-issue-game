using Microsoft.Xna.Framework;

namespace SkillIssue.Tests;

public class TrapSystemTests
{
    private static TrapStateMachine Create(string id = "trap", string trigger = "on_player_enter", double warning = 0.25, double active = 0.15) =>
        new(id, trigger, new Rectangle(40, 40, 16, 16), warning, active);

    [Fact]
    public void EnterTriggersWarningBeforeActiveAndResolved()
    {
        var trap = Create();
        trap.Update(1d / 60, new Vector2(20, 56), new Vector2(40, 56), false);
        Assert.Equal(TrapState.Telegraphing, trap.State);
        trap.Update(0.2, new Vector2(40, 56), new Vector2(40, 56), false);
        Assert.Equal(TrapState.Telegraphing, trap.State);
        trap.Update(0.06, new Vector2(40, 56), new Vector2(40, 56), false);
        Assert.Equal(TrapState.Active, trap.State);
        trap.Update(0.15, new Vector2(40, 56), new Vector2(40, 56), false);
        Assert.Equal(TrapState.Resolved, trap.State);
    }

    [Fact]
    public void LandingOnTopEdgeTriggersButStandingDoesNot()
    {
        var trap = Create(trigger: "on_player_land");
        trap.Update(1d / 60, new Vector2(48, 39), new Vector2(48, 40), false);
        Assert.Equal(TrapState.Dormant, trap.State);
        trap.Update(1d / 60, new Vector2(48, 39), new Vector2(48, 40), true);
        Assert.Equal(TrapState.Telegraphing, trap.State);
    }

    [Fact]
    public void StartingInsideDoesNotActivateEnterTrigger()
    {
        var trap = Create();
        trap.Update(1d / 60, new Vector2(48, 56), new Vector2(48, 56), false);
        Assert.Equal(TrapState.Dormant, trap.State);
        trap.Update(1d / 60, new Vector2(48, 56), new Vector2(20, 56), false);
        trap.Update(1d / 60, new Vector2(20, 56), new Vector2(48, 56), false);
        Assert.Equal(TrapState.Telegraphing, trap.State);
    }

    [Fact]
    public void EnterTriggerDetectsWalkingOntoItsTopEdge()
    {
        var trap = Create();
        trap.Update(1d / 60, new Vector2(20, 40), new Vector2(40, 40), false);
        Assert.Equal(TrapState.Telegraphing, trap.State);
    }

    [Fact]
    public void SystemResetsAllIndependentTrapStatesAndTimers()
    {
        var first = Create("first");
        var second = Create("second", "on_player_land");
        var system = new TrapSystem(first, second);
        system.Update(0.01, new Vector2(20, 56), new Vector2(48, 56), false);
        system.Update(0.1, new Vector2(48, 56), new Vector2(48, 56), false);
        Assert.Equal(TrapState.Telegraphing, first.State);
        Assert.Equal(TrapState.Dormant, second.State);
        system.Reset();
        Assert.Equal(TrapState.Dormant, first.State);
        Assert.Equal(TrapState.Dormant, second.State);
        system.Update(0.01, new Vector2(20, 56), new Vector2(48, 56), false);
        system.Update(0.2, new Vector2(48, 56), new Vector2(48, 56), false);
        Assert.Equal(TrapState.Telegraphing, first.State);
    }

    [Fact]
    public void LargeAndZeroDurationsProgressWithoutLoopingForever()
    {
        var trap = Create(warning: 0, active: 0);
        trap.Update(0.01, new Vector2(20, 56), new Vector2(48, 56), false);
        Assert.Equal(TrapState.Telegraphing, trap.State);
        trap.Update(1, new Vector2(48, 56), new Vector2(48, 56), false);
        Assert.Equal(TrapState.Resolved, trap.State);
    }

    [Fact]
    public void TimingIsDeterministicAcrossUpdatePartitions()
    {
        var whole = Create();
        var split = Create();
        var outside = new Vector2(20, 56);
        var inside = new Vector2(48, 56);
        whole.Update(0.01, outside, inside, false);
        split.Update(0.01, outside, inside, false);
        whole.Update(0.3, inside, inside, false);
        split.Update(0.1, inside, inside, false);
        split.Update(0.2, inside, inside, false);
        Assert.Equal(TrapState.Active, whole.State);
        Assert.Equal(whole.State, split.State);
        whole.Update(0.11, inside, inside, false);
        split.Update(0.11, inside, inside, false);
        Assert.Equal(TrapState.Resolved, whole.State);
        Assert.Equal(whole.State, split.State);
    }

    [Fact]
    public void RejectsInvalidTriggerAndDurations()
    {
        Assert.Throws<ArgumentException>(() => Create(trigger: "unknown"));
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(warning: -0.1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(active: double.PositiveInfinity));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void RejectsInvalidDeltaTime(double dt)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Create().Update(dt, Vector2.Zero, Vector2.Zero, false));
    }
}

namespace SkillIssue.Tests;

public class DeathReceiptTests
{
    [Fact]
    public void OnlyNewTrapFamiliesOrMilestonesShowAndReceiptCanBeDismissed()
    {
        var events = new EventBus();
        using var receipt = new DeathReceipt(events);
        events.Publish(new PlayerDiedEvent("l1", "hidden_spikes", "spike", 1));
        Assert.Equal("HIDDEN SPIKES", receipt.Cause);
        receipt.Dismiss();
        events.Publish(new PlayerDiedEvent("l1", "hidden_spikes", "spike", 2));
        Assert.Null(receipt.Cause);
        events.Publish(new PlayerDiedEvent("l1", "fall", null, 10));
        Assert.Equal("FALL", receipt.Cause);
        Assert.Equal(10, receipt.DeathNumber);
        receipt.Update(3.1);
        Assert.Null(receipt.Cause);
        events.Publish(new PlayerDiedEvent("l1", "fall", null, 11));
        Assert.Null(receipt.Cause);
        events.Publish(new PlayerDiedEvent("l1", "falling_block", "block", 12));
        Assert.Equal("FALLING BLOCK", receipt.Cause);
    }

    [Fact]
    public void CompletionAndDisposalClearOrStopReceipts()
    {
        var events = new EventBus();
        var receipt = new DeathReceipt(events);
        events.Publish(new PlayerDiedEvent("l1", "fall", null, 25));
        Assert.NotNull(receipt.Cause);
        events.Publish(new LevelCompletedEvent("l1"));
        Assert.Null(receipt.Cause);
        receipt.Dispose();
        events.Publish(new PlayerDiedEvent("l1", "fall", null, 10));
        Assert.Null(receipt.Cause);
    }

    [Fact]
    public void ReceiptDoesNotDelayCheckpointRespawn()
    {
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "level-valid.json"));
        var level = new LevelRuntime(LevelLoader.Parse(json));
        using var receipt = new DeathReceipt(level.Events);
        var player = new PlayerPhysics { Position = level.SpawnFeet };
        var life = new PlayerLife();
        Assert.True(life.ResolveFrame(true, level, player, "hidden_spikes", "spike"));
        Assert.NotNull(receipt.Cause);
        Assert.True(life.Update(0.65, level, player));
        Assert.False(life.IsDying);
        Assert.NotNull(receipt.Cause);
    }
}

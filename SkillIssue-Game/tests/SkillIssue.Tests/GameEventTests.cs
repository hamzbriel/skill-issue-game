using Microsoft.Xna.Framework;
using System.Text.Json.Nodes;

namespace SkillIssue.Tests;

public class GameEventTests
{
    private static LevelRuntime LoadRoom() => new(LevelLoader.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Content", "test_room.json"))));

    [Fact]
    public void RuntimePublishesTrapCheckpointAndCompletionOnlyOnTransitions()
    {
        var level = LoadRoom();
        var seen = new List<GameEvent>();
        level.Events.Published += seen.Add;
        level.UpdateTraps(0.01, new Vector2(350, 160), new Vector2(370, 160), false);
        level.UpdateTraps(0.1, new Vector2(370, 160), new Vector2(370, 160), false);
        level.Update(new Vector2(320, 160));
        level.Update(new Vector2(320, 160));
        level.Update(new Vector2(568, 160));
        level.Update(new Vector2(568, 160));
        Assert.Collection(seen,
            item => Assert.Equal("spikes_01", Assert.IsType<TrapTriggeredEvent>(item).TrapId),
            item => Assert.Equal("checkpoint_01", Assert.IsType<CheckpointReachedEvent>(item).CheckpointId),
            item => Assert.IsType<LevelCompletedEvent>(item));
    }

    [Fact]
    public void DeathEventIncludesCauseAndIsPublishedOncePerLife()
    {
        var level = LoadRoom();
        var life = new PlayerLife();
        var player = new PlayerPhysics { Position = new Vector2(408, 160) };
        var seen = new List<GameEvent>();
        level.Events.Published += seen.Add;
        Assert.True(life.ResolveFrame(true, level, player, "hidden_spikes", "spikes_01"));
        Assert.False(life.ResolveFrame(true, level, player, "hidden_spikes", "spikes_01"));
        var death = Assert.IsType<PlayerDiedEvent>(Assert.Single(seen));
        Assert.Equal("hidden_spikes", death.Cause);
        Assert.Equal("spikes_01", death.TrapId);
        Assert.Equal(1, death.DeathNumber);
    }

    [Fact]
    public void OverlappingCheckpointsDoNotPublishRepeatedEvents()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "level-valid.json");
        var root = JsonNode.Parse(File.ReadAllText(path))!;
        root["traps"] = new JsonArray();
        var checkpoint = root["checkpoints"]![0]!.DeepClone();
        checkpoint["id"] = "cp_02";
        root["checkpoints"]!.AsArray().Add(checkpoint);
        var level = new LevelRuntime(LevelLoader.Parse(root.ToJsonString()));
        var seen = new List<GameEvent>();
        level.Events.Published += seen.Add;
        level.Update(new Vector2(48, 64));
        level.Update(new Vector2(48, 64));
        Assert.Equal("cp_02", Assert.IsType<CheckpointReachedEvent>(Assert.Single(seen)).CheckpointId);
    }

    [Fact]
    public void ActualSpikeContactProducesContextualDeathMessage()
    {
        var level = LoadRoom();
        using var sarcasm = new SarcasmService(level.Events);
        level.UpdateTraps(0.01, new Vector2(350, 160), new Vector2(370, 160), false);
        level.UpdateTraps(0.4, new Vector2(370, 160), new Vector2(408, 160), false);
        var position = new Vector2(408, 160);
        var trap = Assert.IsType<TrapRuntime>(level.FindLethalTrap(position, position));
        var life = new PlayerLife();
        life.ResolveFrame(true, level, new PlayerPhysics { Position = position }, trap.Family, trap.Id);
        Assert.Equal("sarcasm.death.new_spikes", sarcasm.CurrentKey);
    }
}

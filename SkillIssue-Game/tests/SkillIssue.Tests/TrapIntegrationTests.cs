using System.Text.Json.Nodes;
using Microsoft.Xna.Framework;

namespace SkillIssue.Tests;

public class TrapIntegrationTests
{
    [Fact]
    public void FakeExitDoesNotCompleteOrKillAndRealExitCompletesOnce()
    {
        var root = JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "level-valid.json")))!;
        var item = root["traps"]![0]!;
        item["family"] = "fake_exit";
        item["trigger"] = JsonNode.Parse("{\"type\":\"on_player_enter\",\"rect\":{\"x\":64,\"y\":32,\"w\":16,\"h\":32}}");
        item["params"] = JsonNode.Parse("{}");
        var level = new LevelRuntime(LevelLoader.Parse(root.ToJsonString()));
        int completions = 0;
        level.Events.Published += e => { if (e is LevelCompletedEvent) completions++; };
        var start = new Vector2(48, 64);
        var fake = new Vector2(72, 64);
        level.UpdateTraps(0.016, start, fake, false);
        level.Update(fake);
        Assert.False(level.Completed);
        Assert.False(level.IsLethal(start, fake));
        Assert.Equal(0, completions);
        Assert.Equal(TrapState.Telegraphing, level.Traps[0].State);
        level.ResetTraps();
        Assert.Equal(TrapState.Dormant, level.Traps[0].State);
        level.Update(new Vector2(104, 64));
        level.Update(new Vector2(104, 64));
        Assert.True(level.Completed);
        Assert.Equal(1, completions);
    }

    [Fact]
    public void FakeExitMustBeFarEnoughFromRealExitToPreventSimultaneousContact()
    {
        var root = JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "level-valid.json")))!;
        var item = root["traps"]![0]!;
        item["family"] = "fake_exit";
        item["trigger"] = JsonNode.Parse("{\"type\":\"on_player_enter\",\"rect\":{\"x\":80,\"y\":32,\"w\":16,\"h\":32}}");
        item["params"] = JsonNode.Parse("{}");
        Assert.Contains("too close", Assert.Throws<LevelFormatException>(() => LevelLoader.Parse(root.ToJsonString())).Message, StringComparison.OrdinalIgnoreCase);
    }
    [Fact]
    public void FakeCoinWarnsBeforeHazardAndRestoresOnReset()
    {
        var root = JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "level-valid.json")))!;
        var item = root["traps"]![0]!;
        item["family"] = "fake_coin";
        item["trigger"] = JsonNode.Parse("{\"type\":\"on_proximity\",\"rect\":{\"x\":64,\"y\":32,\"w\":16,\"h\":32}}");
        item["params"] = JsonNode.Parse("{\"warningSeconds\":0.25,\"activeSeconds\":0.5,\"hazardRect\":{\"x\":80,\"y\":48,\"w\":16,\"h\":16}}");
        var level = new LevelRuntime(LevelLoader.Parse(root.ToJsonString()));
        var safe = new Vector2(48, 64);
        var danger = new Vector2(88, 64);
        level.UpdateTraps(0.01, safe, new Vector2(72, 64), false);
        Assert.False(level.IsLethal(danger, danger));
        level.UpdateTraps(0.3, danger, danger, false);
        Assert.True(level.IsLethal(danger, danger));
        level.UpdateTraps(0.5, danger, danger, false);
        Assert.False(level.IsLethal(danger, danger));
        level.ResetTraps();
        Assert.Equal(TrapState.Dormant, level.Traps[0].State);
    }

    [Fact]
    public void MovingHazardMovesPeriodicallyAndResetRestoresPhase()
    {
        var root = JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "level-valid.json")))!;
        var item = root["traps"]![0]!;
        item["family"] = "moving_hazard";
        item["trigger"] = JsonNode.Parse("{\"type\":\"on_timer\",\"rect\":{\"x\":64,\"y\":16,\"w\":8,\"h\":8}}");
        item["params"] = JsonNode.Parse("{\"hazardRect\":{\"x\":64,\"y\":16,\"w\":8,\"h\":8},\"distance\":32,\"periodSeconds\":2}");
        var level = new LevelRuntime(LevelLoader.Parse(root.ToJsonString()));
        var away = new Vector2(24, 64);
        level.UpdateTraps(1, away, away, false);
        Assert.Equal(96, level.Traps[0].Bounds.X);
        level.UpdateTraps(1, away, away, false);
        Assert.Equal(64, level.Traps[0].Bounds.X);
        level.UpdateTraps(0.5, away, away, false);
        level.ResetTraps();
        Assert.Equal(64, level.Traps[0].Bounds.X);
        level.UpdateTraps(0.5, away, away, false);
        Assert.Equal(80, level.Traps[0].Bounds.X);
    }

    [Fact]
    public void MovingHazardDetectsCollisionWhenItTurnsWithinAFrame()
    {
        var definition = new LevelTrap
        {
            Id = "moving", Family = "moving_hazard",
            Trigger = new LevelTrigger { Type = "on_timer", Rect = new LevelRect { X = 64, Y = 16, W = 8, H = 8 } },
            Parameters = new(), Area = new Rectangle(64, 16, 8, 8), Distance = 32, PeriodSeconds = 2
        };
        var trap = new TrapRuntime(definition);
        var player = new Vector2(109, 24);
        trap.Update(0.75, player, player, false, Array.Empty<Rectangle>());
        trap.Update(0.5, player, player, false, Array.Empty<Rectangle>());
        Assert.True(trap.IsLethal(player, player));
    }

    private static LevelRuntime MakeLevel(string family)
    {
        var root = JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "level-valid.json")))!;
        var trap = root["traps"]![0]!;
        if (family != "fake_platform")
        {
            trap["family"] = family;
            trap["trigger"]!["type"] = "on_player_enter";
            trap["trigger"]!["rect"] = JsonNode.Parse("{\"x\":64,\"y\":32,\"w\":16,\"h\":32}");
            trap["params"] = JsonNode.Parse(family == "hidden_spikes"
                ? "{\"warningSeconds\":0.25,\"activeSeconds\":0.5,\"hazardRect\":{\"x\":80,\"y\":48,\"w\":16,\"h\":16}}"
                : "{\"warningSeconds\":0.25,\"activeSeconds\":1,\"speed\":120,\"dropDistance\":40,\"hazardRect\":{\"x\":80,\"y\":16,\"w\":16,\"h\":16}}");
        }
        return new LevelRuntime(LevelLoader.Parse(root.ToJsonString()));
    }

    [Fact]
    public void FakePlatformWarnsCollapsesAndRestoresOnReset()
    {
        var level = MakeLevel("fake_platform");
        var tile = new Rectangle(64, 64, 16, 16);
        Assert.Contains(tile, level.Solids);
        level.UpdateTraps(0.01, new Vector2(72, 60), new Vector2(72, 64), true);
        Assert.Equal(TrapState.Telegraphing, level.Traps[0].State);
        Assert.Contains(tile, level.Solids);
        level.UpdateTraps(0.3, new Vector2(72, 64), new Vector2(72, 64), false);
        Assert.DoesNotContain(tile, level.Solids);
        level.ResetTraps();
        Assert.Contains(tile, level.Solids);
        Assert.Equal(TrapState.Dormant, level.Traps[0].State);
    }

    [Fact]
    public void SpikesWarnBeforeBecomingLethalThenRetractAndReset()
    {
        var level = MakeLevel("hidden_spikes");
        var safe = new Vector2(48, 64);
        var danger = new Vector2(88, 64);
        level.UpdateTraps(0.01, safe, new Vector2(72, 64), false);
        Assert.False(level.IsLethal(danger, danger));
        level.UpdateTraps(0.3, danger, danger, false);
        Assert.True(level.IsLethal(danger, danger));
        Assert.False(level.IsLethal(safe, safe));
        level.UpdateTraps(0.5, danger, danger, false);
        Assert.False(level.IsLethal(danger, danger));
        level.ResetTraps();
        Assert.Equal(TrapState.Dormant, level.Traps[0].State);
    }

    [Fact]
    public void FallingBlockMovesDetectsSweptContactAndReturnsOnReset()
    {
        var level = MakeLevel("falling_block");
        var safe = new Vector2(48, 64);
        var danger = new Vector2(88, 64);
        level.UpdateTraps(0.01, safe, new Vector2(72, 64), false);
        Assert.False(level.IsLethal(danger, danger));
        level.UpdateTraps(0.5, danger, danger, false);
        Assert.True(level.Traps[0].Bounds.Y > 16);
        Assert.True(level.IsLethal(danger, danger));
        Assert.False(level.IsLethal(safe, safe));
        level.ResetTraps();
        Assert.Equal(16, level.Traps[0].Bounds.Y);
        Assert.False(level.IsLethal(danger, danger));
    }

    [Fact]
    public void FallingBlockStopsAtSolidRatherThanPassingThrough()
    {
        var level = MakeLevel("falling_block");
        var start = new Vector2(48, 64);
        var inside = new Vector2(72, 64);
        level.UpdateTraps(0.01, start, inside, false);
        level.UpdateTraps(2, inside, inside, false);
        Assert.Equal(48, level.Traps[0].Bounds.Y);
        Assert.Equal(TrapState.Resolved, level.Traps[0].State);
        Assert.True(level.Traps[0].HasHitFloor);
        level.ResetTraps();
        Assert.False(level.Traps[0].HasHitFloor);
        Assert.Equal(TrapState.Dormant, level.Traps[0].State);
    }

    [Fact]
    public void FastBlockDetectsContactBetweenFrames()
    {
        var definition = new LevelTrap
        {
            Id = "fast", Family = "falling_block",
            Trigger = new LevelTrigger { Type = "on_player_enter", Rect = new LevelRect { X = 64, Y = 32, W = 16, H = 32 } },
            Parameters = new(), Area = new Rectangle(80, 0, 16, 4),
            WarningSeconds = 0.1, ActiveSeconds = 1, Speed = 1000, DropDistance = 64
        };
        var trap = new TrapRuntime(definition);
        trap.Update(0.01, new Vector2(48, 64), new Vector2(72, 64), false, Array.Empty<Rectangle>());
        var player = new Vector2(88, 52);
        trap.Update(0.25, player, player, false, Array.Empty<Rectangle>());
        Assert.Equal(64, trap.Bounds.Y);
        Assert.False(trap.HasHitFloor);
        Assert.True(trap.IsLethal(player, player));
    }

    [Fact]
    public void VeryShortSpikeWindowStillAppearsAndCanHitForOneFrame()
    {
        var definition = new LevelTrap
        {
            Id = "short_spike", Family = "hidden_spikes",
            Trigger = new LevelTrigger { Type = "on_player_enter", Rect = new LevelRect { X = 64, Y = 32, W = 16, H = 32 } },
            Parameters = new(), Area = new Rectangle(80, 48, 16, 16),
            WarningSeconds = 0.001, ActiveSeconds = 0.001
        };
        var trap = new TrapRuntime(definition);
        trap.Update(1d / 60, new Vector2(48, 64), new Vector2(72, 64), false, Array.Empty<Rectangle>());
        var player = new Vector2(88, 64);
        trap.Update(1d / 60, player, player, false, Array.Empty<Rectangle>());
        Assert.True(trap.HazardActive);
        Assert.True(trap.IsLethal(player, player));
        trap.Update(1d / 60, player, player, false, Array.Empty<Rectangle>());
        Assert.False(trap.HazardActive);
        Assert.False(trap.IsLethal(player, player));
    }
}

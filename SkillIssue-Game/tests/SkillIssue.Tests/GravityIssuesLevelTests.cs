using Microsoft.Xna.Framework;
using System.Text.Json.Nodes;

namespace SkillIssue.Tests;

public class GravityIssuesLevelTests
{
    private static LevelRuntime Load() => new(LevelLoader.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Content", "l3_gravity_issues.json"))));

    [Fact]
    public void IntroPlatformCarriesPlayerAndResetsOnDeath()
    {
        var level = Load();
        var platform = Assert.Single(level.MovingPlatforms);
        var start = platform.Bounds;
        var player = new PlayerPhysics { Position = new Vector2(start.Center.X, start.Top) };
        level.UpdateMovingPlatforms(0.5, player, true);
        Assert.True(platform.Bounds.X > start.X);
        Assert.Equal(start.Center.X + platform.Bounds.X - start.X, player.Position.X);
        Assert.Contains(platform.Bounds, level.Solids);
        var life = new PlayerLife();
        Assert.True(life.ResolveFrame(true, level, player, "fall", null));
        Assert.True(life.Update(0.65, level, player));
        Assert.Equal(start, platform.Bounds);
        Assert.Contains(start, level.Solids);
    }

    [Fact]
    public void PlayerCanJumpOntoIntroPlatform()
    {
        var level = Load();
        var player = new PlayerPhysics { Position = new Vector2(100, 160) };
        bool grounded = true, landed = false;
        const float dt = 1f / 60f;
        for (int frame = 0; frame < 60 && !landed; frame++)
        {
            level.UpdateMovingPlatforms(dt, player, grounded);
            var previous = player.Position;
            player.Update(dt, 1, frame == 0, false, grounded);
            grounded = player.ResolveCollision(previous, dt, level.Solids);
            landed = grounded && player.Position.Y == level.MovingPlatforms[0].Bounds.Top;
        }
        Assert.True(landed, $"Player failed to land on platform: {player.Position}");
    }

    [Fact]
    public void PlatformPathMustLeaveRoomForPlayer()
    {
        var root = JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Content", "l3_gravity_issues.json")))!;
        root["movingPlatforms"]![0]!["rect"]!["y"] = 144;
        Assert.Contains("clearance", Assert.Throws<LevelFormatException>(() => LevelLoader.Parse(root.ToJsonString())).Message);
    }

    [Fact]
    public void L3UsesRequiredHazardsAndResetsMovingPhase()
    {
        var level = Load();
        Assert.Equal("l3_gravity_issues", level.Id);
        Assert.Contains(level.Traps, t => t.Family == "fake_platform");
        Assert.Contains(level.Traps, t => t.Family == "falling_block");
        var moving = Assert.Single(level.Traps, t => t.Id == "moving_l3_01");
        int initial = moving.Bounds.X;
        level.UpdateTraps(0.5, level.SpawnFeet, level.SpawnFeet, false);
        Assert.NotEqual(initial, moving.Bounds.X);
        level.ResetTraps();
        Assert.Equal(initial, moving.Bounds.X);
    }

    [Fact]
    public void DeathAtCheckpointResetsMovingHazardPhase()
    {
        var level = Load();
        level.Update(new Vector2(512, 160));
        level.UpdateTraps(0.5, level.SpawnFeet, level.SpawnFeet, false);
        var player = new PlayerPhysics { Position = new Vector2(700, 160) };
        var life = new PlayerLife();
        Assert.True(life.ResolveFrame(true, level, player, "moving_hazard", "moving_l3_01"));
        Assert.True(life.Update(0.65, level, player));
        Assert.Equal(new Vector2(512, 160), player.Position);
        Assert.Equal(288, level.Traps[0].Bounds.X);
    }

    [Fact]
    public void L3RequiresUnlockBeforeSelection()
    {
        var flow = new ScreenFlow();
        var save = new SaveData();
        flow.Move(1);
        flow.Confirm(false, save);
        flow.Move(1);
        flow.Move(1);
        Assert.Equal(ScreenAction.None, flow.Confirm(false, save));
        save.CompleteLevel(LevelCatalog.Ids[0], 0);
        save.CompleteLevel(LevelCatalog.Ids[1], 0);
        Assert.Equal(ScreenAction.Start, flow.Confirm(false, save));
        Assert.Equal(LevelCatalog.Ids[2], flow.CurrentLevelId);
    }

    [Fact]
    public void ScriptedRouteReachesCheckpointAndExit()
    {
        var level = Load();
        var player = new PlayerPhysics { Position = level.SpawnFeet };
        bool grounded = true, jumpedMoving = false, jumpedPlatform = false, jumpedBlock = false;
        bool jumpedExtraBlock = false, jumpedExtraGap = false, jumpedFirstGap = false, jumpedExtraMoving = false, jumpedChain = false;
        const float dt = 1f / 60f;
        for (int frame = 0; frame < 3600 && !level.Completed; frame++)
        {
            float x = player.Position.X;
            bool jump = false;
            if (grounded && !jumpedMoving && x >= 260 && level.Traps[0].Bounds.X < 310) { jump = true; jumpedMoving = true; }
            else if (grounded && !jumpedPlatform && x >= 610 && x < 640) { jump = true; jumpedPlatform = true; }
            else if (grounded && !jumpedBlock && level.Traps[2].State == TrapState.Resolved && x >= 865 && x < 896) { jump = true; jumpedBlock = true; }
            bool waiting = (!jumpedMoving && x >= 260) || level.Traps[2].State == TrapState.Telegraphing || level.Traps[2].State == TrapState.Active;
            ExtendedLevelsTests.Control(level, x, grounded, ref jump, ref waiting, ref jumpedExtraBlock, ref jumpedExtraGap, ref jumpedFirstGap, ref jumpedExtraMoving, ref jumpedChain);
            var previous = player.Position;
            bool wasGrounded = grounded;
            player.Update(dt, waiting ? 0 : 1, jump, false, grounded);
            grounded = player.ResolveCollision(previous, dt, level.Solids);
            level.UpdateTraps(dt, previous, player.Position, !wasGrounded && grounded);
            Assert.False(level.IsLethal(previous, player.Position), $"Hazard at frame {frame}, position {player.Position}");
            level.Update(player.Position);
        }
        Assert.True(jumpedMoving && jumpedPlatform && jumpedBlock);
        Assert.True(jumpedExtraBlock && jumpedExtraGap && jumpedExtraMoving);
        Assert.Equal("l3_extended_checkpoint", level.CheckpointId);
        Assert.True(level.Completed, $"Route ended at {player.Position}");
    }
}

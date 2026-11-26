using Microsoft.Xna.Framework;

namespace SkillIssue.Tests;

public class AngerIssuesLevelTests
{
    private static LevelRuntime Load() => new(LevelLoader.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Content", "l4_anger_issues.json"))));

    [Fact]
    public void L4RequiresL3AndContainsTheTrapChain()
    {
        var flow = new ScreenFlow();
        var save = new SaveData();
        flow.Move(1);
        flow.Confirm(false, save);
        for (int i = 0; i < 3; i++) flow.Move(1);
        Assert.Equal(ScreenAction.None, flow.Confirm(false, save));
        for (int i = 0; i < 3; i++) Assert.True(save.CompleteLevel(LevelCatalog.Ids[i], 0));
        Assert.Equal(ScreenAction.Start, flow.Confirm(false, save));
        Assert.Equal(LevelCatalog.Ids[3], flow.CurrentLevelId);
        var level = Load();
        Assert.Equal(new[] { "fake_coin", "falling_block", "fake_platform", "hidden_spikes", "moving_hazard" }, level.Traps.Take(5).Select(t => t.Family));
        Assert.NotEmpty(level.Checkpoints);
    }

    [Fact]
    public void DeathAtCheckpointResetsChainAndKeepsCheckpoint()
    {
        var level = Load();
        level.Update(new Vector2(544, 160));
        level.UpdateTraps(0.01, new Vector2(656, 150), new Vector2(656, 160), true);
        level.UpdateTraps(0.5, new Vector2(656, 160), new Vector2(656, 160), false);
        Assert.True(level.Traps[2].PlatformCollapsed);
        var player = new PlayerPhysics { Position = new Vector2(700, 160) };
        var life = new PlayerLife();
        Assert.True(life.ResolveFrame(true, level, player, "fall", null));
        Assert.True(life.Update(0.65, level, player));
        Assert.Equal(new Vector2(544, 160), player.Position);
        Assert.False(level.Traps[2].PlatformCollapsed);
        Assert.Equal(960, level.Traps[4].Bounds.X);
        Assert.False(level.IsLethal(player.Position, player.Position));
    }

    [Fact]
    public void ScriptedRouteSurvivesChainAndFinishes()
    {
        var level = Load();
        var player = new PlayerPhysics { Position = level.SpawnFeet };
        bool grounded = true, jumpedBlock = false, jumpedPlatform = false, jumpedMoving = false;
        bool jumpedExtraBlock = false, jumpedExtraGap = false, jumpedFirstGap = false, jumpedExtraMoving = false, jumpedChain = false;
        const float dt = 1f / 60f;
        for (int frame = 0; frame < 3600 && !level.Completed; frame++)
        {
            float x = player.Position.X;
            bool jump = false;
            if (grounded && !jumpedBlock && level.Traps[1].State == TrapState.Resolved && x >= 370 && x < 400) { jump = true; jumpedBlock = true; }
            else if (grounded && !jumpedPlatform && x >= 610 && x < 640) { jump = true; jumpedPlatform = true; }
            else if (grounded && !jumpedMoving && x >= 932 && level.Traps[4].Bounds.X < 982) { jump = true; jumpedMoving = true; }
            bool waiting = level.Traps[0].State == TrapState.Telegraphing || level.Traps[0].State == TrapState.Active ||
                level.Traps[1].State == TrapState.Telegraphing || level.Traps[1].State == TrapState.Active ||
                level.Traps[3].State == TrapState.Telegraphing || level.Traps[3].State == TrapState.Active || (!jumpedMoving && x >= 932);
            ExtendedLevelsTests.Control(level, x, grounded, ref jump, ref waiting, ref jumpedExtraBlock, ref jumpedExtraGap, ref jumpedFirstGap, ref jumpedExtraMoving, ref jumpedChain);
            var previous = player.Position;
            bool wasGrounded = grounded;
            player.Update(dt, waiting ? 0 : 1, jump, false, grounded);
            grounded = player.ResolveCollision(previous, dt, level.Solids);
            level.UpdateTraps(dt, previous, player.Position, !wasGrounded && grounded);
            Assert.False(level.IsLethal(previous, player.Position), $"Hazard at frame {frame}, position {player.Position}");
            level.Update(player.Position);
        }
        Assert.True(jumpedBlock && jumpedPlatform && jumpedMoving);
        Assert.True(jumpedExtraBlock && jumpedExtraGap && jumpedChain);
        Assert.Equal("l4_extended_checkpoint", level.CheckpointId);
        Assert.True(level.Completed, $"Route ended at {player.Position}");
    }
}

using Microsoft.Xna.Framework;

namespace SkillIssue.Tests;

public class FinalLevelTests
{
    private static LevelRuntime Load() => new(LevelLoader.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Content", "l5_skill_issue.json"))));

    [Fact]
    public void FinalLevelRequiresUnlockAndEndingOpensLevelSelect()
    {
        var save = new SaveData();
        var flow = new ScreenFlow();
        flow.Move(1); flow.Confirm(false, save);
        flow.Move(-1);
        Assert.Equal(ScreenAction.None, flow.Confirm(false, save));
        for (int i = 0; i < 4; i++) Assert.True(save.CompleteLevel(LevelCatalog.Ids[i], 0));
        Assert.Equal(ScreenAction.Start, flow.Confirm(false, save));
        Assert.Equal(LevelCatalog.Ids[4], flow.CurrentLevelId);
        flow.Complete();
        Assert.Equal(ScreenState.Ending, flow.State);
        Assert.False(flow.ShouldSimulate);
        flow.Complete();
        Assert.Equal(ScreenState.Ending, flow.State);
        flow.Confirm(false, save);
        Assert.Equal(ScreenState.LevelSelect, flow.State);
    }

    [Fact]
    public void FakeExitDoesNotCompleteAndTrueExitCompletesOnce()
    {
        var level = Load();
        int completed = 0;
        level.Events.Published += e => { if (e is LevelCompletedEvent) completed++; };
        foreach (var fake in level.Traps.Where(t => t.Family == "fake_exit"))
        {
            var outside = new Vector2(fake.Trigger.Left - 16, fake.Trigger.Bottom);
            var inside = new Vector2(fake.Trigger.Center.X, fake.Trigger.Bottom);
            level.UpdateTraps(0.016, outside, inside, false);
            Assert.True(fake.FakeExitReacting);
            level.UpdateTraps(0.12, inside, inside, false);
            Assert.True(fake.FakeExitReacting);
            level.UpdateTraps(0.13, inside, inside, false);
            Assert.False(fake.FakeExitReacting);
            level.Update(inside);
            Assert.False(level.Completed);
            Assert.False(fake.IsLethal(outside, inside));
            Assert.Equal(0, completed);
        }
        var exit = level.Exit.Rect;
        level.Update(new Vector2(exit.X + exit.W / 2, exit.Y + exit.H));
        level.Update(new Vector2(exit.X + exit.W / 2, exit.Y + exit.H));
        Assert.True(level.Completed);
        Assert.Equal(1, completed);
    }

    [Fact]
    public void ScriptedRouteReachesFakeExitAndThenTrueExit()
    {
        var level = Load();
        var player = new PlayerPhysics { Position = level.SpawnFeet };
        bool grounded = true, jumpedBlock = false, jumpedPlatform = false, sawFake = false;
        bool jumpedExtraBlock = false, jumpedExtraGap = false, jumpedFirstGap = false, jumpedExtraMoving = false, jumpedChain = false;
        const float dt = 1f / 60f;
        for (int frame = 0; frame < 3600 && !level.Completed; frame++)
        {
            float x = player.Position.X;
            bool jump = false;
            if (grounded && !jumpedBlock && level.Traps[1].State == TrapState.Resolved && x >= 370 && x < 400) { jump = true; jumpedBlock = true; }
            else if (grounded && !jumpedPlatform && x >= 642 && x < 672) { jump = true; jumpedPlatform = true; }
            bool waiting = level.Traps.Take(3).Any(t => t.State == TrapState.Telegraphing || t.State == TrapState.Active);
            ExtendedLevelsTests.Control(level, x, grounded, ref jump, ref waiting, ref jumpedExtraBlock, ref jumpedExtraGap, ref jumpedFirstGap, ref jumpedExtraMoving, ref jumpedChain);
            var previous = player.Position;
            bool wasGrounded = grounded;
            player.Update(dt, waiting ? 0 : 1, jump, false, grounded);
            grounded = player.ResolveCollision(previous, dt, level.Solids);
            level.UpdateTraps(dt, previous, player.Position, !wasGrounded && grounded);
            Assert.False(level.IsLethal(previous, player.Position), $"Hazard at frame {frame}, position {player.Position}");
            if (level.Traps[4].State != TrapState.Dormant) sawFake = true;
            level.Update(player.Position);
        }
        Assert.True(jumpedBlock && jumpedPlatform && sawFake);
        Assert.True(jumpedExtraBlock && jumpedExtraGap);
        Assert.Equal("l5_extended_checkpoint", level.CheckpointId);
        Assert.True(level.Completed, $"Route ended at {player.Position}");
    }
}

using Microsoft.Xna.Framework;

namespace SkillIssue.Tests;

public class GreedIssuesLevelTests
{
    private static LevelRuntime Load() => new(LevelLoader.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Content", "l2_greed_issues.json"))));

    [Fact]
    public void LevelHasCollectibleSafeCoinAndReusableHazards()
    {
        var level = Load();
        Assert.Equal("l2_greed_issues", level.Id);
        Assert.NotEmpty(level.Coins);
        Assert.Contains(level.Traps, t => t.Family == "fake_coin");
        Assert.Contains(level.Traps, t => t.Family == "falling_block");
        Assert.NotEmpty(level.Checkpoints);
        var coin = level.Coins[0];
        var feet = new Vector2(coin.Rect.X + coin.Rect.W / 2, coin.Rect.Y + coin.Rect.H);
        level.Update(feet);
        Assert.True(level.IsCoinCollected(coin.Id));
        Assert.False(level.IsLethal(feet, feet));
    }

    [Fact]
    public void ScriptedRouteCollectsCoinReachesCheckpointAndFinishes()
    {
        var level = Load();
        var player = new PlayerPhysics { Position = level.SpawnFeet };
        bool grounded = true, jumpedBlock = false;
        bool jumpedExtraBlock = false, jumpedExtraGap = false, jumpedFirstGap = false, jumpedExtraMoving = false, jumpedChain = false;
        const float dt = 1f / 60f;
        for (int frame = 0; frame < 3600 && !level.Completed; frame++)
        {
            bool waiting = level.Traps.Any(t => t.Family != "charge_box" && (t.State == TrapState.Telegraphing || t.State == TrapState.Active));
            bool jump = grounded && !jumpedBlock && level.Traps[1].State == TrapState.Resolved && player.Position.X >= 545 && player.Position.X < 576;
            if (jump) jumpedBlock = true;
            ExtendedLevelsTests.Control(level, player.Position.X, grounded, ref jump, ref waiting, ref jumpedExtraBlock, ref jumpedExtraGap, ref jumpedFirstGap, ref jumpedExtraMoving, ref jumpedChain);
            var previous = player.Position;
            bool wasGrounded = grounded;
            player.Update(dt, waiting ? 0 : 1, jump, false, grounded);
            grounded = player.ResolveCollision(previous, dt, level.Solids);
            level.UpdateTraps(dt, previous, player.Position, !wasGrounded && grounded);
            Assert.False(level.IsLethal(previous, player.Position), $"Hazard at frame {frame}, position {player.Position}");
            level.Update(player.Position);
        }
        Assert.True(jumpedBlock);
        Assert.True(level.IsCoinCollected("coin_l2_safe"));
        Assert.True(jumpedExtraBlock && jumpedExtraGap);
        Assert.Equal("l2_extended_checkpoint", level.CheckpointId);
        Assert.True(level.Completed, $"Route ended at {player.Position}");
    }
}

using Microsoft.Xna.Framework;
using Xunit.Abstractions;

namespace SkillIssue.Tests;

public class TrustIssuesLevelTests
{
    private readonly ITestOutputHelper _output;
    public TrustIssuesLevelTests(ITestOutputHelper output) => _output = output;
    private static LevelDefinition LoadLevel() => LevelLoader.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Content", "l1_trust_issues.json")));

    [Fact]
    public void L1IncludesRequiredTutorialBeatsAndSafeCheckpoints()
    {
        var level = LoadLevel();
        Assert.Equal("l1_trust_issues", level.Id);
        Assert.Equal("mint_meadow", level.Theme);
        Assert.Equal(160, level.WidthTiles);
        Assert.Contains(level.Signs, sign => sign.MessageKey == "sign.l1.controls");
        Assert.Contains(level.Signs, sign => sign.MessageKey == "sign.l1.safe");
        Assert.NotEmpty(level.Checkpoints);
        Assert.True(level.Exit.IsReal);
        Assert.Contains(level.Traps, trap => trap.Family == "fake_platform");
        Assert.Contains(level.Traps, trap => trap.Family == "hidden_spikes");
        Assert.Contains(level.Traps, trap => trap.Family == "falling_block");
    }

    [Fact]
    public void ScriptedRouteReachesCheckpointAndExitWithoutDying()
    {
        var level = new LevelRuntime(LoadLevel());
        var player = new PlayerPhysics { Position = level.SpawnFeet };
        bool grounded = true, jumpedGap = false, jumpedFake = false, escapedFake = false, jumpedBlock = false;
        bool jumpedExtraBlock = false, jumpedExtraGap = false, jumpedFirstGap = false, jumpedExtraMoving = false, jumpedChain = false;
        const float dt = 1f / 60f;
        int frame = 0;
        for (; frame < 3600 && !level.Completed; frame++)
        {
            float x = player.Position.X;
            bool jump = false;
            if (grounded && !jumpedGap && x >= 164 && x < 190) { jump = true; jumpedGap = true; }
            else if (grounded && !jumpedFake && x >= 305 && x < 333) { jump = true; jumpedFake = true; }
            else if (grounded && jumpedFake && !escapedFake && level.Traps[0].State == TrapState.Telegraphing) { jump = true; escapedFake = true; }
            else if (grounded && !jumpedBlock && level.Traps[2].State == TrapState.Resolved && x >= 970 && x < 1008) { jump = true; jumpedBlock = true; }

            bool waitingForSpike = level.Traps[1].State == TrapState.Telegraphing || level.Traps[1].State == TrapState.Active;
            bool waitingForBlock = level.Traps[2].State == TrapState.Telegraphing || level.Traps[2].State == TrapState.Active;
            bool waiting = waitingForSpike || waitingForBlock;
            ExtendedLevelsTests.Control(level, x, grounded, ref jump, ref waiting, ref jumpedExtraBlock, ref jumpedExtraGap, ref jumpedFirstGap, ref jumpedExtraMoving, ref jumpedChain);
            Vector2 previous = player.Position;
            bool wasGrounded = grounded;
            player.Update(dt, waiting ? 0 : 1, jump, false, grounded);
            grounded = player.ResolveCollision(previous, dt, level.Solids);
            level.UpdateTraps(dt, previous, player.Position, !wasGrounded && grounded);
            Assert.False(level.IsLethal(previous, player.Position), $"Hazard at frame {frame}, position {player.Position}");
            Assert.True(player.Position.Y - SolidCollision.Height < level.Height, $"Fell out at frame {frame}, position {player.Position}");
            level.Update(player.Position);
        }
        Assert.True(jumpedGap && jumpedFake && escapedFake && jumpedBlock);
        Assert.True(jumpedExtraBlock && jumpedExtraGap && jumpedFirstGap);
        Assert.Equal("l1_extended_checkpoint", level.CheckpointId);
        Assert.True(level.Completed, $"Route ended at {player.Position}");
        _output.WriteLine($"Scripted route completed in {frame * dt:F2} simulated seconds.");
    }

    [Fact]
    public void CheckpointRespawnRestoresAllL1Traps()
    {
        var level = new LevelRuntime(LoadLevel());
        level.Update(new Vector2(496, 160));
        level.UpdateTraps(0.01, new Vector2(368, 150), new Vector2(368, 160), true);
        level.UpdateTraps(0.4, new Vector2(368, 160), new Vector2(368, 160), false);
        Assert.DoesNotContain(new Rectangle(352, 160, 16, 16), level.Solids);
        level.UpdateTraps(0.01, new Vector2(610, 160), new Vector2(625, 160), false);
        level.UpdateTraps(0.4, new Vector2(625, 160), new Vector2(680, 160), false);
        Assert.Equal(TrapState.Active, level.Traps[1].State);
        level.UpdateTraps(0.01, new Vector2(930, 160), new Vector2(950, 160), false);
        level.UpdateTraps(0.5, new Vector2(950, 160), new Vector2(950, 160), false);
        Assert.True(level.Traps[2].Bounds.Y > 32);

        var player = new PlayerPhysics { Position = new Vector2(700, 160) };
        var life = new PlayerLife();
        Assert.True(life.ResolveFrame(true, level, player, "hidden_spikes", "spikes_l1_01"));
        Assert.True(life.Update(0.65, level, player));
        Assert.Equal(new Vector2(496, 160), player.Position);
        Assert.Contains(new Rectangle(352, 160, 16, 16), level.Solids);
        Assert.All(level.Traps, trap => Assert.Equal(TrapState.Dormant, trap.State));
        Assert.Equal(32, level.Traps[2].Bounds.Y);
        Assert.False(level.IsLethal(player.Position, player.Position));
    }

    [Fact]
    public void StayingOnFakePlatformCausesFallAndRestoresSpawn()
    {
        var level = new LevelRuntime(LoadLevel());
        using var sarcasm = new SarcasmService(level.Events);
        var player = new PlayerPhysics { Position = new Vector2(368, 160) };
        var life = new PlayerLife();
        TrapRuntime? fallCause = null;
        level.UpdateTraps(0.01, new Vector2(368, 150), player.Position, true);
        bool grounded = true;
        const float dt = 1f / 60f;
        for (int frame = 0; frame < 180 && !life.IsDying; frame++)
        {
            Vector2 previous = player.Position;
            bool wasGrounded = grounded;
            player.Update(dt, 0, false, false, grounded);
            grounded = player.ResolveCollision(previous, dt, level.Solids);
            level.UpdateTraps(dt, previous, player.Position, !wasGrounded && grounded);
            if (grounded) fallCause = level.FindCollapsedPlatform(player.Position);
            bool fell = player.Position.Y - SolidCollision.Height >= level.Height;
            life.ResolveFrame(fell, level, player, fallCause?.Family ?? "fall", fallCause?.Id);
        }
        Assert.True(life.IsDying);
        Assert.Equal(1, life.Deaths);
        Assert.Equal("sarcasm.death.new_fake", sarcasm.CurrentKey);
        Assert.Equal("THAT FLOOR HAD COMMITMENT ISSUES.", sarcasm.CurrentText);
        Assert.True(life.Update(0.65, level, player));
        Assert.Equal(level.SpawnFeet, player.Position);
        Assert.Contains(new Rectangle(352, 160, 16, 16), level.Solids);
    }
}

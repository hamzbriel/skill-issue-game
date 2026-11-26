namespace SkillIssue.Tests;

public class ExtendedLevelsTests
{
    [Fact]
    public void ExtendedAreasUseDistinctLevelSpecificChallenges()
    {
        LevelDefinition Load(string id) => LevelLoader.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Content", id + ".json")));
        var l1 = Load("l1_trust_issues");
        Assert.Contains(l1.Traps, t => t.Id == "l1_extended_platform_1408" && t.Family == "fake_platform");
        var l2 = Load("l2_greed_issues");
        var ambush = Assert.Single(l2.Traps, t => t.Id == "l2_extended_coin_1408");
        Assert.True(ambush.Area.X < ambush.Trigger.Rect.X);
        var l3 = Load("l3_gravity_issues");
        Assert.Contains(l3.Traps, t => t.Id == "l3_extended_moving_1280" && t.Family == "moving_hazard");
        var l4 = Load("l4_anger_issues");
        Assert.Contains(l4.Traps, t => t.Id == "l4_extended_chain_block" && t.Trigger.Rect.X == 1488);
        Assert.Contains(l4.Traps, t => t.Id == "l4_extended_chain_spikes" && t.Trigger.Rect.X == 1488);
        var l5 = Load("l5_skill_issue");
        Assert.Equal(2, l5.Traps.Count(t => t.Family == "fake_exit"));
    }

    internal static void Control(LevelRuntime level, float x, bool grounded, ref bool jump, ref bool waiting, ref bool jumpedBlock, ref bool jumpedGap, ref bool jumpedFirstGap, ref bool jumpedMoving, ref bool jumpedChain)
    {
        if (grounded && level.Id is "l1_trust_issues" or "l3_gravity_issues")
            jump |= x is >= 1098 and < 1104 or >= 1162 and < 1172;
        if (grounded && level.Id == "l4_anger_issues")
            jump |= x is >= 1125 and < 1130 or >= 1205 and < 1210;
        if (grounded && level.Id == "l5_skill_issue")
            jump |= x is >= 1182 and < 1187;
        if (x < 1200) return;
        if (level.Id == "l1_trust_issues" && grounded && x >= 2298 && x < 2305) jump = true;
        if (level.Id == "l2_greed_issues" && grounded && x >= 2322 && x < 2328) jump = true;
        if (level.Id == "l5_skill_issue" && grounded && x >= 2370 && x < 2376) jump = true;
        if (level.Id == "l3_gravity_issues" && x >= 2272 && x < 2275)
            waiting |= level.Traps.Single(t => t.Family == "piston").Bounds.Y > 86;
        var extended = level.Traps.Where(t => t.Id.Contains("_extended_"));
        waiting |= extended.Any(t => t.State == TrapState.Telegraphing || t.State == TrapState.Active);
        var block = extended.Single(t => t.Id.EndsWith("block_1696"));
        var moving = extended.FirstOrDefault(t => t.Family == "moving_hazard");
        var chain = extended.FirstOrDefault(t => t.Id.EndsWith("chain_block"));
        if (moving != null && !jumpedMoving && x >= 1252)
        {
            waiting = true;
            if (grounded && moving.Bounds.X < 1302) { jump = true; jumpedMoving = true; waiting = false; }
        }
        if (grounded && !jumpedBlock && block.State == TrapState.Resolved && x >= 1728 && x < 1760) { jump = true; jumpedBlock = true; }
        else if (grounded && chain != null && !jumpedChain && chain.State == TrapState.Resolved && x >= 1520 && x < 1552) { jump = true; jumpedChain = true; }
        else if (grounded && !jumpedFirstGap && level.Id == "l1_trust_issues" && x >= 1376 && x < 1408) { jump = true; jumpedFirstGap = true; }
        else if (grounded && !jumpedGap && x >= 2176 && x < 2208) { jump = true; jumpedGap = true; }
    }

    [Theory]
    [InlineData("l1_trust_issues")]
    [InlineData("l2_greed_issues")]
    [InlineData("l3_gravity_issues")]
    [InlineData("l4_anger_issues")]
    [InlineData("l5_skill_issue")]
    public void EachLevelHasAnExtendedChallengeAndLateCheckpoint(string id)
    {
        var file = Path.Combine(AppContext.BaseDirectory, "Content", id + ".json");
        var level = LevelLoader.Parse(File.ReadAllText(file));
        Assert.Equal(160, level.WidthTiles);
        Assert.True(level.Exit.Rect.X >= 2400);
        Assert.True(level.Traps.Count(t => t.Trigger.Rect.X >= 1200) >= 4);
        Assert.Contains(level.Checkpoints, cp => cp.Feet.X >= 1800);
    }

    [Theory]
    [InlineData("l1_trust_issues")]
    [InlineData("l2_greed_issues")]
    [InlineData("l3_gravity_issues")]
    [InlineData("l4_anger_issues")]
    [InlineData("l5_skill_issue")]
    public void LateCheckpointRespawnRestoresExtendedTraps(string id)
    {
        var file = Path.Combine(AppContext.BaseDirectory, "Content", id + ".json");
        var level = new LevelRuntime(LevelLoader.Parse(File.ReadAllText(file)));
        var checkpoint = new Microsoft.Xna.Framework.Vector2(1904, 160);
        level.Update(checkpoint);
        level.UpdateTraps(0.01, new(2000, 160), new(2020, 160), false);
        level.UpdateTraps(0.4, new(2020, 160), new(2020, 160), false);
        var spike = level.Traps.Single(t => t.Id.EndsWith("spikes_2016"));
        Assert.True(spike.HazardActive);
        level.UpdateTraps(0.01, new(2224, 150), new(2224, 160), true);
        level.UpdateTraps(0.4, new(2224, 160), new(2224, 160), false);
        var platform = level.Traps.Single(t => t.Id.EndsWith("platform_2208"));
        Assert.True(platform.PlatformCollapsed);
        var player = new PlayerPhysics { Position = new(2224, 170) };
        var life = new PlayerLife();
        Assert.True(life.ResolveFrame(true, level, player, "fall", null));
        Assert.True(life.Update(0.65, level, player));
        Assert.Equal(checkpoint, player.Position);
        Assert.False(spike.HazardActive);
        Assert.False(platform.PlatformCollapsed);
        Assert.False(level.IsLethal(player.Position, player.Position));
    }
}

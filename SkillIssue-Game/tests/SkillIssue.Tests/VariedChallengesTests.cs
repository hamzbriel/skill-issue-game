using Microsoft.Xna.Framework;

namespace SkillIssue.Tests;

public class VariedChallengesTests
{
    private static LevelRuntime Load(string id) => new(LevelLoader.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Content", id + ".json"))));

    [Theory]
    [InlineData("l1_trust_issues", "pit")]
    [InlineData("l2_greed_issues", "greed_star_dive")]
    [InlineData("l3_gravity_issues", "pit")]
    [InlineData("l4_anger_issues", "anger_first_hurdle")]
    [InlineData("l5_skill_issue", "final_low_interceptor")]
    public void RunningBlindlyFailsTheSameWayAfterReset(string id, string expected)
    {
        var level = Load(id);
        string Run()
        {
            const float dt = 1f / 60f;
            var player = new PlayerPhysics { Position = new Vector2(1090, 160) };
            bool grounded = true;
            for (int i = 0; i < 140; i++)
            {
                var previous = player.Position;
                bool wasGrounded = grounded;
                player.Update(dt, 1, false, false, grounded);
                grounded = player.ResolveCollision(previous, dt, level.Solids);
                level.UpdateTraps(dt, previous, player.Position, !wasGrounded && grounded);
                var hit = level.FindLethalTrap(previous, player.Position);
                if (hit != null) return hit.Id;
                if (player.Position.Y - SolidCollision.Height >= level.Height) return "pit";
            }
            return "survived";
        }
        Assert.Equal(expected, Run());
        level.ResetTraps();
        Assert.Equal(expected, Run());
    }

    [Theory]
    [InlineData("l2_greed_issues", 2288, 1)]
    [InlineData("l5_skill_issue", 2352, -1)]
    public void ChargingBoxWarnsSweepsAndResets(string id, int triggerX, int direction)
    {
        var level = Load(id);
        var box = level.Traps.Single(t => t.Family == "charge_box");
        var origin = box.Bounds;
        var bait = new Vector2(triggerX, 160);
        box.Update(0.016, bait - new Vector2(30, 0), bait, false, level.Solids);
        Assert.Equal(TrapState.Telegraphing, box.State);
        Assert.False(box.IsLethal(bait, bait));
        box.Update(1, bait, bait, false, level.Solids);
        Assert.Equal(direction, Math.Sign(box.Bounds.X - origin.X));
        Assert.True(box.IsLethal(bait, bait));
        box.Update(0.016, bait, bait, false, level.Solids);
        Assert.False(box.IsLethal(bait, bait));
        box.Reset();
        Assert.Equal(origin, box.Bounds);
        Assert.Equal(TrapState.Dormant, box.State);
    }

    [Fact]
    public void PistonSweepsVerticallyAndReturnsToCeiling()
    {
        var level = Load("l3_gravity_issues");
        var piston = level.Traps.Single(t => t.Family == "piston");
        var feet = new Vector2(piston.Bounds.Center.X, 160);
        var ceiling = piston.Bounds;
        Assert.False(piston.IsLethal(feet, feet));
        piston.Update(2.8, feet, feet, false, level.Solids);
        Assert.Equal(ceiling, piston.Bounds);
        Assert.True(piston.IsLethal(feet, feet));
        piston.Reset();
        Assert.False(piston.IsLethal(feet, feet));
    }

    [Fact]
    public void GreedBaitThreatensRetreatAndResets()
    {
        var level = Load("l2_greed_issues");
        var trap = level.Traps.Single(t => t.Id == "l2_extended_coin_1408");
        var before = new Vector2(1390, 160);
        var inside = new Vector2(1410, 160);
        level.UpdateTraps(0.01, before, inside, false);
        Assert.False(trap.IsLethal(before, before));
        level.UpdateTraps(0.4, inside, inside, false);
        Assert.True(trap.IsLethal(before, before));
        Assert.False(trap.IsLethal(inside, inside));
        level.ResetTraps();
        Assert.False(trap.IsLethal(before, before));
    }

    [Fact]
    public void AngerChainWarnsTogetherThenResets()
    {
        var level = Load("l4_anger_issues");
        var spikes = level.Traps.Single(t => t.Id == "l4_extended_chain_spikes");
        var block = level.Traps.Single(t => t.Id == "l4_extended_chain_block");
        var outside = new Vector2(1470, 160);
        var inside = new Vector2(1490, 160);
        level.UpdateTraps(0.01, outside, inside, false);
        Assert.Equal(TrapState.Telegraphing, spikes.State);
        Assert.Equal(TrapState.Telegraphing, block.State);
        level.UpdateTraps(0.5, inside, inside, false);
        Assert.True(spikes.HazardActive);
        Assert.True(block.Bounds.Y > 32);
        level.ResetTraps();
        Assert.Equal(TrapState.Dormant, spikes.State);
        Assert.Equal(TrapState.Dormant, block.State);
        Assert.Equal(32, block.Bounds.Y);
    }

    [Fact]
    public void GravityHazardResetsItsPhase()
    {
        var level = Load("l3_gravity_issues");
        var hazard = level.Traps.Single(t => t.Id == "l3_extended_moving_1280");
        level.UpdateTraps(0.8, level.SpawnFeet, level.SpawnFeet, false);
        Assert.Equal(1312, hazard.Bounds.X);
        level.ResetTraps();
        Assert.Equal(1280, hazard.Bounds.X);
    }
}

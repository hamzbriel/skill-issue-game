using Microsoft.Xna.Framework;

namespace SkillIssue.Tests;

public class PlayerLifeTests
{
    private static LevelRuntime LoadRoom() => new(LevelLoader.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Content", "test_room.json"))));

    [Fact]
    public void MultipleHitsDuringDeathCountOnceAndRespawnAfterDelay()
    {
        var level = LoadRoom();
        var player = new PlayerPhysics { Position = level.SpawnFeet };
        var life = new PlayerLife();
        Assert.True(life.ResolveFrame(true, level, player, "fall", null!));
        Assert.False(life.ResolveFrame(true, level, player, "fall", null!));
        Assert.Equal(1, life.Deaths);
        Assert.True(life.IsDying);
        Assert.False(life.Update(0.64, level, player));
        Assert.True(life.IsDying);
        Assert.True(life.Update(0.02, level, player));
        Assert.False(life.IsDying);
        Assert.Equal(level.SpawnFeet, player.Position);
        Assert.Equal(Vector2.Zero, player.Velocity);
        Assert.False(life.Update(1, level, player));
        Assert.True(life.ResolveFrame(true, level, player, "fall", null!));
        Assert.Equal(2, life.Deaths);
    }

    [Fact]
    public void RespawnUsesCheckpointAndResetsActivatedTraps()
    {
        var level = LoadRoom();
        level.Update(new Vector2(320, 160));
        level.UpdateTraps(0.01, new Vector2(350, 160), new Vector2(370, 160), false);
        level.UpdateTraps(0.4, new Vector2(370, 160), new Vector2(400, 160), false);
        Assert.Equal(TrapState.Active, level.Traps[1].State);
        var player = new PlayerPhysics { Position = new Vector2(408, 160) };
        player.Update(1f / 60, 1, false, false, true);
        var life = new PlayerLife();
        life.ResolveFrame(true, level, player, "hidden_spikes", "spikes_01");
        Assert.True(life.Update(0.65, level, player));
        Assert.Equal(new Vector2(320, 160), player.Position);
        Assert.Equal(Vector2.Zero, player.Velocity);
        Assert.All(level.Traps, trap => Assert.Equal(TrapState.Dormant, trap.State));
        Assert.False(level.IsLethal(player.Position, player.Position));
    }

    [Fact]
    public void LethalContactTakesPriorityOverExitAndIsCountedOnce()
    {
        var level = LoadRoom();
        var player = new PlayerPhysics { Position = new Vector2(568, 160) };
        var life = new PlayerLife();
        Assert.True(life.ResolveFrame(true, level, player, "fall", null!));
        Assert.False(life.ResolveFrame(true, level, player, "fall", null!));
        Assert.False(level.Completed);
        Assert.Equal(1, life.Deaths);
        life.Update(0.65, level, player);
        player.Position = new Vector2(568, 160);
        Assert.False(life.ResolveFrame(false, level, player, "", null!));
        Assert.True(level.Completed);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    public void RejectsInvalidElapsedTime(double dt)
    {
        var level = LoadRoom();
        Assert.Throws<ArgumentOutOfRangeException>(() => new PlayerLife().Update(dt, level, new PlayerPhysics()));
    }
}

using System.Text.Json.Nodes;
using Microsoft.Xna.Framework;

namespace SkillIssue.Tests;

public class LevelRuntimeTests
{
    [Fact]
    public void ShippedTestRoomLoadsFromCopiedContent()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Content", "test_room.json");
        var runtime = new LevelRuntime(LevelLoader.Parse(File.ReadAllText(path)));
        Assert.Equal(new Vector2(48, 160), runtime.SpawnFeet);
        Assert.Single(runtime.Checkpoints);
        Assert.Equal(640, runtime.Width);
        Assert.Equal(3, runtime.Traps.Length);
    }

    private static LevelDefinition LoadFixture(bool withTrap = false)
    {
        var root = JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "level-valid.json")))!;
        if (!withTrap) root["traps"] = new JsonArray();
        return LevelLoader.Parse(root.ToJsonString());
    }

    [Fact]
    public void BuildsWorldFromValidatedLevel()
    {
        var runtime = new LevelRuntime(LoadFixture());
        Assert.Equal(new Vector2(24, 64), runtime.SpawnFeet);
        Assert.Equal(new Vector2(24, 64), runtime.RespawnFeet);
        Assert.Equal(128, runtime.Width);
        Assert.Equal(80, runtime.Height);
        Assert.Contains(new Rectangle(0, 64, 16, 16), runtime.Solids);
        Assert.Equal(8, runtime.Solids.Length);
    }

    [Fact]
    public void CheckpointAndExitActivateWhenPlayerOverlaps()
    {
        var runtime = new LevelRuntime(LoadFixture());
        runtime.Update(new Vector2(24, 64));
        Assert.Equal(new Vector2(24, 64), runtime.RespawnFeet);
        Assert.False(runtime.Completed);
        runtime.Update(new Vector2(48, 64));
        Assert.Equal("cp_01", runtime.CheckpointId);
        Assert.Equal(new Vector2(48, 64), runtime.RespawnFeet);
        runtime.Update(new Vector2(104, 64));
        Assert.True(runtime.Completed);
        runtime.Update(new Vector2(24, 64));
        Assert.True(runtime.Completed);
        Assert.Equal("cp_01", runtime.CheckpointId);
    }

    [Fact]
    public void LoadsSupportedFakePlatform()
    {
        var runtime = new LevelRuntime(LoadFixture(withTrap: true));
        Assert.Single(runtime.Traps);
        Assert.Equal("trap_01", runtime.Traps[0].Id);
    }

    [Fact]
    public void RejectsSpawnWithoutSupportingGround()
    {
        var root = JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "level-valid.json")))!;
        root["tileLayers"]![0]!["rows"]![4] = "........";
        Assert.Contains("spawnFeet", Assert.Throws<LevelFormatException>(() => LevelLoader.Parse(root.ToJsonString())).Message);
    }
}

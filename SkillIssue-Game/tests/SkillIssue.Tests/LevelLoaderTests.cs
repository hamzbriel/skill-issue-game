using System.Text.Json.Nodes;

namespace SkillIssue.Tests;

public class LevelLoaderTests
{
    private static string Fixture => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "level-valid.json"));

    [Theory]
    [InlineData("distance", 100, "path")]
    [InlineData("periodSeconds", 0, "periodSeconds")]
    public void RejectsInvalidMovingHazardPathOrPeriod(string field, double value, string expected)
    {
        var root = JsonNode.Parse(Fixture)!;
        var trap = root["traps"]![0]!;
        trap["family"] = "moving_hazard";
        trap["trigger"] = JsonNode.Parse("{\"type\":\"on_timer\",\"rect\":{\"x\":64,\"y\":16,\"w\":8,\"h\":8}}");
        trap["params"] = JsonNode.Parse("{\"hazardRect\":{\"x\":64,\"y\":16,\"w\":8,\"h\":8},\"distance\":32,\"periodSeconds\":2}");
        trap["params"]![field] = value;
        Assert.Contains(expected, Assert.Throws<LevelFormatException>(() => LevelLoader.Parse(root.ToJsonString())).Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void LoadsValidFixture()
    {
        var level = LevelLoader.Parse(Fixture);
        Assert.Equal("test_level", level.Id);
        Assert.Equal(8, level.WidthTiles);
        Assert.Equal("########", level.TileLayers[0].Rows[4]);
        Assert.Equal("fake_platform", level.Traps[0].Family);
    }

    [Theory]
    [InlineData("version", "schemaVersion")]
    [InlineData("rows", "rows")]
    [InlineData("duplicate", "cp_01")]
    [InlineData("exit", "exit")]
    [InlineData("spawn", "spawnFeet")]
    [InlineData("family", "family")]
    [InlineData("trigger", "trigger")]
    [InlineData("parameter", "warningSeconds")]
    public void RejectsInvalidLevelWithUsefulError(string mutation, string expected)
    {
        var root = JsonNode.Parse(Fixture)!;
        switch (mutation)
        {
            case "version": root["schemaVersion"] = 2; break;
            case "rows": root["tileLayers"]![0]!["rows"]![0] = ".."; break;
            case "duplicate": root["traps"]![0]!["id"] = "cp_01"; break;
            case "exit": root["exit"]!["isReal"] = false; break;
            case "spawn": root["spawnFeet"]!["y"] = 70; break;
            case "family": root["traps"]![0]!["family"] = "unknown"; break;
            case "trigger": root["traps"]![0]!["trigger"]!["rect"]!["w"] = 0; break;
            case "parameter": root["traps"]![0]!["params"]!["warningSeconds"] = -1; break;
        }
        var error = Assert.Throws<LevelFormatException>(() => LevelLoader.Parse(root.ToJsonString()));
        Assert.Contains(expected, error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RejectsMalformedJsonAndMissingRequiredField()
    {
        Assert.Throws<LevelFormatException>(() => LevelLoader.Parse("{"));
        var root = JsonNode.Parse(Fixture)!.AsObject();
        root.Remove("spawnFeet");
        Assert.Contains("spawnFeet", Assert.Throws<LevelFormatException>(() => LevelLoader.Parse(root.ToJsonString())).Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void MissingTextKeysUseSafeFallbacks()
    {
        var root = JsonNode.Parse(Fixture)!;
        root["displayNameKey"] = null;
        root["traps"]![0]!["messageKey"] = null;
        var level = LevelLoader.Parse(root.ToJsonString());
        Assert.Equal("test_level", level.DisplayNameKey);
        Assert.Equal("", level.Traps[0].MessageKey);
    }

    [Theory]
    [InlineData("hidden_spikes")]
    [InlineData("falling_block")]
    public void RejectsTrapFamiliesWithoutRequiredParameters(string family)
    {
        var root = JsonNode.Parse(Fixture)!;
        root["traps"]![0]!["family"] = family;
        root["traps"]![0]!["trigger"]!["type"] = "on_player_enter";
        Assert.Contains("params", Assert.Throws<LevelFormatException>(() => LevelLoader.Parse(root.ToJsonString())).Message);
    }

    [Fact]
    public void RejectsFakePlatformWithoutMatchingSolidTile()
    {
        var root = JsonNode.Parse(Fixture)!;
        root["traps"]![0]!["trigger"]!["rect"]!["y"] = 48;
        Assert.Contains("solid tiles", Assert.Throws<LevelFormatException>(() => LevelLoader.Parse(root.ToJsonString())).Message);
    }

    [Fact]
    public void RejectsTriggerOverlappingSpawn()
    {
        var root = JsonNode.Parse(Fixture)!;
        var trap = root["traps"]![0]!;
        trap["family"] = "hidden_spikes";
        trap["trigger"]!["type"] = "on_player_enter";
        trap["trigger"]!["rect"] = JsonNode.Parse("{\"x\":16,\"y\":32,\"w\":16,\"h\":32}");
        trap["params"] = JsonNode.Parse("{\"warningSeconds\":0.25,\"activeSeconds\":0.5,\"hazardRect\":{\"x\":80,\"y\":48,\"w\":16,\"h\":16}}");
        Assert.Contains("spawn", Assert.Throws<LevelFormatException>(() => LevelLoader.Parse(root.ToJsonString())).Message);
    }

    [Theory]
    [InlineData("speed", "speed")]
    [InlineData("distance", "dropDistance")]
    [InlineData("solid", "solid")]
    public void RejectsInvalidFallingBlock(string mutation, string expected)
    {
        var root = JsonNode.Parse(Fixture)!;
        var trap = root["traps"]![0]!;
        trap["family"] = "falling_block";
        trap["trigger"]!["type"] = "on_player_enter";
        trap["trigger"]!["rect"] = JsonNode.Parse("{\"x\":64,\"y\":32,\"w\":16,\"h\":32}");
        trap["params"] = JsonNode.Parse("{\"warningSeconds\":0.25,\"activeSeconds\":1,\"speed\":120,\"dropDistance\":40,\"hazardRect\":{\"x\":80,\"y\":16,\"w\":16,\"h\":16}}");
        if (mutation == "speed") trap["params"]!["speed"] = 0;
        if (mutation == "distance") trap["params"]!["dropDistance"] = 100;
        if (mutation == "solid")
        {
            root["heightTiles"] = 6;
            root["tileLayers"]![0]!["rows"]!.AsArray().Add("........");
            trap["params"]!["hazardRect"]!["y"] = 64;
            trap["params"]!["dropDistance"] = 1;
        }
        Assert.Contains(expected, Assert.Throws<LevelFormatException>(() => LevelLoader.Parse(root.ToJsonString())).Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void SignCoordinatesAreValidatedAndUnknownTextFallsBack()
    {
        var root = JsonNode.Parse(Fixture)!;
        root["signs"] = JsonNode.Parse("[{\"id\":\"sign_01\",\"position\":{\"x\":-1,\"y\":16},\"messageKey\":\"missing\"}]");
        Assert.Contains("sign_01", Assert.Throws<LevelFormatException>(() => LevelLoader.Parse(root.ToJsonString())).Message);
        Assert.Equal("...", LevelStrings.Resolve("missing", "..."));
    }
}

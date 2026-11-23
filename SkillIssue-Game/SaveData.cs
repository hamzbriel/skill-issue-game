#nullable enable
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SkillIssue;

public static class LevelCatalog
{
    private static readonly string[] LevelIds = { "l1_trust_issues", "l2_greed_issues", "l3_gravity_issues", "l4_anger_issues", "l5_skill_issue" };
    public static IReadOnlyList<string> Ids { get; } = Array.AsReadOnly(LevelIds);
    public static int IndexOf(string? id) => Array.IndexOf(LevelIds, id);
    public static bool IsAvailable(int index) => index >= 0 && index < LevelIds.Length;
}

public sealed class SaveSettings
{
    [JsonRequired] public double MasterVolume { get; set; } = 0.8;
    [JsonRequired] public double MusicVolume { get; set; } = 0.6;
    [JsonRequired] public double SfxVolume { get; set; } = 0.8;
    [JsonRequired] public bool Mute { get; set; }
    [JsonRequired] public bool ReducedShake { get; set; }
}

public sealed class SaveData
{
    [JsonRequired] public int SchemaVersion { get; set; } = 1;
    [JsonRequired] public List<string> UnlockedLevelIds { get; set; } = new() { LevelCatalog.Ids[0] };
    [JsonRequired] public List<string> CompletedLevelIds { get; set; } = new();
    [JsonRequired] public int TotalDeaths { get; set; }
    public Dictionary<string, int> BestDeathsByLevel { get; set; } = new(StringComparer.Ordinal);
    [JsonRequired] public SaveSettings Settings { get; set; } = new();

    public bool CompleteLevel(string id, int deaths)
    {
        int index = LevelCatalog.IndexOf(id);
        if (index < 0 || deaths < 0 || !UnlockedLevelIds.Contains(id)) return false;
        if (!CompletedLevelIds.Contains(id)) CompletedLevelIds.Add(id);
        if (index + 1 < LevelCatalog.Ids.Count && !UnlockedLevelIds.Contains(LevelCatalog.Ids[index + 1]))
            UnlockedLevelIds.Add(LevelCatalog.Ids[index + 1]);
        if (!BestDeathsByLevel.TryGetValue(id, out int previous) || deaths < previous) BestDeathsByLevel[id] = deaths;
        return true;
    }
}

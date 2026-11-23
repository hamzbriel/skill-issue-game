#nullable enable
namespace SkillIssue;

public static class LevelStrings
{
    public static string Resolve(string? key, string fallback) => key switch
    {
        "level.l1.name" => "TRUST ISSUES",
        "level.l2.name" => "GREED ISSUES",
        "level.l3.name" => "GRAVITY ISSUES",
        "level.l4.name" => "ANGER ISSUES",
        "level.l5.name" => "SKILL ISSUE",
        "sign.l5.start" => "FINAL LEVEL. YOU GOT THIS. MAYBE.",
        "sign.l5.clue" => "SOME DOORS ARE JUST DECORATION.",
        "sign.l4.pause" => "TAKE A BREATH. WATCH EACH TRAP.",
        "sign.l3.timing" => "WATCH THE PATTERN. TIME YOUR JUMP.",
        "sign.l2.reward" => "FREE STUFF. PROBABLY SAFE.",
        "sign.l2.clue" => "LOOK FOR ODD SPARKLES.",
        "sign.l1.controls" => "A D MOVE. SPACE JUMP.",
        "sign.l1.safe" => "100% SAFE.",
        _ => fallback
    };
}

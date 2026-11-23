using Microsoft.Xna.Framework;

namespace SkillIssue;

// Original code-native pixel palettes and patterns for the five worlds.
public readonly record struct WorldPalette(Color Sky, Color Ground, Color Edge, Color Shadow, Color Distant);

public static class WorldArt
{
    public static WorldPalette ForTheme(string theme) => theme switch
    {
        "mint_meadow" => new(new Color(188, 231, 245), new Color(108, 175, 145), new Color(156, 232, 192), new Color(81, 141, 117), new Color(160, 208, 208)),
        "candy_pink" => new(new Color(255, 205, 224), new Color(182, 101, 130), new Color(255, 226, 165), new Color(148, 72, 106), new Color(230, 163, 192)),
        "lavender_sky" => new(new Color(208, 202, 245), new Color(112, 103, 167), new Color(191, 179, 239), new Color(87, 81, 139), new Color(178, 172, 220)),
        "coral_danger" => new(new Color(255, 192, 181), new Color(160, 79, 92), new Color(255, 218, 177), new Color(124, 61, 80), new Color(229, 150, 147)),
        "void_neon" => new(new Color(27, 24, 43), new Color(57, 79, 74), new Color(183, 247, 107), new Color(34, 54, 54), new Color(57, 59, 83)),
        _ => new(Color.CornflowerBlue, Color.DarkSlateGray, Color.LightSlateGray, Color.Black, Color.SlateGray)
    };

    public static int TileVariant(int x, int y, string theme) => ((x / 16) + (y / 16) + theme.Length) & 1;
}

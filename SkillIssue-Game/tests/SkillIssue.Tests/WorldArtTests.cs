namespace SkillIssue.Tests;

public class WorldArtTests
{
    [Fact]
    public void FiveWorldsHaveDistinctPalettesAndStableTileVariants()
    {
        string[] names = { "mint_meadow", "candy_pink", "lavender_sky", "coral_danger", "void_neon" };
        var palettes = names.Select(WorldArt.ForTheme).ToArray();
        Assert.Equal(5, palettes.Select(p => p.Sky).Distinct().Count());
        Assert.Equal(5, palettes.Select(p => p.Ground).Distinct().Count());
        foreach (var theme in names)
            Assert.Equal(WorldArt.TileVariant(112, 160, theme), WorldArt.TileVariant(112, 160, theme));
        Assert.Equal(2, new[] { WorldArt.TileVariant(112, 160, names[0]), WorldArt.TileVariant(128, 160, names[0]) }.Distinct().Count());
    }
}

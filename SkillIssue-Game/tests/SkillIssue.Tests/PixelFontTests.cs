namespace SkillIssue.Tests;

public class PixelFontTests
{
    [Fact]
    public void SupportsMessageCharactersAndFallsBackForUnknownCharacters()
    {
        foreach (char character in "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 .,?!':-%")
        {
            string glyph = PixelFont.GetGlyph(character);
            Assert.Equal(35, glyph.Length);
            Assert.All(glyph, pixel => Assert.True(pixel == '#' || pixel == '.'));
        }
        Assert.Equal(PixelFont.GetGlyph('?'), PixelFont.GetGlyph('@'));
        foreach (char digit in "0123456789") Assert.NotEqual(PixelFont.GetGlyph('?'), PixelFont.GetGlyph(digit));
        Assert.NotEqual(PixelFont.GetGlyph('?'), PixelFont.GetGlyph('%'));
        Assert.Contains('#', PixelFont.GetGlyph('A'));
        Assert.DoesNotContain('#', PixelFont.GetGlyph(' '));
    }
}

using Microsoft.Xna.Framework;

namespace SkillIssue.Tests;

public class PixelViewportTests
{
    [Theory]
    [InlineData(640, 360, 0, 0, 640, 360)]
    [InlineData(1280, 720, 0, 0, 1280, 720)]
    [InlineData(960, 540, 0, 0, 960, 540)]
    [InlineData(1920, 1080, 0, 0, 1920, 1080)]
    [InlineData(1000, 700, 20, 80, 960, 540)]
    [InlineData(160, 90, 0, 0, 160, 90)]
    [InlineData(200, 100, 11, 0, 177, 100)]
    [InlineData(0, 0, 0, 0, 0, 0)]
    public void CentersLargestFittingViewport(int width, int height, int x, int y, int expectedWidth, int expectedHeight)
    {
        Assert.Equal(new Rectangle(x, y, expectedWidth, expectedHeight), PixelViewport.Calculate(width, height));
    }
}

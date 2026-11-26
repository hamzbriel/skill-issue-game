namespace SkillIssue.Tests;

public class BobSpriteTests
{
    [Fact]
    public void SpriteKeepsItsSizeHairAndMirrorsWithoutChangingCollider()
    {
        Assert.Equal(24, BobSprite.Size);
        Assert.Equal(14, SolidCollision.Width);
        Assert.Equal(20, SolidCollision.Height);
        Assert.Equal('O', BobSprite.Pixel(PlayerAnimationState.Idle, 0, 10, 0, false));
        for (int y = 0; y < BobSprite.Size; y++)
            for (int x = 0; x < BobSprite.Size; x++)
                Assert.Equal(BobSprite.Pixel(PlayerAnimationState.Idle, 0, x, y, false), BobSprite.Pixel(PlayerAnimationState.Idle, 0, BobSprite.Size - 1 - x, y, true));
    }

    [Fact]
    public void RunAndDeathFramesChangeTheSprite()
    {
        bool runDiffers = false, deathDiffers = false;
        for (int y = 0; y < BobSprite.Size; y++)
            for (int x = 0; x < BobSprite.Size; x++)
            {
                runDiffers |= BobSprite.Pixel(PlayerAnimationState.Run, 0, x, y, false) != BobSprite.Pixel(PlayerAnimationState.Run, 1, x, y, false);
                deathDiffers |= BobSprite.Pixel(PlayerAnimationState.Death, 0, x, y, false) != BobSprite.Pixel(PlayerAnimationState.Death, 3, x, y, false);
            }
        Assert.True(runDiffers);
        Assert.True(deathDiffers);
    }
}

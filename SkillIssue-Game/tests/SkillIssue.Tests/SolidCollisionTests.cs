using Microsoft.Xna.Framework;

namespace SkillIssue.Tests;

public class SolidCollisionTests
{
    [Fact]
    public void StopsAtFloorEvenWhenMovingFast()
    {
        var result = SolidCollision.Move(new Vector2(50, 50), new Vector2(0, 200), 1f, new[] { new Rectangle(0, 100, 100, 2) });
        Assert.Equal(new Vector2(50, 100), result.Position);
        Assert.Equal(0f, result.Velocity.Y);
        Assert.True(result.Grounded);
    }

    [Theory]
    [InlineData(40, 100, 83)]
    [InlineData(140, -100, 117)]
    public void StopsAtWallsFromEitherSide(float x, float speed, float expectedX)
    {
        var result = SolidCollision.Move(new Vector2(x, 100), new Vector2(speed, 0), 1f, new[] { new Rectangle(90, 60, 20, 80) });
        Assert.Equal(expectedX, result.Position.X);
        Assert.Equal(0f, result.Velocity.X);
        Assert.False(result.Grounded);
    }

    [Fact]
    public void StopsAtCeilingWithoutBecomingGrounded()
    {
        var result = SolidCollision.Move(new Vector2(50, 140), new Vector2(0, -100), 1f, new[] { new Rectangle(0, 80, 100, 10) });
        Assert.Equal(110f, result.Position.Y);
        Assert.Equal(0f, result.Velocity.Y);
        Assert.False(result.Grounded);
    }

    [Fact]
    public void ResolvesHorizontalBeforeVerticalAtCorner()
    {
        var result = SolidCollision.Move(new Vector2(70, 80), new Vector2(30, 30), 1f, new[] { new Rectangle(90, 100, 40, 20) });
        Assert.Equal(new Vector2(100, 100), result.Position);
        Assert.True(result.Grounded);
    }

    [Fact]
    public void NearestWallWinsRegardlessOfSolidOrder()
    {
        var result = SolidCollision.Move(new Vector2(20, 100), new Vector2(200, 0), 1f,
            new[] { new Rectangle(150, 70, 10, 60), new Rectangle(80, 70, 10, 60) });
        Assert.Equal(73f, result.Position.X);
    }
}

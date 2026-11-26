using Microsoft.Xna.Framework;

namespace SkillIssue.Tests;

public class PlayerCameraTests
{
    [Fact]
    public void FollowsPlayerAndClampsToWorldBounds()
    {
        var camera = new PlayerCamera(960, 360);
        camera.Update(new Vector2(20, 30), 0, 1f);
        Assert.Equal(Vector2.Zero, camera.Position);
        camera.Update(new Vector2(500, 190), 0, 1f);
        Assert.Equal(new Vector2(340, 100), camera.Position);
        camera.Update(new Vector2(950, 350), 0, 1f);
        Assert.Equal(new Vector2(640, 180), camera.Position);
    }

    [Fact]
    public void CameraUsesWholePixelsAndHandlesSmallWorld()
    {
        var camera = new PlayerCamera(960, 360);
        camera.Update(new Vector2(500.4f, 190.4f), 0, 1f);
        Assert.Equal(new Vector2(340, 100), camera.Position);
        var small = new PlayerCamera(200, 100);
        small.Update(new Vector2(100, 50), 1, 1f);
        Assert.Equal(Vector2.Zero, small.Position);
    }

    [Fact]
    public void LookaheadChangesGraduallyAndIsBounded()
    {
        var camera = new PlayerCamera(960, 180);
        camera.Update(new Vector2(500, 90), 1, 0.1f);
        Assert.Equal(348f, camera.Position.X);
        camera.Update(new Vector2(500, 90), 1, 1f);
        Assert.Equal(364f, camera.Position.X);
        camera.Update(new Vector2(500, 90), -1, 0.1f);
        Assert.Equal(356f, camera.Position.X);
    }
}

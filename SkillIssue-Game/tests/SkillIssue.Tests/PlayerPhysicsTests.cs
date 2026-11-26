namespace SkillIssue.Tests;

public class PlayerPhysicsTests
{
    private const float Dt = 1f / 60f;

    [Fact]
    public void ResetClearsVelocityAndBufferedJump()
    {
        var player = new PlayerPhysics();
        player.Update(Dt, 1, true, false, false);
        player.Reset(new Microsoft.Xna.Framework.Vector2(48, 64));
        Assert.Equal(new Microsoft.Xna.Framework.Vector2(48, 64), player.Position);
        Assert.Equal(Microsoft.Xna.Framework.Vector2.Zero, player.Velocity);
        player.Update(Dt, 0, false, false, true);
        Assert.True(player.Velocity.Y >= 0);
    }

    [Fact]
    public void MovesAtSpecifiedSpeedAndCapsFallingSpeed()
    {
        var player = new PlayerPhysics();
        player.Update(Dt, 1, false, false, false);
        Assert.Equal(105f * Dt, player.Position.X, 4);
        for (int i = 0; i < 120; i++) player.Update(Dt, 0, false, false, false);
        Assert.Equal(300f, player.Velocity.Y);
    }

    [Fact]
    public void CoyoteJumpWorksBrieflyButNotAfterExpiry()
    {
        var player = new PlayerPhysics();
        player.Update(Dt, 0, false, false, true);
        player.Update(Dt, 0, true, false, false);
        Assert.True(player.Velocity.Y < 0);

        var late = new PlayerPhysics();
        late.Update(Dt, 0, false, false, true);
        for (int i = 0; i < 8; i++) late.Update(Dt, 0, false, false, false);
        late.Update(Dt, 0, true, false, false);
        Assert.True(late.Velocity.Y > 0);
    }

    [Fact]
    public void BufferedJumpTriggersOnLandingWithinWindow()
    {
        var player = new PlayerPhysics();
        player.Update(Dt, 0, true, false, false);
        player.Update(Dt, 0, false, false, false);
        player.Update(Dt, 0, false, false, true);
        Assert.True(player.Velocity.Y < 0);

        var late = new PlayerPhysics();
        late.Update(Dt, 0, true, false, false);
        for (int i = 0; i < 8; i++) late.Update(Dt, 0, false, false, false);
        late.Update(Dt, 0, false, false, true);
        Assert.True(late.Velocity.Y >= 0);
    }

    [Fact]
    public void ReleasingJumpCutsAscentAndCannotDoubleJump()
    {
        var full = new PlayerPhysics();
        var shortJump = new PlayerPhysics();
        full.Update(Dt, 0, true, false, true);
        shortJump.Update(Dt, 0, true, false, true);
        full.Update(Dt, 0, false, false, false);
        shortJump.Update(Dt, 0, false, true, false);
        Assert.True(shortJump.Velocity.Y > full.Velocity.Y);
        float velocity = full.Velocity.Y;
        full.Update(Dt, 0, true, false, false);
        Assert.True(full.Velocity.Y > velocity);
    }
}

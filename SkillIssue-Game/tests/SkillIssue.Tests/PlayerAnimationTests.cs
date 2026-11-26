namespace SkillIssue.Tests;

public class PlayerAnimationTests
{
    [Theory]
    [InlineData(true, 0f, 0f, false, PlayerAnimationState.Idle)]
    [InlineData(true, 105f, 0f, false, PlayerAnimationState.Run)]
    [InlineData(false, 105f, -30f, false, PlayerAnimationState.Jump)]
    [InlineData(false, 0f, 30f, false, PlayerAnimationState.Fall)]
    [InlineData(true, 105f, 0f, true, PlayerAnimationState.Death)]
    public void SelectsStateFromPhysicsAndDeath(bool grounded, float vx, float vy, bool dead, PlayerAnimationState expected)
    {
        var animation = new PlayerAnimation();
        animation.Update(0f, grounded, vx, vy, dead);
        Assert.Equal(expected, animation.State);
    }

    [Fact]
    public void LoopsRunFramesAndResetsOnStateChange()
    {
        var animation = new PlayerAnimation();
        animation.Update(0f, true, 105f, 0f, false);
        animation.Update(0.2f, true, 105f, 0f, false);
        Assert.Equal(2, animation.Frame);
        animation.Update(0.4f, true, 105f, 0f, false);
        Assert.Equal(0, animation.Frame);
        animation.Update(0f, false, 0f, -10f, false);
        Assert.Equal(PlayerAnimationState.Jump, animation.State);
        Assert.Equal(0, animation.Frame);
    }

    [Fact]
    public void DeathStopsOnLastFrameUntilStateChanges()
    {
        var animation = new PlayerAnimation();
        animation.Update(0f, true, 0f, 0f, true);
        animation.Update(2f, true, 0f, 0f, true);
        Assert.Equal(3, animation.Frame);
        animation.Update(0f, true, 0f, 0f, false);
        Assert.Equal(PlayerAnimationState.Idle, animation.State);
        Assert.Equal(0, animation.Frame);
    }
}

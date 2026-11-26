using Microsoft.Xna.Framework.Input;

namespace SkillIssue.Tests;

public class KeyboardInputTests
{
    [Fact]
    public void ReportsPressHoldAndReleaseOnce()
    {
        var input = new KeyboardInput();
        input.Update(new KeyboardState(Keys.A), true);
        Assert.True(input.IsDown(Keys.A));
        Assert.True(input.IsPressed(Keys.A));
        Assert.False(input.IsReleased(Keys.A));

        input.Update(new KeyboardState(Keys.A), true);
        Assert.True(input.IsDown(Keys.A));
        Assert.False(input.IsPressed(Keys.A));

        input.Update(new KeyboardState(), true);
        Assert.False(input.IsDown(Keys.A));
        Assert.True(input.IsReleased(Keys.A));
        input.Update(new KeyboardState(), true);
        Assert.False(input.IsReleased(Keys.A));
    }

    [Fact]
    public void FocusLossClearsKeysAndRegainDoesNotCreatePress()
    {
        var input = new KeyboardInput();
        input.Update(new KeyboardState(Keys.A), true);
        input.Update(new KeyboardState(Keys.A), false);
        Assert.False(input.IsDown(Keys.A));
        Assert.False(input.IsPressed(Keys.A));
        Assert.False(input.IsReleased(Keys.A));

        input.Update(new KeyboardState(Keys.A), true);
        Assert.True(input.IsDown(Keys.A));
        Assert.False(input.IsPressed(Keys.A));
        input.Update(new KeyboardState(), true);
        Assert.True(input.IsReleased(Keys.A));
        input.Update(new KeyboardState(Keys.A), true);
        Assert.True(input.IsPressed(Keys.A));
    }

    [Fact]
    public void ReleaseWhileUnfocusedDoesNotLeaveKeyHeld()
    {
        var input = new KeyboardInput();
        input.Update(new KeyboardState(Keys.A), true);
        input.Update(new KeyboardState(), false);
        input.Update(new KeyboardState(), true);
        Assert.False(input.IsDown(Keys.A));
        Assert.False(input.IsPressed(Keys.A));
        Assert.False(input.IsReleased(Keys.A));
    }
}

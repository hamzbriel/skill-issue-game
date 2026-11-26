namespace SkillIssue.Tests;

public class UnitTest1
{
    [Fact]
    public void GameUsesMonoGameBaseClass()
    {
        Assert.True(typeof(Microsoft.Xna.Framework.Game).IsAssignableFrom(typeof(Game1)));
    }
}

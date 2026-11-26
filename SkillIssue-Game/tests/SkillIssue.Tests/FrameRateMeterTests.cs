namespace SkillIssue.Tests;

public class FrameRateMeterTests
{
    [Fact]
    public void MeasuresRenderedFramesAgainstWallTime()
    {
        var meter = new FrameRateMeter();
        for (int i = 0; i < 120; i++) meter.RecordFrame();
        Assert.Equal(60, meter.FramesPerSecond(2));
        Assert.Equal(0, meter.FramesPerSecond(0));
    }
}

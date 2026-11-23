namespace SkillIssue;

public sealed class FrameRateMeter
{
    public int Frames { get; private set; }
    public void RecordFrame() => Frames++;
    public double FramesPerSecond(double elapsedSeconds) => elapsedSeconds > 0 ? Frames / elapsedSeconds : 0;
}

namespace SkillIssue.Tests;

public class AudioTests
{
    [Fact]
    public void MixUsesMasterChannelAndMute()
    {
        var settings = new SaveSettings { MasterVolume = 0.5, MusicVolume = 0.4, SfxVolume = 0.8 };
        Assert.Equal(0.2f, AudioMix.Music(settings), 5);
        Assert.Equal(0.4f, AudioMix.Sfx(settings), 5);
        settings.Mute = true;
        Assert.Equal(0, AudioMix.Music(settings));
        Assert.Equal(0, AudioMix.Sfx(settings));
    }

    [Fact]
    public void SynthesizedAudioIsDeterministicAndContainsSound()
    {
        var first = AudioSynthesis.Tone(440, 0.1);
        var second = AudioSynthesis.Tone(440, 0.1);
        Assert.Equal(first, second);
        Assert.NotEmpty(first);
        Assert.Contains(first, b => b != 0);
        var music = AudioSynthesis.Music();
        Assert.True(music.Length > first.Length);
        Assert.Contains(music, b => b != 0);
    }
}

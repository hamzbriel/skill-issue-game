using System;
using System.Buffers.Binary;
using Microsoft.Xna.Framework.Audio;

namespace SkillIssue;

public enum AudioCue { Menu, Jump, Land, Trap, Death, Checkpoint, Complete }

public static class AudioMix
{
    public static float Music(SaveSettings s) => s.Mute ? 0 : (float)Math.Clamp(s.MasterVolume * s.MusicVolume, 0, 1);
    public static float Sfx(SaveSettings s) => s.Mute ? 0 : (float)Math.Clamp(s.MasterVolume * s.SfxVolume, 0, 1);
}

public static class AudioSynthesis
{
    public const int SampleRate = 22050;
    public static byte[] Tone(double frequency, double seconds)
    {
        int count = (int)(SampleRate * seconds);
        var pcm = new byte[count * 2];
        for (int i = 0; i < count; i++)
        {
            double envelope = Math.Min(1, i / 100d) * Math.Min(1, (count - i) / 220d);
            double wave = Math.Sin(2 * Math.PI * frequency * i / SampleRate) >= 0 ? 1 : -1;
            BinaryPrimitives.WriteInt16LittleEndian(pcm.AsSpan(i * 2, 2), (short)(wave * envelope * 2800));
        }
        return pcm;
    }

    public static byte[] Music()
    {
        double[] notes = { 261.63, 329.63, 392, 329.63, 293.66, 349.23, 440, 392 };
        int noteBytes = (int)(SampleRate * 0.25) * 2;
        var result = new byte[noteBytes * notes.Length];
        for (int i = 0; i < notes.Length; i++) Tone(notes[i], 0.25).CopyTo(result, i * noteBytes);
        return result;
    }
}

public sealed class AudioManager : IDisposable
{
    private readonly SoundEffect[] _effects = new SoundEffect[7];
    private SoundEffect _music;
    private SoundEffectInstance _musicInstance;
    private readonly SaveSettings _settings;
    public bool Available { get; private set; }

    public AudioManager(SaveSettings settings)
    {
        _settings = settings;
        try
        {
            double[] frequencies = { 600, 520, 260, 170, 110, 740, 880 };
            for (int i = 0; i < _effects.Length; i++) _effects[i] = new SoundEffect(AudioSynthesis.Tone(frequencies[i], i == 4 ? 0.22 : 0.09), AudioSynthesis.SampleRate, AudioChannels.Mono);
            _music = new SoundEffect(AudioSynthesis.Music(), AudioSynthesis.SampleRate, AudioChannels.Mono);
            _musicInstance = _music.CreateInstance();
            _musicInstance.IsLooped = true;
            _musicInstance.Volume = AudioMix.Music(settings);
            _musicInstance.Play();
            Available = true;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException) { Console.Error.WriteLine($"Audio unavailable: {ex.Message}"); Dispose(); }
    }

    public void ApplySettings()
    {
        if (!Available) return;
        try { _musicInstance.Volume = AudioMix.Music(_settings); }
        catch (Exception ex) when (ex is not OutOfMemoryException) { Disable(ex); }
    }

    public void Play(AudioCue cue)
    {
        if (!Available) return;
        try { _effects[(int)cue].Play(AudioMix.Sfx(_settings), 0, 0); }
        catch (Exception ex) when (ex is not OutOfMemoryException) { Disable(ex); }
    }

    private void Disable(Exception ex) { Console.Error.WriteLine($"Audio unavailable: {ex.Message}"); Dispose(); }
    public void Dispose()
    {
        Available = false;
        try { _musicInstance?.Dispose(); } catch (Exception ex) when (ex is not OutOfMemoryException) { Console.Error.WriteLine($"Audio cleanup: {ex.Message}"); }
        try { _music?.Dispose(); } catch (Exception ex) when (ex is not OutOfMemoryException) { Console.Error.WriteLine($"Audio cleanup: {ex.Message}"); }
        foreach (var effect in _effects)
            try { effect?.Dispose(); } catch (Exception ex) when (ex is not OutOfMemoryException) { Console.Error.WriteLine($"Audio cleanup: {ex.Message}"); }
    }
}

using System;

namespace SkillIssue;

public static class SettingsControl
{
    public static bool Adjust(SaveSettings settings, int selection, int direction)
    {
        if (direction == 0) return false;
        double Step(double value) => Math.Clamp(Math.Round(value * 10 + Math.Sign(direction)) / 10, 0, 1);
        switch (selection)
        {
            case 0: double master = Step(settings.MasterVolume); if (master == settings.MasterVolume) return false; settings.MasterVolume = master; return true;
            case 1: double music = Step(settings.MusicVolume); if (music == settings.MusicVolume) return false; settings.MusicVolume = music; return true;
            case 2: double sfx = Step(settings.SfxVolume); if (sfx == settings.SfxVolume) return false; settings.SfxVolume = sfx; return true;
            case 3: settings.Mute = !settings.Mute; return true;
            case 4: settings.ReducedShake = !settings.ReducedShake; return true;
            default: return false;
        }
    }
}

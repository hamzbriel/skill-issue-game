#nullable enable
using System;

namespace SkillIssue;

public sealed class GameProgress
{
    private const double RetrySeconds = 5;
    private readonly SaveStore? _store;
    private bool _retryPending;
    private double _retryRemaining;
    private string? _loadWarning;

    public GameProgress(SaveStore? store)
    {
        _store = store;
        if (store is null)
        {
            Data = new SaveData();
            Warning = "SAVE UNAVAILABLE. PROGRESS NOT SAVED.";
            return;
        }
        var result = store.Load();
        Data = result.Data;
        if (result.Warning is not null)
        {
            Console.Error.WriteLine($"Save: {result.Warning}");
            _loadWarning = store.CanWrite ? "SAVE WARNING. CHECK PROGRESS." : "SAVE UNAVAILABLE. PROGRESS NOT SAVED.";
        }
        Warning = _loadWarning;
        if (store.NeedsInitialSave) Persist();
    }

    public SaveData Data { get; }
    public string? Warning { get; private set; }

    public void RecordDeath()
    {
        if (Data.TotalDeaths < int.MaxValue) Data.TotalDeaths++;
    }

    public bool CompleteLevel(string id, int deaths)
    {
        if (!Data.CompleteLevel(id, deaths))
        {
            Warning = "PROGRESS INVALID. NOT SAVED.";
            return false;
        }
        return Persist();
    }

    public bool SaveSettings()
    {
        var settings = Data.Settings;
        if (!double.IsFinite(settings.MasterVolume) || !double.IsFinite(settings.MusicVolume) || !double.IsFinite(settings.SfxVolume))
        {
            Warning = "SETTINGS INVALID. NOT SAVED.";
            return false;
        }
        settings.MasterVolume = Math.Clamp(settings.MasterVolume, 0, 1);
        settings.MusicVolume = Math.Clamp(settings.MusicVolume, 0, 1);
        settings.SfxVolume = Math.Clamp(settings.SfxVolume, 0, 1);
        return Persist();
    }

    public void Update(double dt)
    {
        if (!double.IsFinite(dt) || dt < 0) throw new ArgumentOutOfRangeException(nameof(dt));
        if (!_retryPending) return;
        _retryRemaining -= dt;
        if (_retryRemaining <= 0) Persist();
    }

    private bool Persist()
    {
        if (_store is null || !_store.CanWrite)
        {
            Warning = "SAVE UNAVAILABLE. PROGRESS NOT SAVED.";
            _retryPending = false;
            return false;
        }
        if (!_store.TrySave(Data, out string? error))
        {
            Console.Error.WriteLine($"Save failed: {error}");
            Warning = "SAVE FAILED. PROGRESS NOT SAVED.";
            _retryPending = true;
            _retryRemaining = RetrySeconds;
            return false;
        }
        _retryPending = false;
        Warning = _loadWarning;
        return true;
    }
}

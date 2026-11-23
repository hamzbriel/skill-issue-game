#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Cryptography;
using System.Text.Json;

namespace SkillIssue;

public sealed record SaveLoadResult(SaveData Data, string? Warning);

public sealed class SaveStore
{
    private enum ReadStatus { Missing, Valid, Corrupt, Unsupported, Unreadable }
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true };
    private readonly string _directory;
    private readonly string _path;
    private bool _loaded;
    private bool _primaryValid;
    private byte[]? _primaryHash;

    public SaveStore(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        _directory = directory;
        _path = Path.Combine(directory, "save.json");
    }

    public bool CanWrite { get; private set; }
    public bool NeedsInitialSave { get; private set; }

    public SaveLoadResult Load()
    {
        _loaded = true;
        CanWrite = false;
        NeedsInitialSave = false;
        _primaryValid = false;
        var primary = Read(_path, out var data, out var detail, out _primaryHash);
        if (primary == ReadStatus.Valid)
        {
            _primaryValid = true;
            var backupStatus = Read(_path + ".bak", out _, out var backupDetail, out _);
            if (backupStatus == ReadStatus.Unsupported || backupStatus == ReadStatus.Unreadable)
                return new SaveLoadResult(data!, $"Backup save cannot be safely overwritten: {backupDetail}");
            if (backupStatus == ReadStatus.Corrupt)
            {
                if (!Preserve(_path + ".bak", out backupDetail))
                    return new SaveLoadResult(data!, $"Corrupt backup could not be preserved: {backupDetail}");
                detail = (detail + " Corrupt backup was preserved.").Trim();
            }
            CanWrite = true;
            return new SaveLoadResult(data!, detail);
        }
        if (primary == ReadStatus.Unsupported || primary == ReadStatus.Unreadable)
            return new SaveLoadResult(new SaveData(), $"Primary save cannot be safely loaded: {detail}");
        if (primary == ReadStatus.Corrupt && !Preserve(_path, out detail))
            return new SaveLoadResult(new SaveData(), $"Corrupt primary save could not be preserved: {detail}");

        var backup = Read(_path + ".bak", out data, out detail, out _);
        if (backup == ReadStatus.Valid)
        {
            CanWrite = true;
            NeedsInitialSave = true;
            return new SaveLoadResult(data!, $"Primary save {(primary == ReadStatus.Corrupt ? "was corrupt" : "was missing")}; recovered backup. {detail}".Trim());
        }
        if (backup == ReadStatus.Unsupported || backup == ReadStatus.Unreadable)
            return new SaveLoadResult(new SaveData(), $"Backup save cannot be safely loaded: {detail}");
        if (backup == ReadStatus.Corrupt && !Preserve(_path + ".bak", out detail))
            return new SaveLoadResult(new SaveData(), $"Corrupt backup could not be preserved: {detail}");

        CanWrite = true;
        NeedsInitialSave = true;
        return new SaveLoadResult(new SaveData(), primary == ReadStatus.Corrupt || backup == ReadStatus.Corrupt ? "Corrupt save was preserved; using defaults." : null);
    }

    public bool TrySave(SaveData data, out string? error)
    {
        error = null;
        if (!_loaded || !CanWrite) { error = "Save is blocked until the existing data can be safely loaded."; return false; }
        string? tempPath = null;
        try
        {
            byte[] input = JsonSerializer.SerializeToUtf8Bytes(data, Options);
            var validated = Deserialize(input, out _);
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(validated, Options);
            var current = Read(_path, out _, out var currentDetail, out var currentHash);
            if (current == ReadStatus.Unreadable || !HashesMatch(_primaryHash, currentHash))
            {
                CanWrite = false;
                error = $"Primary save changed or became unreadable: {currentDetail}";
                return false;
            }
            if (_primaryValid)
            {
                var backup = Read(_path + ".bak", out _, out var backupDetail, out _);
                if (backup == ReadStatus.Unsupported || backup == ReadStatus.Unreadable ||
                    (backup == ReadStatus.Corrupt && !Preserve(_path + ".bak", out backupDetail)))
                {
                    CanWrite = false;
                    error = $"Backup cannot be safely overwritten: {backupDetail}";
                    return false;
                }
            }
            Directory.CreateDirectory(_directory);
            tempPath = _path + ".tmp-" + Guid.NewGuid().ToString("N");
            using (var stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes);
                stream.Flush(true);
            }
            if (File.Exists(_path)) File.Replace(tempPath, _path, _primaryValid ? _path + ".bak" : null, true);
            else File.Move(tempPath, _path);
            _primaryValid = true;
            _primaryHash = SHA256.HashData(bytes);
            NeedsInitialSave = false;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException or JsonException or InvalidDataException or NotSupportedException or ArgumentException)
        {
            error = ex.Message;
            return false;
        }
        finally
        {
            if (tempPath is not null)
                try { File.Delete(tempPath); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException or ArgumentException) { }
        }
    }

    private static ReadStatus Read(string path, out SaveData? data, out string? detail, out byte[]? hash)
    {
        data = null;
        detail = null;
        hash = null;
        byte[] bytes;
        try { bytes = File.ReadAllBytes(path); }
        catch (FileNotFoundException) { return ReadStatus.Missing; }
        catch (DirectoryNotFoundException) { return ReadStatus.Missing; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException or ArgumentException)
        {
            detail = ex.Message;
            return ReadStatus.Unreadable;
        }
        hash = SHA256.HashData(bytes);
        try
        {
            using var document = JsonDocument.Parse(bytes);
            if (document.RootElement.ValueKind != JsonValueKind.Object || !document.RootElement.TryGetProperty("schemaVersion", out var version) || !version.TryGetInt32(out int schemaVersion))
                throw new InvalidDataException("schemaVersion is required and must be an integer.");
            if (schemaVersion != 1) { detail = $"Unsupported schemaVersion {schemaVersion}."; return ReadStatus.Unsupported; }
            data = Deserialize(bytes, out detail);
            return ReadStatus.Valid;
        }
        catch (Exception ex) when (ex is JsonException or InvalidDataException or InvalidOperationException)
        {
            detail = ex.Message;
            return ReadStatus.Corrupt;
        }
    }

    private static bool HashesMatch(byte[]? first, byte[]? second) =>
        first is null ? second is null : second is not null && first.SequenceEqual(second);

    private static SaveData Deserialize(byte[] bytes, out string? warning)
    {
        var data = JsonSerializer.Deserialize<SaveData>(bytes, Options) ?? throw new InvalidDataException("Save must be an object.");
        if (data.SchemaVersion != 1 || data.UnlockedLevelIds is null || data.CompletedLevelIds is null || data.Settings is null || data.BestDeathsByLevel is null || data.TotalDeaths < 0)
            throw new InvalidDataException("Save has invalid required progress or settings.");
        if (!double.IsFinite(data.Settings.MasterVolume) || !double.IsFinite(data.Settings.MusicVolume) || !double.IsFinite(data.Settings.SfxVolume))
            throw new InvalidDataException("Volume values must be finite.");
        if (data.BestDeathsByLevel.Any(pair => pair.Value < 0)) throw new InvalidDataException("Best death counts cannot be negative.");

        bool adjusted = data.UnlockedLevelIds.RemoveAll(id => LevelCatalog.IndexOf(id) < 0) > 0;
        adjusted |= data.CompletedLevelIds.RemoveAll(id => LevelCatalog.IndexOf(id) < 0) > 0;
        foreach (string id in data.BestDeathsByLevel.Keys.Where(id => LevelCatalog.IndexOf(id) < 0).ToArray())
        {
            data.BestDeathsByLevel.Remove(id);
            adjusted = true;
        }
        data.UnlockedLevelIds = data.UnlockedLevelIds.Distinct(StringComparer.Ordinal).ToList();
        data.CompletedLevelIds = data.CompletedLevelIds.Distinct(StringComparer.Ordinal).ToList();
        if (!data.UnlockedLevelIds.Contains(LevelCatalog.Ids[0])) throw new InvalidDataException("The first level must be unlocked.");
        for (int i = 0; i < LevelCatalog.Ids.Count; i++)
        {
            string id = LevelCatalog.Ids[i];
            if (data.CompletedLevelIds.Contains(id) && !data.UnlockedLevelIds.Contains(id)) throw new InvalidDataException($"Completed level '{id}' is locked.");
            if (i > 0 && data.UnlockedLevelIds.Contains(id) && !data.CompletedLevelIds.Contains(LevelCatalog.Ids[i - 1])) throw new InvalidDataException($"Level '{id}' is unlocked out of order.");
            if (i + 1 < LevelCatalog.Ids.Count && data.CompletedLevelIds.Contains(id) && !data.UnlockedLevelIds.Contains(LevelCatalog.Ids[i + 1])) throw new InvalidDataException($"Completion of '{id}' did not unlock the next level.");
        }
        double master = Math.Clamp(data.Settings.MasterVolume, 0, 1);
        double music = Math.Clamp(data.Settings.MusicVolume, 0, 1);
        double sfx = Math.Clamp(data.Settings.SfxVolume, 0, 1);
        adjusted |= master != data.Settings.MasterVolume || music != data.Settings.MusicVolume || sfx != data.Settings.SfxVolume;
        data.Settings.MasterVolume = master;
        data.Settings.MusicVolume = music;
        data.Settings.SfxVolume = sfx;
        warning = adjusted ? "Unknown level IDs were ignored or volume settings were clamped." : null;
        return data;
    }

    private static bool Preserve(string path, out string? error)
    {
        try
        {
            File.Copy(path, path + ".corrupt-" + Guid.NewGuid().ToString("N"));
            error = null;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException or ArgumentException)
        {
            error = ex.Message;
            return false;
        }
    }
}

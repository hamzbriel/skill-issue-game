using System.Text.Json.Nodes;

namespace SkillIssue.Tests;

public sealed class SaveStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "skillissue-save-test-" + Guid.NewGuid().ToString("N"));
    private string SavePath => Path.Combine(_directory, "save.json");

    [Fact]
    public void SettingsControlsPersistChangesAcrossReload()
    {
        var progress = new GameProgress(new SaveStore(_directory));
        Assert.True(SettingsControl.Adjust(progress.Data.Settings, 0, -1));
        Assert.True(SettingsControl.Adjust(progress.Data.Settings, 3, 1));
        Assert.True(SettingsControl.Adjust(progress.Data.Settings, 4, 1));
        Assert.True(progress.SaveSettings());
        var settings = new GameProgress(new SaveStore(_directory)).Data.Settings;
        Assert.Equal(0.7, settings.MasterVolume);
        Assert.True(settings.Mute);
        Assert.True(settings.ReducedShake);
    }

    [Fact]
    public void FinalCompletionSurvivesReloadAndEarlierLevelsRemainUnlocked()
    {
        var progress = new GameProgress(new SaveStore(_directory));
        foreach (string id in LevelCatalog.Ids) Assert.True(progress.CompleteLevel(id, 2));
        var reloaded = new GameProgress(new SaveStore(_directory));
        Assert.Equal(LevelCatalog.Ids, reloaded.Data.CompletedLevelIds);
        Assert.Equal(LevelCatalog.Ids, reloaded.Data.UnlockedLevelIds);
        Assert.True(reloaded.CompleteLevel(LevelCatalog.Ids[0], 1));
        Assert.Equal(LevelCatalog.Ids, new GameProgress(new SaveStore(_directory)).Data.CompletedLevelIds);
    }

    public void Dispose()
    {
        if (!Directory.Exists(_directory)) return;
        foreach (string file in Directory.EnumerateFiles(_directory)) File.Delete(file);
        Directory.Delete(_directory);
    }

    [Fact]
    public void NewSaveAndCompletionPersistWithoutRelockingOrDuplicateUnlocks()
    {
        var store = new SaveStore(_directory);
        var load = store.Load();
        Assert.Null(load.Warning);
        Assert.Equal(new[] { "l1_trust_issues" }, load.Data.UnlockedLevelIds);
        Assert.True(store.TrySave(load.Data, out _));
        Assert.True(load.Data.CompleteLevel("l1_trust_issues", 4));
        load.Data.TotalDeaths = 4;
        Assert.True(store.TrySave(load.Data, out _));
        Assert.True(store.TrySave(load.Data, out _));

        var reopened = new SaveStore(_directory).Load().Data;
        Assert.Equal(4, reopened.TotalDeaths);
        Assert.Contains("l1_trust_issues", reopened.CompletedLevelIds);
        Assert.Contains("l2_greed_issues", reopened.UnlockedLevelIds);
        Assert.True(reopened.CompleteLevel("l1_trust_issues", 2));
        Assert.Equal(2, reopened.BestDeathsByLevel["l1_trust_issues"]);
        Assert.Single(reopened.UnlockedLevelIds, id => id == "l2_greed_issues");
        Assert.False(reopened.CompleteLevel("l3_gravity_issues", 0));
    }

    [Fact]
    public void SettingsSurviveRestartAndInvalidVolumesAreClamped()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(SavePath, """
            {"schemaVersion":1,"unlockedLevelIds":["l1_trust_issues","unknown_level"],"completedLevelIds":[],"totalDeaths":0,
             "settings":{"masterVolume":2,"musicVolume":-1,"sfxVolume":0.4,"mute":true,"reducedShake":true}}
            """);
        var store = new SaveStore(_directory);
        var load = store.Load();
        Assert.NotNull(load.Warning);
        Assert.Equal(1, load.Data.Settings.MasterVolume);
        Assert.Equal(0, load.Data.Settings.MusicVolume);
        Assert.Equal(0.4, load.Data.Settings.SfxVolume);
        Assert.True(load.Data.Settings.Mute);
        Assert.DoesNotContain("unknown_level", load.Data.UnlockedLevelIds);
        Assert.True(store.TrySave(load.Data, out _));
        var reopened = new SaveStore(_directory).Load().Data;
        Assert.True(reopened.Settings.Mute);
        Assert.True(reopened.Settings.ReducedShake);
        Assert.Equal(0.4, reopened.Settings.SfxVolume);
    }

    [Fact]
    public void CorruptPrimaryIsPreservedAndValidBackupIsNotOverwritten()
    {
        var store = new SaveStore(_directory);
        var data = store.Load().Data;
        Assert.True(store.TrySave(data, out _));
        data.CompleteLevel("l1_trust_issues", 3);
        Assert.True(store.TrySave(data, out _));
        string backupPath = SavePath + ".bak";
        string backupBefore = File.ReadAllText(backupPath);
        File.WriteAllText(SavePath, "broken save");

        var recoveryStore = new SaveStore(_directory);
        var recovered = recoveryStore.Load();
        Assert.NotNull(recovered.Warning);
        Assert.Empty(recovered.Data.CompletedLevelIds);
        Assert.Equal("broken save", File.ReadAllText(Assert.Single(Directory.GetFiles(_directory, "save.json.corrupt-*"))));
        Assert.True(recoveryStore.TrySave(recovered.Data, out _));
        Assert.Equal(backupBefore, File.ReadAllText(backupPath));
        Assert.Empty(new SaveStore(_directory).Load().Data.CompletedLevelIds);
    }

    [Fact]
    public void UnsupportedNewerSaveIsNeverOverwritten()
    {
        Directory.CreateDirectory(_directory);
        const string future = "{\"schemaVersion\":99,\"futureData\":\"keep\"}";
        File.WriteAllText(SavePath, future);
        var store = new SaveStore(_directory);
        var load = store.Load();
        Assert.NotNull(load.Warning);
        Assert.False(store.CanWrite);
        Assert.False(store.TrySave(load.Data, out _));
        Assert.Equal(future, File.ReadAllText(SavePath));
    }

    [Fact]
    public void InvalidDataAndWriteFailuresDoNotDestroyExistingSave()
    {
        var store = new SaveStore(_directory);
        var data = store.Load().Data;
        Assert.True(store.TrySave(data, out _));
        string before = File.ReadAllText(SavePath);
        data.TotalDeaths = -1;
        Assert.False(store.TrySave(data, out _));
        Assert.Equal(before, File.ReadAllText(SavePath));

        string fileInsteadOfFolder = Path.Combine(_directory, "not-a-directory");
        File.WriteAllText(fileInsteadOfFolder, "keep");
        var blocked = new SaveStore(fileInsteadOfFolder);
        var load = blocked.Load();
        Assert.False(blocked.TrySave(load.Data, out _));
        Assert.Equal("keep", File.ReadAllText(fileInsteadOfFolder));
    }

    [Fact]
    public void NonFiniteSettingsCannotOverwriteAValidSave()
    {
        var store = new SaveStore(_directory);
        var data = store.Load().Data;
        Assert.True(store.TrySave(data, out _));
        string before = File.ReadAllText(SavePath);
        data.Settings.MasterVolume = double.NaN;
        Assert.False(store.TrySave(data, out _));
        Assert.Equal(before, File.ReadAllText(SavePath));
    }

    [Fact]
    public void InterruptedTemporaryFileDoesNotReplaceValidSave()
    {
        var store = new SaveStore(_directory);
        var data = store.Load().Data;
        Assert.True(store.TrySave(data, out _));
        File.WriteAllText(Path.Combine(_directory, "save.json.tmp-interrupted"), "invalid temporary data");
        var loaded = new SaveStore(_directory).Load();
        Assert.Null(loaded.Warning);
        Assert.Equal(new[] { "l1_trust_issues" }, loaded.Data.UnlockedLevelIds);
    }

    [Fact]
    public void CorruptPrimaryAndUnsupportedBackupBlockWritesAndPreserveBoth()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(SavePath, "corrupt primary");
        File.WriteAllText(SavePath + ".bak", "{\"schemaVersion\":99}");
        var store = new SaveStore(_directory);
        var load = store.Load();
        Assert.NotNull(load.Warning);
        Assert.False(store.CanWrite);
        Assert.False(store.TrySave(load.Data, out _));
        Assert.Equal("corrupt primary", File.ReadAllText(SavePath));
        Assert.Equal("{\"schemaVersion\":99}", File.ReadAllText(SavePath + ".bak"));
    }

    [Fact]
    public void MissingPrimaryRecoversExistingBackup()
    {
        var original = new SaveStore(_directory);
        var data = original.Load().Data;
        Assert.True(data.CompleteLevel("l1_trust_issues", 2));
        Assert.True(original.TrySave(data, out _));
        File.Copy(SavePath, SavePath + ".bak");
        File.Delete(SavePath);
        var store = new SaveStore(_directory);
        var load = store.Load();
        Assert.NotNull(load.Warning);
        Assert.True(store.NeedsInitialSave);
        Assert.Contains("l2_greed_issues", load.Data.UnlockedLevelIds);
        Assert.True(store.TrySave(load.Data, out _));
        Assert.False(store.NeedsInitialSave);
        Assert.Contains("l2_greed_issues", new SaveStore(_directory).Load().Data.UnlockedLevelIds);
    }

    [Fact]
    public void BothCorruptFilesArePreservedBeforeDefaultsAreWritten()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(SavePath, "broken primary");
        File.WriteAllText(SavePath + ".bak", "broken backup");
        var store = new SaveStore(_directory);
        var load = store.Load();
        Assert.NotNull(load.Warning);
        Assert.True(store.CanWrite);
        Assert.True(store.NeedsInitialSave);
        Assert.Equal("broken primary", File.ReadAllText(Assert.Single(Directory.GetFiles(_directory, "save.json.corrupt-*"))));
        Assert.Equal("broken backup", File.ReadAllText(Assert.Single(Directory.GetFiles(_directory, "save.json.bak.corrupt-*"))));
        Assert.True(store.TrySave(load.Data, out _));
        Assert.Equal("broken backup", File.ReadAllText(SavePath + ".bak"));
    }

    [Fact]
    public void ProgressPersistsDeathsAndUnlockOnCompletion()
    {
        var progress = new GameProgress(new SaveStore(_directory));
        progress.RecordDeath();
        progress.RecordDeath();
        Assert.True(progress.CompleteLevel("l1_trust_issues", 2));
        var reopened = new SaveStore(_directory).Load().Data;
        Assert.Equal(2, reopened.TotalDeaths);
        Assert.Contains("l2_greed_issues", reopened.UnlockedLevelIds);
        Assert.Equal(2, reopened.BestDeathsByLevel["l1_trust_issues"]);
    }

    [Fact]
    public void ConfirmedSettingsCanBeSavedWithoutCompletingLevel()
    {
        var progress = new GameProgress(new SaveStore(_directory));
        progress.Data.Settings.Mute = true;
        progress.Data.Settings.MusicVolume = 1.25;
        Assert.True(progress.SaveSettings());
        Assert.Equal(1, progress.Data.Settings.MusicVolume);
        var reopened = new SaveStore(_directory).Load().Data;
        Assert.True(reopened.Settings.Mute);
        Assert.Equal(1, reopened.Settings.MusicVolume);
        Assert.Empty(reopened.CompletedLevelIds);
    }

    [Fact]
    public void FailedWriteKeepsProgressInMemoryAndReportsWarning()
    {
        Directory.CreateDirectory(_directory);
        string blockedPath = Path.Combine(_directory, "not-a-directory");
        File.WriteAllText(blockedPath, "keep");
        var progress = new GameProgress(new SaveStore(blockedPath));
        progress.RecordDeath();
        Assert.False(progress.CompleteLevel("l1_trust_issues", 1));
        Assert.Equal(1, progress.Data.TotalDeaths);
        Assert.Contains("l2_greed_issues", progress.Data.UnlockedLevelIds);
        Assert.Contains("NOT SAVED", progress.Warning);
        Assert.Equal("keep", File.ReadAllText(blockedPath));
    }

    [Fact]
    public void FailedWriteRetriesAndPersistsRetainedProgress()
    {
        Directory.CreateDirectory(_directory);
        string blockedPath = Path.Combine(_directory, "retry-directory");
        File.WriteAllText(blockedPath, "temporary obstacle");
        var progress = new GameProgress(new SaveStore(blockedPath));
        progress.RecordDeath();
        Assert.False(progress.CompleteLevel("l1_trust_issues", 1));
        File.Delete(blockedPath);
        progress.Update(4.9);
        Assert.False(Directory.Exists(blockedPath));
        progress.Update(0.2);
        Assert.Null(progress.Warning);
        var loaded = new SaveStore(blockedPath).Load().Data;
        Assert.Equal(1, loaded.TotalDeaths);
        Assert.Contains("l2_greed_issues", loaded.UnlockedLevelIds);
        foreach (string file in Directory.EnumerateFiles(blockedPath)) File.Delete(file);
        Directory.Delete(blockedPath);
    }

    [Fact]
    public void NewerBackupIsNotOverwrittenEvenWhenPrimaryIsValid()
    {
        var initial = new SaveStore(_directory);
        Assert.True(initial.TrySave(initial.Load().Data, out _));
        string primaryBefore = File.ReadAllText(SavePath);
        const string futureBackup = "{\"schemaVersion\":99,\"important\":true}";
        File.WriteAllText(SavePath + ".bak", futureBackup);
        var store = new SaveStore(_directory);
        var load = store.Load();
        Assert.NotNull(load.Warning);
        Assert.False(store.CanWrite);
        Assert.False(store.TrySave(load.Data, out _));
        Assert.Equal(primaryBefore, File.ReadAllText(SavePath));
        Assert.Equal(futureBackup, File.ReadAllText(SavePath + ".bak"));
    }

    [Fact]
    public void NewerBackupAppearingAfterLoadStillBlocksOverwrite()
    {
        var store = new SaveStore(_directory);
        var data = store.Load().Data;
        Assert.True(store.TrySave(data, out _));
        string before = File.ReadAllText(SavePath);
        const string futureBackup = "{\"schemaVersion\":99}";
        File.WriteAllText(SavePath + ".bak", futureBackup);
        Assert.False(store.TrySave(data, out _));
        Assert.Equal(before, File.ReadAllText(SavePath));
        Assert.Equal(futureBackup, File.ReadAllText(SavePath + ".bak"));
    }

    [Fact]
    public void ConcurrentChangeToPrimaryIsNotOverwritten()
    {
        var first = new SaveStore(_directory);
        var firstData = first.Load().Data;
        Assert.True(first.TrySave(firstData, out _));
        var second = new SaveStore(_directory);
        var staleData = second.Load().Data;
        firstData.TotalDeaths = 7;
        Assert.True(first.TrySave(firstData, out _));
        string newer = File.ReadAllText(SavePath);
        staleData.TotalDeaths = 1;
        Assert.False(second.TrySave(staleData, out _));
        Assert.Equal(newer, File.ReadAllText(SavePath));
        Assert.Equal(7, new SaveStore(_directory).Load().Data.TotalDeaths);
    }

    [Fact]
    public void OutOfOrderUnlockIsPreservedAndDoesNotBecomeProgress()
    {
        var store = new SaveStore(_directory);
        Assert.True(store.TrySave(store.Load().Data, out _));
        var root = JsonNode.Parse(File.ReadAllText(SavePath))!;
        root["unlockedLevelIds"]!.AsArray().Add("l3_gravity_issues");
        string invalid = root.ToJsonString();
        File.WriteAllText(SavePath, invalid);
        var loaded = new SaveStore(_directory).Load();
        Assert.NotNull(loaded.Warning);
        Assert.Equal(new[] { "l1_trust_issues" }, loaded.Data.UnlockedLevelIds);
        Assert.Equal(invalid, File.ReadAllText(Assert.Single(Directory.GetFiles(_directory, "save.json.corrupt-*"))));
    }
}

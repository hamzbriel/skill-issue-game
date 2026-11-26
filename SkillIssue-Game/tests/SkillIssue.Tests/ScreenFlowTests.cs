namespace SkillIssue.Tests;

public class ScreenFlowTests
{
    [Fact]
    public void LevelSelectRejectsLockedAndUnavailableLevelsAndAllowsReplay()
    {
        var flow = new ScreenFlow();
        var save = new SaveData();
        flow.Move(1);
        flow.Confirm(false, save);
        Assert.Equal(ScreenState.LevelSelect, flow.State);
        flow.Move(1);
        Assert.Equal(ScreenAction.None, flow.Confirm(false, save));
        Assert.Equal(ScreenState.LevelSelect, flow.State);
        save.CompleteLevel(LevelCatalog.Ids[0], 2);
        Assert.Equal(ScreenAction.Start, flow.Confirm(false, save));
        Assert.Equal(LevelCatalog.Ids[1], flow.CurrentLevelId);
        flow.Back();
        flow.Move(1);
        Assert.Equal(ScreenAction.Restart, flow.Confirm(false, save));
        Assert.Equal(LevelCatalog.Ids[1], flow.CurrentLevelId);
        flow.Back();
        flow.Move(-1);
        flow.Confirm(false, save);
        flow.Move(1);
        flow.Confirm(false, save);
        Assert.Equal(ScreenAction.Start, flow.Confirm(false, save));
        Assert.Equal(ScreenState.Playing, flow.State);
    }

    [Fact]
    public void MenuStartsGameAndPauseResumesWithoutSimulating()
    {
        var flow = new ScreenFlow();
        Assert.Equal(ScreenState.MainMenu, flow.State);
        Assert.False(flow.ShouldSimulate);
        Assert.Equal(ScreenAction.Start, flow.Confirm(false));
        Assert.True(flow.ShouldSimulate);
        flow.Back();
        Assert.Equal(ScreenState.Paused, flow.State);
        Assert.False(flow.ShouldSimulate);
        flow.Back();
        Assert.Equal(ScreenState.Playing, flow.State);
        Assert.True(flow.ShouldSimulate);
    }

    [Fact]
    public void MenuWrapsAndQuitIsExplicit()
    {
        var flow = new ScreenFlow();
        flow.Move(-1);
        Assert.Equal(3, flow.Selection);
        Assert.Equal(ScreenAction.Quit, flow.Confirm(false));
        Assert.Equal(ScreenState.MainMenu, flow.State);
        flow.Move(1);
        Assert.Equal(0, flow.Selection);
    }

    [Fact]
    public void PauseCanRestartOrReturnToMainMenu()
    {
        var flow = new ScreenFlow();
        flow.Confirm(false);
        flow.Back();
        flow.Move(1);
        Assert.Equal(ScreenAction.Restart, flow.Confirm(false));
        Assert.Equal(ScreenState.Playing, flow.State);
        flow.Back();
        flow.Move(-1);
        Assert.Equal(ScreenAction.None, flow.Confirm(false));
        Assert.Equal(ScreenState.MainMenu, flow.State);
    }

    [Fact]
    public void CompletionStopsSimulationAndOffersRetryOrMenu()
    {
        var flow = new ScreenFlow();
        flow.Confirm(false);
        flow.Complete();
        Assert.Equal(ScreenState.Complete, flow.State);
        Assert.False(flow.ShouldSimulate);
        Assert.Equal(ScreenAction.Restart, flow.Confirm(false));
        flow.Complete();
        flow.Move(1);
        flow.Confirm(false);
        Assert.Equal(ScreenState.MainMenu, flow.State);
    }

    [Fact]
    public void LoadErrorCanReturnToMenu()
    {
        var flow = new ScreenFlow();
        flow.Confirm(false);
        flow.ShowError();
        Assert.False(flow.ShouldSimulate);
        flow.Back();
        Assert.Equal(ScreenState.MainMenu, flow.State);
    }

    [Fact]
    public void RestartShortcutOpensConfirmationInsteadOfRestartingImmediately()
    {
        var flow = new ScreenFlow();
        flow.Confirm(false);
        flow.RequestRestart();
        Assert.Equal(ScreenState.Paused, flow.State);
        Assert.Equal(1, flow.Selection);
        flow.Back();
        Assert.Equal(ScreenState.Playing, flow.State);
    }

    [Fact]
    public void MainMenuContinuesAnUnfinishedSession()
    {
        var flow = new ScreenFlow();
        Assert.Equal(ScreenAction.Continue, flow.Confirm(true));
        Assert.Equal(ScreenState.Playing, flow.State);
    }

    [Fact]
    public void SettingsReturnsToOriginAndKeepsGameplayPaused()
    {
        var flow = new ScreenFlow();
        flow.Move(1); flow.Move(1); flow.Confirm(false);
        Assert.Equal(ScreenState.Settings, flow.State);
        flow.Back();
        Assert.Equal(ScreenState.MainMenu, flow.State);
        flow.Confirm(false);
        flow.Back();
        flow.Move(1); flow.Move(1); flow.Confirm(false);
        Assert.Equal(ScreenState.Settings, flow.State);
        Assert.False(flow.ShouldSimulate);
        flow.Back();
        Assert.Equal(ScreenState.Paused, flow.State);
        flow.Back();
        Assert.True(flow.ShouldSimulate);
    }

    [Fact]
    public void SettingControlsClampAndToggle()
    {
        var settings = new SaveSettings();
        for (int i = 0; i < 20; i++) SettingsControl.Adjust(settings, 0, 1);
        Assert.Equal(1, settings.MasterVolume);
        for (int i = 0; i < 20; i++) SettingsControl.Adjust(settings, 1, -1);
        Assert.Equal(0, settings.MusicVolume);
        SettingsControl.Adjust(settings, 3, 1);
        SettingsControl.Adjust(settings, 4, 1);
        Assert.True(settings.Mute);
        Assert.True(settings.ReducedShake);
    }
}

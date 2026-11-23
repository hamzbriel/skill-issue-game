using System;

namespace SkillIssue;

public enum ScreenState { MainMenu, LevelSelect, Settings, Playing, Paused, Complete, Ending, Error }
public enum ScreenAction { None, Start, Continue, Restart, Quit }

public sealed class ScreenFlow
{
    public ScreenState State { get; private set; } = ScreenState.MainMenu;
    public int Selection { get; private set; }
    public string CurrentLevelId { get; private set; } = LevelCatalog.Ids[0];
    private ScreenState _settingsOrigin;
    public bool ShouldSimulate => State == ScreenState.Playing;

    public void Move(int direction)
    {
        int count = State == ScreenState.Settings ? 6 : State == ScreenState.LevelSelect ? LevelCatalog.Ids.Count : State == ScreenState.Paused || State == ScreenState.MainMenu ? 4 : State == ScreenState.Complete || State == ScreenState.Ending ? 2 : 0;
        if (count > 0) Selection = (Selection + Math.Sign(direction) + count) % count;
    }

    public ScreenAction Confirm(bool hasUnfinishedLevel, SaveData progress = null)
    {
        if (State == ScreenState.MainMenu)
        {
            if (Selection == 3) return ScreenAction.Quit;
            if (Selection == 1) { Set(ScreenState.LevelSelect); return ScreenAction.None; }
            if (Selection == 2) { _settingsOrigin = State; Set(ScreenState.Settings); return ScreenAction.None; }
            if (!hasUnfinishedLevel) CurrentLevelId = LevelCatalog.Ids[0];
            Set(ScreenState.Playing);
            return hasUnfinishedLevel ? ScreenAction.Continue : ScreenAction.Start;
        }
        if (State == ScreenState.LevelSelect)
        {
            if (!LevelCatalog.IsAvailable(Selection) || progress == null || !progress.UnlockedLevelIds.Contains(LevelCatalog.Ids[Selection])) return ScreenAction.None;
            CurrentLevelId = LevelCatalog.Ids[Selection];
            Set(ScreenState.Playing);
            return ScreenAction.Start;
        }
        if (State == ScreenState.Paused)
        {
            if (Selection == 3) { Set(ScreenState.MainMenu); return ScreenAction.None; }
            if (Selection == 2) { _settingsOrigin = State; Set(ScreenState.Settings); return ScreenAction.None; }
            bool restart = Selection == 1;
            Set(ScreenState.Playing);
            return restart ? ScreenAction.Restart : ScreenAction.None;
        }
        if (State == ScreenState.Settings) { if (Selection == 5) Set(_settingsOrigin); return ScreenAction.None; }
        if (State == ScreenState.Complete)
        {
            if (Selection == 1) { Set(ScreenState.MainMenu); return ScreenAction.None; }
            Set(ScreenState.Playing);
            return ScreenAction.Restart;
        }
        if (State == ScreenState.Ending) { Set(Selection == 0 ? ScreenState.LevelSelect : ScreenState.MainMenu); return ScreenAction.None; }
        if (State == ScreenState.Error) Set(ScreenState.MainMenu);
        return ScreenAction.None;
    }

    public void Back()
    {
        if (State == ScreenState.Playing) Set(ScreenState.Paused);
        else if (State == ScreenState.Settings) Set(_settingsOrigin);
        else if (State == ScreenState.Paused) Set(ScreenState.Playing);
        else if (State == ScreenState.Complete || State == ScreenState.Ending || State == ScreenState.Error || State == ScreenState.LevelSelect) Set(ScreenState.MainMenu);
    }

    public void Complete() { if (State == ScreenState.Playing) Set(CurrentLevelId == LevelCatalog.Ids[LevelCatalog.Ids.Count - 1] ? ScreenState.Ending : ScreenState.Complete); }
    public void RequestRestart()
    {
        if (State != ScreenState.Playing) return;
        Set(ScreenState.Paused);
        Selection = 1;
    }
    public void ShowError() => Set(ScreenState.Error);

    private void Set(ScreenState state) { State = state; Selection = 0; }
}

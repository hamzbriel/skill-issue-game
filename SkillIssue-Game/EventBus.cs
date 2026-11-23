#nullable enable
using System;

namespace SkillIssue;

public abstract record GameEvent(string LevelId);
public sealed record LevelStartedEvent(string LevelId) : GameEvent(LevelId);
public sealed record TrapTriggeredEvent(string LevelId, string TrapId, string Family) : GameEvent(LevelId);
public sealed record PlayerDiedEvent(string LevelId, string Cause, string? TrapId, int DeathNumber) : GameEvent(LevelId);
public sealed record CheckpointReachedEvent(string LevelId, string CheckpointId) : GameEvent(LevelId);
public sealed record LevelCompletedEvent(string LevelId) : GameEvent(LevelId);

public sealed class EventBus
{
    public event Action<GameEvent>? Published;
    public void Publish(GameEvent gameEvent)
    {
        ArgumentNullException.ThrowIfNull(gameEvent);
        Published?.Invoke(gameEvent);
    }
}

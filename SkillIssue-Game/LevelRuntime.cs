#nullable enable
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace SkillIssue;

public sealed class LevelRuntime
{
    private readonly LevelDefinition _level;

    public LevelRuntime(LevelDefinition level)
    {
        _level = level;
        Width = level.WidthTiles * level.TileSize;
        Height = level.HeightTiles * level.TileSize;
        SpawnFeet = new Vector2(level.SpawnFeet.X, level.SpawnFeet.Y);
        RespawnFeet = SpawnFeet;
        var solids = new List<Rectangle>();
        foreach (var layer in level.TileLayers)
            if (layer.Kind == "collision")
                for (int y = 0; y < level.HeightTiles; y++)
                    for (int x = 0; x < level.WidthTiles; x++)
                        if (layer.Rows[y][x] == '#') solids.Add(new Rectangle(x * level.TileSize, y * level.TileSize, level.TileSize, level.TileSize));
        _baseSolids = solids.ToArray();
        Solids = _baseSolids;
        Traps = Array.ConvertAll(level.Traps, trap => new TrapRuntime(trap));
        MovingPlatforms = Array.ConvertAll(level.MovingPlatforms, platform => new MovingPlatform(platform));
        if (MovingPlatforms.Length > 0) RefreshSolids();
    }

    public int Width { get; }
    public string Id => _level.Id;
    public string Theme => _level.Theme;
    public string Title => LevelStrings.Resolve(_level.DisplayNameKey, _level.Id.Replace('_', ' ').ToUpperInvariant());
    public EventBus Events { get; } = new();
    public int Height { get; }
    public Vector2 SpawnFeet { get; }
    public Vector2 RespawnFeet { get; private set; }
    public string CheckpointId { get; private set; } = "";
    public bool Completed { get; private set; }
    private readonly Rectangle[] _baseSolids;
    public Rectangle[] Solids { get; private set; }
    // RefreshSolids appends moving platforms after the surviving terrain tiles.
    public ReadOnlySpan<Rectangle> TerrainSolids => Solids.AsSpan(0, Solids.Length - MovingPlatforms.Length);
    public TrapRuntime[] Traps { get; }
    public MovingPlatform[] MovingPlatforms { get; }
    public LevelCheckpoint[] Checkpoints => _level.Checkpoints;
    public LevelSign[] Signs => _level.Signs;
    public LevelCoin[] Coins => _level.Coins;
    private readonly HashSet<string> _collectedCoins = new(StringComparer.Ordinal);
    public bool IsCoinCollected(string id) => _collectedCoins.Contains(id);
    public LevelExit Exit => _level.Exit;

    public void UpdateMovingPlatforms(double dt, PlayerPhysics player, bool grounded)
    {
        bool moved = false;
        bool carried = false;
        foreach (var platform in MovingPlatforms)
        {
            var old = platform.Bounds;
            bool riding = grounded && player.Position.Y == old.Top && player.Position.X + SolidCollision.Width / 2f > old.Left && player.Position.X - SolidCollision.Width / 2f < old.Right;
            platform.Update(dt);
            int dx = platform.Bounds.X - old.X;
            if (riding && !carried) { player.Position += new Vector2(dx, 0); carried = true; }
            moved |= dx != 0;
        }
        if (moved) RefreshSolids();
    }

    public void UpdateTraps(double dt, Vector2 previousFeet, Vector2 currentFeet, bool landed)
    {
        bool solidsChanged = false;
        foreach (var trap in Traps)
        {
            bool wasCollapsed = trap.PlatformCollapsed;
            var previousState = trap.State;
            trap.Update(dt, previousFeet, currentFeet, landed, Solids);
            if (previousState == TrapState.Dormant && trap.State == TrapState.Telegraphing)
                Events.Publish(new TrapTriggeredEvent(Id, trap.Id, trap.Family));
            solidsChanged |= wasCollapsed != trap.PlatformCollapsed;
        }
        if (solidsChanged) RefreshSolids();
    }

    public bool IsLethal(Vector2 previousFeet, Vector2 currentFeet)
    {
        return FindLethalTrap(previousFeet, currentFeet) != null;
    }

    public TrapRuntime? FindLethalTrap(Vector2 previousFeet, Vector2 currentFeet)
    {
        foreach (var trap in Traps) if (trap.IsLethal(previousFeet, currentFeet)) return trap;
        return null;
    }

    public TrapRuntime? FindCollapsedPlatform(Vector2 feet)
    {
        foreach (var trap in Traps)
            if (trap.PlatformCollapsed && feet.Y == trap.Bounds.Top && feet.X + SolidCollision.Width / 2f > trap.Bounds.Left && feet.X - SolidCollision.Width / 2f < trap.Bounds.Right)
                return trap;
        return null;
    }

    public void ResetTraps()
    {
        foreach (var trap in Traps) trap.Reset();
        foreach (var platform in MovingPlatforms) platform.Reset();
        if (MovingPlatforms.Length > 0) RefreshSolids();
        else Solids = _baseSolids;
    }

    private void RefreshSolids()
    {
        var solids = new List<Rectangle>();
        foreach (var solid in _baseSolids)
        {
            bool collapsed = false;
            foreach (var trap in Traps)
                if (trap.PlatformCollapsed && trap.Bounds.Intersects(solid)) { collapsed = true; break; }
            if (!collapsed) solids.Add(solid);
        }
        foreach (var platform in MovingPlatforms) solids.Add(platform.Bounds);
        Solids = solids.ToArray();
    }

    public void Update(Vector2 playerFeet)
    {
        if (Completed) return;
        foreach (var coin in Coins)
            if (Overlaps(playerFeet, coin.Rect)) _collectedCoins.Add(coin.Id);
        LevelCheckpoint? selected = null;
        foreach (var checkpoint in _level.Checkpoints)
            if (Overlaps(playerFeet, checkpoint.Trigger)) selected = checkpoint;
        if (selected is not null && selected.Id != CheckpointId)
        {
            CheckpointId = selected.Id;
            RespawnFeet = new Vector2(selected.Feet.X, selected.Feet.Y);
            Events.Publish(new CheckpointReachedEvent(Id, selected.Id));
        }
        if (Overlaps(playerFeet, _level.Exit.Rect))
        {
            Completed = true;
            Events.Publish(new LevelCompletedEvent(Id));
        }
    }

    private static bool Overlaps(Vector2 feet, LevelRect rect) =>
        feet.X + SolidCollision.Width / 2f > rect.X && feet.X - SolidCollision.Width / 2f < rect.X + rect.W &&
        feet.Y > rect.Y && feet.Y - SolidCollision.Height < rect.Y + rect.H;
}

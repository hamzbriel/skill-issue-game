#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;

namespace SkillIssue;

public sealed class LevelFormatException : Exception
{
    public LevelFormatException(string message) : base(message) { }
}

public sealed class LevelDefinition
{
    public required int SchemaVersion { get; init; }
    public required string Id { get; init; }
    public string? DisplayNameKey { get; set; }
    public required string Theme { get; init; }
    public required int TileSize { get; init; }
    public required int WidthTiles { get; init; }
    public required int HeightTiles { get; init; }
    public required LevelPoint SpawnFeet { get; init; }
    public required LevelLayer[] TileLayers { get; init; }
    public required LevelCheckpoint[] Checkpoints { get; init; }
    public required LevelExit Exit { get; init; }
    public required LevelTrap[] Traps { get; init; }
    public LevelSign[] Signs { get; init; } = Array.Empty<LevelSign>();
    public LevelCoin[] Coins { get; init; } = Array.Empty<LevelCoin>();
    public LevelMovingPlatform[] MovingPlatforms { get; init; } = Array.Empty<LevelMovingPlatform>();
}

public sealed class LevelPoint { public required int X { get; init; } public required int Y { get; init; } }
public sealed class LevelRect { public required int X { get; init; } public required int Y { get; init; } public required int W { get; init; } public required int H { get; init; } }
public sealed class LevelLayer { public required string Id { get; init; } public required string Kind { get; init; } public required string[] Rows { get; init; } }
public sealed class LevelCheckpoint { public required string Id { get; init; } public required LevelPoint Feet { get; init; } public required LevelRect Trigger { get; init; } }
public sealed class LevelExit { public required string Id { get; init; } public required LevelRect Rect { get; init; } public required bool IsReal { get; init; } }
public sealed class LevelSign { public required string Id { get; init; } public required LevelPoint Position { get; init; } public string? MessageKey { get; init; } }
public sealed class LevelCoin { public required string Id { get; init; } public required LevelRect Rect { get; init; } }
public sealed class LevelMovingPlatform { public required string Id { get; init; } public required LevelRect Rect { get; init; } public required int Distance { get; init; } public required double PeriodSeconds { get; init; } }
public sealed class LevelTrigger { public required string Type { get; init; } public required LevelRect Rect { get; init; } }
public sealed class LevelTrap
{
    public required string Id { get; init; }
    public required string Family { get; init; }
    public required LevelTrigger Trigger { get; init; }
    [JsonPropertyName("params")] public required Dictionary<string, JsonElement> Parameters { get; init; }
    public string? MessageKey { get; set; }
    [JsonIgnore] public Rectangle Area { get; set; }
    [JsonIgnore] public double WarningSeconds { get; set; }
    [JsonIgnore] public double ActiveSeconds { get; set; }
    [JsonIgnore] public double Speed { get; set; }
    [JsonIgnore] public double DropDistance { get; set; }
    [JsonIgnore] public int Distance { get; set; }
    [JsonIgnore] public double PeriodSeconds { get; set; }
}

public static class LevelLoader
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public static LevelDefinition Parse(string json)
    {
        LevelDefinition level;
        try
        {
            level = JsonSerializer.Deserialize<LevelDefinition>(json, Options) ?? throw new LevelFormatException("Level must be a JSON object.");
        }
        catch (JsonException ex)
        {
            throw new LevelFormatException($"Invalid level JSON: {ex.Message}");
        }

        if (level.SchemaVersion != 1) throw new LevelFormatException("schemaVersion must be 1.");
        if (string.IsNullOrWhiteSpace(level.Id)) throw new LevelFormatException("id is required.");
        if (string.IsNullOrWhiteSpace(level.DisplayNameKey)) level.DisplayNameKey = level.Id;
        if (string.IsNullOrWhiteSpace(level.Theme)) throw new LevelFormatException("theme is required.");
        if (level.TileSize != 16) throw new LevelFormatException("tileSize must be 16.");
        if (level.WidthTiles <= 0 || level.HeightTiles <= 0 || level.WidthTiles > int.MaxValue / 16 || level.HeightTiles > int.MaxValue / 16)
            throw new LevelFormatException("widthTiles and heightTiles must be positive and fit in world coordinates.");
        if (level.TileLayers is null || level.Checkpoints is null || level.Traps is null || level.Exit is null || level.SpawnFeet is null || level.Signs is null || level.Coins is null || level.MovingPlatforms is null)
            throw new LevelFormatException("spawnFeet, tileLayers, checkpoints, exit, traps and signs must not be null.");

        int worldWidth = level.WidthTiles * 16, worldHeight = level.HeightTiles * 16;
        var ids = new HashSet<string>(StringComparer.Ordinal);
        void AddId(string? id, string field)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new LevelFormatException($"{field} id is required.");
            if (!ids.Add(id)) throw new LevelFormatException($"Duplicate id '{id}' in {field}.");
        }
        void CheckRect(LevelRect? rect, string field)
        {
            if (rect is null || rect.X < 0 || rect.Y < 0 || rect.W <= 0 || rect.H <= 0 || (long)rect.X + rect.W > worldWidth || (long)rect.Y + rect.H > worldHeight)
                throw new LevelFormatException($"{field} must have positive dimensions and fit inside the world.");
        }
        foreach (var layer in level.TileLayers)
        {
            if (layer is null) throw new LevelFormatException("tileLayers cannot contain null.");
            AddId(layer.Id, "tileLayers");
            if (layer.Kind != "collision" && layer.Kind != "visual") throw new LevelFormatException($"tileLayers '{layer.Id}' has an unknown kind.");
            if (layer.Rows is null || layer.Rows.Length != level.HeightTiles || layer.Rows.Any(row => row is null || row.Length != level.WidthTiles || row.Any(c => c != '.' && c != '#')))
                throw new LevelFormatException($"tileLayers '{layer.Id}' rows must match world dimensions and use only '.' or '#'.");
        }
        if (!level.TileLayers.Any(layer => layer.Kind == "collision")) throw new LevelFormatException("tileLayers must include a collision layer.");
        void CheckFeet(LevelPoint? point, string field)
        {
            if (point is null || point.X < 7 || (long)point.X + 7 > worldWidth || point.Y < 20 || point.Y > worldHeight)
                throw new LevelFormatException($"{field} collider must fit inside the world.");
            foreach (var layer in level.TileLayers.Where(layer => layer.Kind == "collision"))
                for (int y = (point.Y - 20) / 16; y <= (point.Y - 1) / 16; y++)
                    for (int x = (point.X - 7) / 16; x <= (point.X + 6) / 16; x++)
                        if (layer.Rows[y][x] == '#') throw new LevelFormatException($"{field} overlaps a solid tile at ({x}, {y}).");
            if (point.Y % 16 != 0 || point.Y == worldHeight || !level.TileLayers.Any(layer => layer.Kind == "collision" &&
                Enumerable.Range((point.X - 7) / 16, (point.X + 6) / 16 - (point.X - 7) / 16 + 1).Any(x => layer.Rows[point.Y / 16][x] == '#')))
                throw new LevelFormatException($"{field} needs solid ground directly below the collider.");
        }
        CheckFeet(level.SpawnFeet, "spawnFeet");
        foreach (var coin in level.Coins)
        {
            if (coin is null) throw new LevelFormatException("coins cannot contain null.");
            AddId(coin.Id, "coin");
            CheckRect(coin.Rect, $"coin '{coin.Id}' rect");
        }
        var movingPlatformClearances = new List<Rectangle>();
        foreach (var platform in level.MovingPlatforms)
        {
            if (platform is null) throw new LevelFormatException("movingPlatforms cannot contain null.");
            AddId(platform.Id, "moving platform");
            CheckRect(platform.Rect, $"moving platform '{platform.Id}' rect");
            var r = platform.Rect;
            if (platform.Distance <= 0 || !double.IsFinite(platform.PeriodSeconds) || platform.PeriodSeconds < 2d / 60 || 2d * platform.Distance / platform.PeriodSeconds > 120 ||
                r.X < SolidCollision.Width / 2 || r.Y < SolidCollision.Height || (long)r.X + r.W + platform.Distance + SolidCollision.Width / 2 > worldWidth || (long)r.Y + r.H + SolidCollision.Height > worldHeight)
                throw new LevelFormatException($"moving platform '{platform.Id}' has an invalid path or speed.");
            var clearance = new Rectangle(r.X - SolidCollision.Width / 2, r.Y - SolidCollision.Height, r.W + platform.Distance + SolidCollision.Width, r.H + SolidCollision.Height * 2);
            if (movingPlatformClearances.Any(other => other.Intersects(clearance)))
                throw new LevelFormatException($"moving platform '{platform.Id}' path overlaps another platform path.");
            movingPlatformClearances.Add(clearance);
            foreach (var layer in level.TileLayers.Where(layer => layer.Kind == "collision"))
                for (int y = clearance.Top / 16; y <= (clearance.Bottom - 1) / 16; y++)
                    for (int x = clearance.Left / 16; x <= (clearance.Right - 1) / 16; x++)
                        if (layer.Rows[y][x] == '#') throw new LevelFormatException($"moving platform '{platform.Id}' path lacks player clearance.");
            bool Touches(LevelPoint p) => p.X + 7 > clearance.Left && p.X - 7 < clearance.Right && p.Y > clearance.Top && p.Y - 20 < clearance.Bottom;
            if (Touches(level.SpawnFeet) || level.Checkpoints.Any(cp => cp is not null && cp.Feet is not null && Touches(cp.Feet)))
                throw new LevelFormatException($"moving platform '{platform.Id}' path overlaps spawn or checkpoint.");
        }
        foreach (var sign in level.Signs)
        {
            if (sign is null) throw new LevelFormatException("signs cannot contain null.");
            AddId(sign.Id, "sign");
            if (sign.Position is null || sign.Position.X < 0 || sign.Position.Y < 0 || sign.Position.X >= worldWidth || sign.Position.Y >= worldHeight)
                throw new LevelFormatException($"sign '{sign.Id}' position must fit inside the world.");
        }
        foreach (var checkpoint in level.Checkpoints)
        {
            if (checkpoint is null) throw new LevelFormatException("checkpoints cannot contain null.");
            AddId(checkpoint.Id, "checkpoint");
            CheckFeet(checkpoint.Feet, $"checkpoint '{checkpoint.Id}' feet");
            CheckRect(checkpoint.Trigger, $"checkpoint '{checkpoint.Id}' trigger");
        }
        AddId(level.Exit.Id, "exit");
        if (!level.Exit.IsReal) throw new LevelFormatException("exit must be real; fake exits are traps.");
        CheckRect(level.Exit.Rect, "exit rect");
        var platformAreas = new List<Rectangle>();
        foreach (var trap in level.Traps)
        {
            if (trap is null) throw new LevelFormatException("traps cannot contain null.");
            AddId(trap.Id, "trap");
            trap.MessageKey ??= "";
            if (trap.Family is not ("fake_platform" or "hidden_spikes" or "falling_block" or "fake_coin" or "moving_hazard" or "fake_exit" or "charge_box" or "piston" or "phantom_diver"))
                throw new LevelFormatException($"trap '{trap.Id}' family '{trap.Family}' is unknown or not yet supported.");
            if (trap.Trigger is null || ((trap.Family is "moving_hazard" or "piston") ? trap.Trigger.Type != "on_timer" : trap.Trigger.Type != "on_player_enter" && !(trap.Family == "fake_platform" && trap.Trigger.Type == "on_player_land") && !((trap.Family == "falling_block" || trap.Family == "fake_coin") && trap.Trigger.Type == "on_proximity")))
                throw new LevelFormatException($"trap '{trap.Id}' trigger type is not supported for {trap.Family}.");
            CheckRect(trap.Trigger.Rect, $"trap '{trap.Id}' trigger rect");
            if (trap.Family == "fake_exit" && trap.Parameters is null)
                throw new LevelFormatException($"trap '{trap.Id}' params must be an object.");
            double Number(string name, bool positive)
            {
                if (trap.Parameters is null || !trap.Parameters.TryGetValue(name, out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetDouble(out double number) || !double.IsFinite(number) || (positive ? number <= 0 : number < 0))
                    throw new LevelFormatException($"trap '{trap.Id}' params.{name} must be a {(positive ? "positive" : "non-negative")} number.");
                return number;
            }
            if (trap.Family is not ("moving_hazard" or "piston" or "fake_exit"))
            {
                trap.WarningSeconds = Number("warningSeconds", trap.Family != "fake_platform");
                trap.ActiveSeconds = Number(trap.Family == "fake_platform" ? "collapseSeconds" : "activeSeconds", trap.Family != "fake_platform");
            }
            LevelRect area;
            if (trap.Family == "fake_platform" || trap.Family == "fake_exit") area = trap.Trigger.Rect;
            else
            {
                if (trap.Parameters is null || !trap.Parameters.TryGetValue("hazardRect", out var value)) throw new LevelFormatException($"trap '{trap.Id}' params.hazardRect is required.");
                try { area = value.Deserialize<LevelRect>(Options) ?? throw new LevelFormatException($"trap '{trap.Id}' params.hazardRect is required."); }
                catch (JsonException ex) { throw new LevelFormatException($"trap '{trap.Id}' params.hazardRect: {ex.Message}"); }
            }
            CheckRect(area, $"trap '{trap.Id}' params.hazardRect");
            trap.Area = new Rectangle(area.X, area.Y, area.W, area.H);
            bool OverlapsFeet(LevelPoint feet, LevelRect rect) => feet.X + 7 > rect.X && feet.X - 7 < (long)rect.X + rect.W && feet.Y > rect.Y && feet.Y - 20 < (long)rect.Y + rect.H;
            if (trap.Family != "moving_hazard" && (OverlapsFeet(level.SpawnFeet, trap.Trigger.Rect) || level.Checkpoints.Any(cp => OverlapsFeet(cp.Feet, trap.Trigger.Rect))))
                throw new LevelFormatException($"trap '{trap.Id}' trigger overlaps a spawn or checkpoint.");
            if (trap.Family == "fake_exit" && (long)area.X < (long)level.Exit.Rect.X + level.Exit.Rect.W + SolidCollision.Width &&
                (long)area.X + area.W + SolidCollision.Width > level.Exit.Rect.X &&
                (long)area.Y < (long)level.Exit.Rect.Y + level.Exit.Rect.H + SolidCollision.Height &&
                (long)area.Y + area.H + SolidCollision.Height > level.Exit.Rect.Y)
                throw new LevelFormatException($"trap '{trap.Id}' is too close to the real exit.");
            if (trap.Family == "fake_platform")
            {
                if (area.X % 16 != 0 || area.Y % 16 != 0 || area.W % 16 != 0 || area.H % 16 != 0)
                    throw new LevelFormatException($"trap '{trap.Id}' fake platform must align to the 16px tile grid.");
                for (int y = area.Y / 16; y < (area.Y + area.H) / 16; y++)
                    for (int x = area.X / 16; x < (area.X + area.W) / 16; x++)
                        if (!level.TileLayers.Any(layer => layer.Kind == "collision" && layer.Rows[y][x] == '#'))
                            throw new LevelFormatException($"trap '{trap.Id}' fake platform must cover solid tiles.");
                if (platformAreas.Any(other => other.Intersects(trap.Area))) throw new LevelFormatException($"trap '{trap.Id}' overlaps another fake platform.");
                if ((level.SpawnFeet.Y == area.Y && level.SpawnFeet.X + 7 > area.X && level.SpawnFeet.X - 7 < (long)area.X + area.W) || level.Checkpoints.Any(cp => cp.Feet.Y == area.Y && cp.Feet.X + 7 > area.X && cp.Feet.X - 7 < (long)area.X + area.W))
                    throw new LevelFormatException($"trap '{trap.Id}' fake platform cannot support a spawn or checkpoint.");
                platformAreas.Add(trap.Area);
            }
            else if (trap.Family == "falling_block")
            {
                trap.Speed = Number("speed", true);
                trap.DropDistance = Number("dropDistance", true);
                if (area.Y + (double)area.H + trap.DropDistance > worldHeight) throw new LevelFormatException($"trap '{trap.Id}' params.dropDistance exceeds the world.");
                if (OverlapsFeet(level.SpawnFeet, area) || level.Checkpoints.Any(cp => OverlapsFeet(cp.Feet, area))) throw new LevelFormatException($"trap '{trap.Id}' block overlaps a spawn or checkpoint.");
                for (int y = area.Y / 16; y <= (area.Y + area.H - 1) / 16; y++)
                    for (int x = area.X / 16; x <= (area.X + area.W - 1) / 16; x++)
                        if (level.TileLayers.Any(layer => layer.Kind == "collision" && layer.Rows[y][x] == '#')) throw new LevelFormatException($"trap '{trap.Id}' block overlaps a solid tile.");
            }
            else if (trap.Family is "moving_hazard" or "piston" or "charge_box" or "phantom_diver")
            {
                double distance = Number("distance", true);
                bool vertical = trap.Family == "piston";
                bool charge = trap.Family is "charge_box" or "phantom_diver";
                if (trap.Family == "phantom_diver")
                {
                    trap.DropDistance = Number("dropDistance", true);
                    if (trap.DropDistance != Math.Floor(trap.DropDistance) || trap.DropDistance > worldHeight - area.Y - area.H)
                        throw new LevelFormatException($"trap '{trap.Id}' dive must fit inside the world.");
                }
                bool left = charge && trap.Trigger.Rect.X < area.X;
                if (!charge) trap.PeriodSeconds = Number("periodSeconds", true);
                if (distance != Math.Floor(distance) || distance > (vertical ? worldHeight - area.Y - area.H : left ? area.X : worldWidth - area.X - area.W) || (!charge && trap.PeriodSeconds < 2d / 60d))
                    throw new LevelFormatException($"trap '{trap.Id}' path must fit in the world and periodSeconds must be at least 2/60.");
                trap.Distance = left ? -(int)distance : (int)distance;
                var path = new LevelRect { X = area.X + Math.Min(0, trap.Distance), Y = area.Y, W = area.W + (vertical ? 0 : (int)distance), H = area.H + (vertical ? (int)distance : (int)trap.DropDistance) };
                if (OverlapsFeet(level.SpawnFeet, path) || level.Checkpoints.Any(cp => OverlapsFeet(cp.Feet, path)))
                    throw new LevelFormatException($"trap '{trap.Id}' path overlaps a spawn or checkpoint.");
                for (int y = path.Y / 16; y <= (path.Y + path.H - 1) / 16; y++)
                    for (int x = path.X / 16; x <= (path.X + path.W - 1) / 16; x++)
                        if (level.TileLayers.Any(layer => layer.Kind == "collision" && layer.Rows[y][x] == '#')) throw new LevelFormatException($"trap '{trap.Id}' path overlaps a solid tile.");
            }
        }
        return level;
    }
}

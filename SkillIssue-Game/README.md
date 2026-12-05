# Skill Issue

**Adorably Unfair.** A 2D pixel-art troll platformer for Windows, built with C# and MonoGame DesktopGL.

The authoritative project documentation is in [../SkillIssue-Docs](../SkillIssue-Docs/README.md). Follow its roadmap one task at a time.

## Build and run

From this directory, with a compatible .NET SDK installed:

```powershell
dotnet build SkillIssue.csproj
dotnet run --project SkillIssue.csproj
```

To build the game and run the automated tests, run `./build.ps1` in PowerShell.

The project uses .NET SDK 10.0.403, targets `net9.0` with major runtime roll-forward, and references MonoGame DesktopGL 3.8.6.1. Use arrow keys or W/S to navigate menus, Enter or Space to select, and Esc to pause or resume. In gameplay, A/D or Left/Right move, and Space/W/Up jump. The Restart option starts L1 from the beginning.

Select Your Pain shows saved level progress. Selecting a level starts it from the beginning; use Continue on the main menu to resume an unfinished session. L1–L5 are playable when unlocked.

Special death receipts close automatically or can be dismissed with Tab; they do not pause gameplay or respawn.

For a 10-second debug performance smoke test, run `dotnet run --project SkillIssue.csproj -- --performance-smoke`. It uses in-memory progress, mutes audio, runs an automated L4 movement loop, prints average rendered FPS to the console, and exits without writing the player's save. This is not a full gameplay benchmark.

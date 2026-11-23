using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;

namespace SkillIssue;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private RenderTarget2D _renderTarget;
    private Texture2D _pixel;
    private Texture2D _wordmark;
    private Texture2D _levelVignettes;
    private Texture2D _caseStamps;
    private Texture2D _systemGlyphs;
    private Texture2D _landingDust;
    private Texture2D _deathScraps;
    private const double DeathScrapFrameSeconds = 0.05;
    private const double LandingDustFrameSeconds = 0.045;
    private const double LandingDustDuration = 4 * LandingDustFrameSeconds;
    private double _landingDustElapsed = LandingDustDuration;
    private Vector2 _landingDustOrigin;
    private enum SystemGlyph { Death, Locked, Ready, Complete, Audio, Mute }
    private Texture2D _mintTiles;
    private Texture2D _candyTiles;
    private Texture2D _lavenderTiles;
    private Texture2D _coralTiles;
    private Texture2D _voidTiles;
    private Texture2D TerrainAtlas => _level.Theme switch
    {
        "mint_meadow" => _mintTiles,
        "candy_pink" => _candyTiles,
        "lavender_sky" => _lavenderTiles,
        "coral_danger" => _coralTiles,
        "void_neon" => _voidTiles,
        _ => null
    };
    private Texture2D _mintHills;
    private Texture2D _mintFence;
    private Texture2D _candyShops;
    private Texture2D _candyBunting;
    private Texture2D _lavenderClouds;
    private Texture2D _lavenderSupports;
    private Texture2D _coralPipeworks;
    private Texture2D _coralValves;
    private Texture2D _voidShelves;
    private Texture2D _voidDrawers;
    private Texture2D _movingPlatform;
    private Texture2D _railHazard;
    private Texture2D _piston;
    private Texture2D _spikeStrip;
    private Texture2D _coinPair;
    private Texture2D _fallingBlock;
    private Texture2D _chargeBox;
    private Texture2D _phantomDiver;
    private double _coinSpinSeconds;
    private Texture2D _checkpointStamp;
    private Texture2D _sign;
    private Texture2D _checkpointFlag;
    private Texture2D _exitDoors;
    private float _checkpointOpeningSeconds;
    private Rectangle[] _mappedTerrainSolids;
    private readonly HashSet<Point> _terrainCells = new();
    private Texture2D _bobAtlas;
    private bool _bobFacingLeft;
    private readonly KeyboardInput _keyboard = new();
    private PlayerPhysics _player;
    private PlayerCamera _camera;
    private LevelRuntime _level;
    private TrapRuntime _fallCause;
    private SarcasmService _sarcasm;
    private DeathReceipt _receipt;
    private GameProgress _progress;
    private AudioManager _audio;
    private PlayerAnimation _animation = new();
    private PlayerLife _life = new();
    private readonly ScreenFlow _screen = new();
    private string _deathCountText = "0";
    private string _levelLabel = "";
    private bool _grounded = true;
    private bool _jumpWasDown;
    private readonly bool _performanceSmoke = false;
    private readonly FrameRateMeter _frameRate = new();
    private readonly System.Diagnostics.Stopwatch _frameClock = new();
#if DEBUG
    private bool _showCollision;
    private bool _previewDeath;
#endif

    public Game1()
    {
#if DEBUG
        _performanceSmoke = Array.IndexOf(Environment.GetCommandLineArgs(), "--performance-smoke") >= 0;
#endif
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 720;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
        IsFixedTimeStep = true;
        TargetElapsedTime = System.TimeSpan.FromSeconds(1d / 60d);
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _wordmark = Content.Load<Texture2D>("brand/skill_issue_wordmark");
        _levelVignettes = Content.Load<Texture2D>("ui/level_vignettes");
        _caseStamps = Content.Load<Texture2D>("ui/case_stamps");
        _systemGlyphs = Content.Load<Texture2D>("ui/system_glyphs");
        _landingDust = Content.Load<Texture2D>("fx/landing_dust");
        _deathScraps = Content.Load<Texture2D>("fx/death_scraps");
        _mintTiles = Content.Load<Texture2D>("world/tiles_mint_meadow");
        _candyTiles = Content.Load<Texture2D>("world/tiles_candy_pink");
        _lavenderTiles = Content.Load<Texture2D>("world/tiles_lavender_sky");
        _coralTiles = Content.Load<Texture2D>("world/tiles_coral_danger");
        _voidTiles = Content.Load<Texture2D>("world/tiles_void_neon");
        _mintHills = Content.Load<Texture2D>("world/bg_mint_meadow_far");
        _mintFence = Content.Load<Texture2D>("world/bg_mint_meadow_mid");
        _candyShops = Content.Load<Texture2D>("world/bg_candy_pink_far");
        _candyBunting = Content.Load<Texture2D>("world/bg_candy_pink_mid");
        _lavenderClouds = Content.Load<Texture2D>("world/bg_lavender_sky_far");
        _lavenderSupports = Content.Load<Texture2D>("world/bg_lavender_sky_mid");
        _coralPipeworks = Content.Load<Texture2D>("world/bg_coral_danger_far");
        _coralValves = Content.Load<Texture2D>("world/bg_coral_danger_mid");
        _voidShelves = Content.Load<Texture2D>("world/bg_void_neon_far");
        _voidDrawers = Content.Load<Texture2D>("world/bg_void_neon_mid");
        _movingPlatform = Content.Load<Texture2D>("props/moving_platform");
        _railHazard = Content.Load<Texture2D>("traps/rail_hazard");
        _piston = Content.Load<Texture2D>("traps/piston_head");
        _coinPair = Content.Load<Texture2D>("props/coin_pair");
        _fallingBlock = Content.Load<Texture2D>("traps/falling_block");
        _chargeBox = Content.Load<Texture2D>("traps/charge_box");
        _phantomDiver = Content.Load<Texture2D>("traps/phantom_diver");
        _spikeStrip = Content.Load<Texture2D>("traps/spike_strip");
        _checkpointStamp = Content.Load<Texture2D>("fx/checkpoint_stamp");
        _sign = Content.Load<Texture2D>("props/sign");
        _checkpointFlag = Content.Load<Texture2D>("props/checkpoint");
        _exitDoors = Content.Load<Texture2D>("props/exit_pair");
        _renderTarget = new RenderTarget2D(GraphicsDevice, PixelViewport.Width, PixelViewport.Height);
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _bobAtlas = Content.Load<Texture2D>("actors/bob");
        if (_performanceSmoke) _progress = new GameProgress(null);
        else try
        {
            string root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrWhiteSpace(root)) throw new IOException("Local application data directory is unavailable.");
            string directory = Path.Combine(root, "SkillIssue");
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"Save directory: {directory}");
#endif
            _progress = new GameProgress(new SaveStore(directory));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException or ArgumentException)
        {
            Console.Error.WriteLine($"Save initialization failed: {ex.Message}");
            _progress = new GameProgress(null);
        }
        if (_performanceSmoke) _progress.Data.Settings.Mute = true;
        _audio = new AudioManager(_progress.Data.Settings);
        if (_performanceSmoke)
        {
            for (int i = 0; i < 3; i++) _progress.Data.CompleteLevel(LevelCatalog.Ids[i], 0);
            _screen.Move(1);
            _screen.Confirm(false, _progress.Data);
            for (int i = 0; i < 3; i++) _screen.Move(1);
            if (_screen.Confirm(false, _progress.Data) == ScreenAction.Start) BeginLevel();
            if (_level != null && _screen.ShouldSimulate)
            {
                _player.Reset(new Vector2(544, 160));
                _level.Update(_player.Position);
            }
            _frameClock.Start();
        }
    }

    private void BeginLevel()
    {
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Content", _screen.CurrentLevelId + ".json");
            var level = new LevelRuntime(LevelLoader.Parse(File.ReadAllText(path)));
            if (_level != null) _level.Events.Published -= HandleAudioEvent;
            _sarcasm?.Dispose();
            _receipt?.Dispose();
            _level = level;
            _landingDustElapsed = LandingDustDuration;
            _coinSpinSeconds = 0;
            _checkpointOpeningSeconds = 0;
            _sarcasm = new SarcasmService(_level.Events);
            _receipt = new DeathReceipt(_level.Events);
            _level.Events.Published += HandleAudioEvent;
            _player = new PlayerPhysics { Position = _level.SpawnFeet };
            _camera = new PlayerCamera(_level.Width, _level.Height);
            _animation = new PlayerAnimation();
            _life = new PlayerLife();
            _deathCountText = "0";
            _levelLabel = _level.Title;
            if (_levelLabel.Length > 16) _levelLabel = _levelLabel.Substring(0, 16);
            _grounded = true;
            _bobFacingLeft = false;
            _fallCause = null;
            Window.Title = "Skill Issue";
            _level.Events.Publish(new LevelStartedEvent(_level.Id));
#if DEBUG
            _previewDeath = false;
#endif
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or LevelFormatException or NotSupportedException)
        {
            Window.Title = $"Level error: {ex.Message}";
            Console.Error.WriteLine(Window.Title);
            _screen.ShowError();
        }
    }

    protected override void UnloadContent()
    {
        _sarcasm?.Dispose();
        _receipt?.Dispose();
        if (_level != null) _level.Events.Published -= HandleAudioEvent;
        _audio?.Dispose();
        _pixel.Dispose();
        _renderTarget.Dispose();
        _spriteBatch.Dispose();
        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        _keyboard.Update(Keyboard.GetState(), IsActive);
        if (_performanceSmoke && _frameClock.Elapsed.TotalSeconds >= 10)
        {
            double seconds = _frameClock.Elapsed.TotalSeconds;
            Console.WriteLine($"PERFORMANCE_SMOKE frames={_frameRate.Frames} seconds={seconds:F3} fps={_frameRate.FramesPerSecond(seconds):F2} level={_level?.Id ?? "none"}");
            Exit();
            return;
        }
        _progress.Update(gameTime.ElapsedGameTime.TotalSeconds);
        if (!IsActive)
        {
            base.Update(gameTime);
            return;
        }

        if (_screen.State == ScreenState.Complete || _screen.State == ScreenState.Ending) _sarcasm?.Update(gameTime.ElapsedGameTime.TotalSeconds);
        if (!_screen.ShouldSimulate)
        {
            var previousScreen = _screen.State;
            var action = ScreenAction.None;
            if (_keyboard.IsPressed(Keys.Escape)) { _screen.Back(); _audio.Play(AudioCue.Menu); }
            else if (_keyboard.IsPressed(Keys.Up) || _keyboard.IsPressed(Keys.W)) { _screen.Move(-1); _audio.Play(AudioCue.Menu); }
            else if (_keyboard.IsPressed(Keys.Down) || _keyboard.IsPressed(Keys.S)) { _screen.Move(1); _audio.Play(AudioCue.Menu); }
            else if (_screen.State == ScreenState.Settings && (_keyboard.IsPressed(Keys.Left) || _keyboard.IsPressed(Keys.A)))
            {
                AdjustSetting(-1);
            }
            else if (_screen.State == ScreenState.Settings && (_keyboard.IsPressed(Keys.Right) || _keyboard.IsPressed(Keys.D)))
            {
                AdjustSetting(1);
            }
            else if (_keyboard.IsPressed(Keys.Enter) || _keyboard.IsPressed(Keys.Space))
            {
                if (_screen.State == ScreenState.Settings) AdjustSetting(1);
                _audio.Play(AudioCue.Menu);
                action = _screen.Confirm(HasUnfinishedLevel, _progress.Data);
                if (action == ScreenAction.Start || action == ScreenAction.Restart) BeginLevel();
                else if (action == ScreenAction.Quit) Exit();
            }
            if (_screen.ShouldSimulate && (previousScreen != ScreenState.Paused || action == ScreenAction.Restart))
                _jumpWasDown = JumpIsDown();
            base.Update(gameTime);
            return;
        }

        if (_keyboard.IsPressed(Keys.Escape) || _keyboard.IsPressed(Keys.R))
        {
            if (_keyboard.IsPressed(Keys.R)) _screen.RequestRestart();
            else _screen.Back();
            _audio.Play(AudioCue.Menu);
            base.Update(gameTime);
            return;
        }

        _sarcasm?.Update(gameTime.ElapsedGameTime.TotalSeconds);
        _receipt?.Update(gameTime.ElapsedGameTime.TotalSeconds);
        if (_keyboard.IsPressed(Keys.Tab)) _receipt?.Dismiss();
#if DEBUG
        if (_keyboard.IsPressed(Keys.F3)) _showCollision = !_showCollision;
        if (_keyboard.IsPressed(Keys.F4)) _previewDeath = !_previewDeath;
        if (_keyboard.IsPressed(Keys.F5) && _level != null && !_level.Completed && !_life.IsDying)
        {
            _level.ResetTraps();
            _player.Reset(_level.RespawnFeet);
            _landingDustElapsed = LandingDustDuration;
            _grounded = true;
            _fallCause = null;
            _jumpWasDown = false;
        }
#endif
        if (_level != null && !_level.Completed)
        {
            int horizontal = (_keyboard.IsDown(Keys.D) || _keyboard.IsDown(Keys.Right) ? 1 : 0)
                - (_keyboard.IsDown(Keys.A) || _keyboard.IsDown(Keys.Left) ? 1 : 0);
            if (_performanceSmoke) horizontal = (int)(_frameClock.Elapsed.TotalSeconds / 2) % 2 == 0 ? 1 : -1;
            if (horizontal != 0 && !_life.IsDying) _bobFacingLeft = horizontal < 0;
            bool jumpDown = JumpIsDown();
            bool jumpPressed = !_jumpWasDown && (_keyboard.IsPressed(Keys.Space) || _keyboard.IsPressed(Keys.W) || _keyboard.IsPressed(Keys.Up));
            if (_performanceSmoke) jumpPressed = _grounded;
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _landingDustElapsed = Math.Min(LandingDustDuration, _landingDustElapsed + dt);
            _coinSpinSeconds = (_coinSpinSeconds + gameTime.ElapsedGameTime.TotalSeconds) % 0.48;
            _checkpointOpeningSeconds = Math.Max(0, _checkpointOpeningSeconds - dt);
            if (_life.IsDying)
            {
                if (_life.Update(dt, _level, _player)) { _grounded = true; _fallCause = null; }
            }
            else
            {
                Vector2 previousPosition = _player.Position;
                bool wasGrounded = _grounded;
                _level.UpdateMovingPlatforms(dt, _player, _grounded);
                Vector2 physicsStart = _player.Position;
                float previousVelocityY = _player.Velocity.Y;
                _player.Update(dt, horizontal, jumpPressed, _jumpWasDown && !jumpDown, _grounded);
                if (_player.Velocity.Y < 0 && previousVelocityY >= 0) _audio.Play(AudioCue.Jump);
                _grounded = _player.ResolveCollision(physicsStart, dt, _level.Solids);
                bool landed = !wasGrounded && _grounded;
                if (landed)
                {
                    _audio.Play(AudioCue.Land);
                    _landingDustOrigin = new Vector2((int)Math.Round(_player.Position.X) - 6, (int)Math.Round(_player.Position.Y) - 8);
                    _landingDustElapsed = 0;
                }
                _level.UpdateTraps(dt, previousPosition, _player.Position, landed);
                if (_grounded) _fallCause = _level.FindCollapsedPlatform(_player.Position);
                var lethalTrap = _level.FindLethalTrap(previousPosition, _player.Position);
                bool fellOut = _player.Position.Y - SolidCollision.Height >= _level.Height;
                var cause = lethalTrap ?? (fellOut ? _fallCause : null);
                if (_life.ResolveFrame(lethalTrap != null || fellOut, _level, _player, cause?.Family ?? "fall", cause?.Id))
                {
                    _deathCountText = _life.Deaths.ToString();
                    _landingDustElapsed = LandingDustDuration;
                    _progress.RecordDeath();
                }
                if (_level.Completed)
                {
                    _progress.CompleteLevel(_level.Id, _life.Deaths);
                    Window.Title = "Skill Issue - Level complete";
                    _screen.Complete();
                }
                else if (_level.CheckpointId != "") Window.Title = $"Skill Issue - Checkpoint: {_level.CheckpointId}";
            }
            _camera.Update(_player.Position, _life.IsDying ? 0 : horizontal, dt);
            bool previewDeath = false;
#if DEBUG
            previewDeath = _previewDeath;
#endif
            _animation.Update(dt, _grounded, _player.Velocity.X, _player.Velocity.Y, _life.IsDying || previewDeath);
            _jumpWasDown = jumpDown;
        }

        base.Update(gameTime);
    }

    private bool JumpIsDown() => _keyboard.IsDown(Keys.Space) || _keyboard.IsDown(Keys.W) || _keyboard.IsDown(Keys.Up);
    private void AdjustSetting(int direction)
    {
        if (!SettingsControl.Adjust(_progress.Data.Settings, _screen.Selection, direction)) return;
        _audio.ApplySettings();
        _progress.SaveSettings();
        _audio.Play(AudioCue.Menu);
    }

    private void HandleAudioEvent(GameEvent gameEvent)
    {
        switch (gameEvent)
        {
            case TrapTriggeredEvent: _audio.Play(AudioCue.Trap); break;
            case PlayerDiedEvent: _audio.Play(AudioCue.Death); break;
            case CheckpointReachedEvent:
                _checkpointOpeningSeconds = 0.24f;
                _audio.Play(AudioCue.Checkpoint);
                break;
            case LevelCompletedEvent: _audio.Play(AudioCue.Complete); break;
        }
    }
    private bool HasUnfinishedLevel => _level != null && !_level.Completed;

    protected override void Draw(GameTime gameTime)
    {
        if (_performanceSmoke) _frameRate.RecordFrame();
        GraphicsDevice.SetRenderTarget(_renderTarget);
        if (_screen.State == ScreenState.MainMenu || _screen.State == ScreenState.LevelSelect || _screen.State == ScreenState.Settings || _screen.State == ScreenState.Error)
        {
            GraphicsDevice.Clear(new Color(23, 25, 35));
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            if (_screen.State == ScreenState.MainMenu) DrawMainMenu();
            else if (_screen.State == ScreenState.LevelSelect) DrawLevelSelect();
            else if (_screen.State == ScreenState.Settings) DrawSettings();
            else DrawLoadError();
            DrawSaveWarning();
            _spriteBatch.End();
        }
        else if (_level != null)
        {
            var palette = WorldArt.ForTheme(_level.Theme);
            GraphicsDevice.Clear(palette.Sky);
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            DrawWorldBackground(palette);
            _spriteBatch.End();
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: Matrix.CreateTranslation(-_camera.Position.X, -_camera.Position.Y, 0f));
            var terrainAtlas = TerrainAtlas;
            ReadOnlySpan<Rectangle> visibleSolids = _level.TerrainSolids;
            if (terrainAtlas != null && _mappedTerrainSolids != _level.Solids)
            {
                _terrainCells.Clear();
                foreach (var tile in visibleSolids)
                    if (tile.Width == 16 && tile.Height == 16) _terrainCells.Add(tile.Location);
                _mappedTerrainSolids = _level.Solids;
            }
            foreach (var solid in visibleSolids)
            {
                if (solid.Right < _camera.Position.X || solid.Left > _camera.Position.X + PixelViewport.Width || solid.Bottom < _camera.Position.Y || solid.Top > _camera.Position.Y + PixelViewport.Height) continue;
                if (terrainAtlas != null && solid.Width == 16 && solid.Height == 16)
                {
                    DrawTerrainTile(terrainAtlas, solid, TerrainCell(solid));
                    continue;
                }
                _spriteBatch.Draw(_pixel, solid, palette.Ground);
                _spriteBatch.Draw(_pixel, new Rectangle(solid.X, solid.Y, solid.Width, 2), palette.Edge);
                if (solid.Width == 16 && solid.Height == 16)
                {
                    int offset = WorldArt.TileVariant(solid.X, solid.Y, _level.Theme) == 0 ? 3 : 9;
                    _spriteBatch.Draw(_pixel, new Rectangle(solid.X + offset, solid.Y + 8, 4, 2), palette.Shadow);
                    _spriteBatch.Draw(_pixel, new Rectangle(solid.X + 1, solid.Bottom - 2, 14, 1), palette.Shadow);
                }
            }
            foreach (var platform in _level.MovingPlatforms) DrawSegmentedStrip(_movingPlatform, platform.Bounds, 16, 8);
            foreach (var trap in _level.Traps) DrawTrap(trap);
            foreach (var coin in _level.Coins)
            {
                if (_level.IsCoinCollected(coin.Id)) continue;
                Rectangle bounds = ToRectangle(coin.Rect);
                DrawCoin(bounds.Center, false);
            }
            DrawLevelSigns();
            foreach (var checkpoint in _level.Checkpoints)
            {
                bool active = checkpoint.Id == _level.CheckpointId;
                int flagFrame = !active ? 0 : _checkpointOpeningSeconds > 0 ? 1 : 2;
                var flagPosition = new Vector2(checkpoint.Feet.X - 8, checkpoint.Feet.Y - 32);
                _spriteBatch.Draw(_checkpointFlag, flagPosition, new Rectangle(flagFrame * 16, 0, 16, 32), Color.White);
                if (active && _checkpointOpeningSeconds > 0)
                {
                    int frame = _checkpointOpeningSeconds > 0.16f ? 0 : _checkpointOpeningSeconds > 0.08f ? 1 : 2;
                    var position = new Vector2(checkpoint.Feet.X - 8, checkpoint.Feet.Y - 45);
                    _spriteBatch.Draw(_checkpointStamp, position, new Rectangle(frame * 16, 0, 16, 16), Color.White);
                }
            }
            Rectangle exit = ToRectangle(_level.Exit.Rect);
            bool nearby = Vector2.DistanceSquared(_player.Position, new Vector2(exit.Center.X, exit.Bottom)) <= 48 * 48;
            DrawExitDoor(exit, _level.Completed ? 2 : nearby ? 1 : 0);
            int x = (int)Math.Round(_player.Position.X);
            int y = (int)Math.Round(_player.Position.Y);
            DrawPlayer(x, y);
            if (_life.IsDying && _life.DeathElapsedSeconds < 4 * DeathScrapFrameSeconds)
            {
                int frame = (int)(_life.DeathElapsedSeconds / DeathScrapFrameSeconds);
                var source = new Rectangle(frame * 24, 0, 24, 24);
                _spriteBatch.Draw(_deathScraps, new Vector2(x - 12, y - 24), source, Color.White);
            }
            if (!_level.Completed && _landingDustElapsed < LandingDustDuration)
            {
                int frame = (int)(_landingDustElapsed / LandingDustFrameSeconds);
                _spriteBatch.Draw(_landingDust, _landingDustOrigin, new Rectangle(frame * 12, 0, 12, 8), Color.White);
            }
#if DEBUG
            if (_showCollision)
            {
                foreach (var solid in _level.Solids) DrawOutline(solid, Color.LimeGreen);
                DrawOutline(new Rectangle(x - SolidCollision.Width / 2, y - SolidCollision.Height, SolidCollision.Width, SolidCollision.Height), Color.Red);
            }
#endif
            _spriteBatch.End();
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            DrawDeathCounter();
            DrawSarcasm();
            if (_screen.State == ScreenState.Playing) DrawDeathReceipt();
            if (_screen.State == ScreenState.Paused) DrawPauseMenu();
            else if (_screen.State == ScreenState.Complete) DrawCompletionMenu();
            else if (_screen.State == ScreenState.Ending) DrawEnding();
            DrawSaveWarning();
            _spriteBatch.End();
        }
        else GraphicsDevice.Clear(Color.Black);

        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);
        var viewport = GraphicsDevice.Viewport;
        var destination = PixelViewport.Calculate(viewport.Width, viewport.Height);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_renderTarget, destination, Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private static Rectangle ToRectangle(LevelRect rect) => new(rect.X, rect.Y, rect.W, rect.H);

    private int TerrainCell(Rectangle tile)
    {
        bool left = _terrainCells.Contains(new Point(tile.X - 16, tile.Y));
        bool right = _terrainCells.Contains(new Point(tile.X + 16, tile.Y));
        int variant = WorldArt.TileVariant(tile.X, tile.Y, _level.Theme);
        if (!_terrainCells.Contains(new Point(tile.X, tile.Y - 16)))
        {
            if (!left && !right) return 4;
            if (!left) return 2;
            if (!right) return 3;
            return variant;
        }
        if (!_terrainCells.Contains(new Point(tile.X, tile.Y + 16)))
        {
            if (!left) return 10;
            if (!right) return 11;
            return 7;
        }
        if (!left) return 8;
        if (!right) return 9;
        return 5 + variant;
    }

    private void DrawTerrainTile(Texture2D atlas, Rectangle destination, int cell)
    {
        var source = new Rectangle(cell % 8 * 16, cell / 8 * 16, destination.Width, destination.Height);
        _spriteBatch.Draw(atlas, destination, source, Color.White);
    }

    private void DrawWorldBackground(WorldPalette palette)
    {
        if (_level.Theme == "mint_meadow")
        {
            DrawParallaxLayer(_mintHills, 8);
            DrawParallaxLayer(_mintFence, 4);
            return;
        }
        if (_level.Theme == "candy_pink")
        {
            DrawParallaxLayer(_candyShops, 8);
            DrawParallaxLayer(_candyBunting, 4);
            return;
        }
        if (_level.Theme == "lavender_sky")
        {
            DrawParallaxLayer(_lavenderClouds, 8);
            DrawParallaxLayer(_lavenderSupports, 4);
            return;
        }
        if (_level.Theme == "coral_danger")
        {
            DrawParallaxLayer(_coralPipeworks, 8);
            DrawParallaxLayer(_coralValves, 4);
            return;
        }
        if (_level.Theme == "void_neon")
        {
            DrawParallaxLayer(_voidShelves, 8);
            DrawParallaxLayer(_voidDrawers, 4);
            return;
        }
        int offset = ((int)_camera.Position.X / 4) % 96;
        for (int i = -1; i < 5; i++)
        {
            int x = i * 96 - offset;
            _spriteBatch.Draw(_pixel, new Rectangle(x + 8, 76, 48, 40), palette.Distant);
            _spriteBatch.Draw(_pixel, new Rectangle(x + 16, 66, 32, 20), palette.Distant);
            _spriteBatch.Draw(_pixel, new Rectangle(x + 57, 26, 24, 5), palette.Distant);
        }
    }

    private void DrawParallaxLayer(Texture2D texture, int scrollDivisor)
    {
        int offset = (int)_camera.Position.X / scrollDivisor % texture.Width;
        int y = PixelViewport.Height - texture.Height;
        for (int x = -offset; x < PixelViewport.Width; x += texture.Width)
            _spriteBatch.Draw(texture, new Vector2(x, y), Color.White);
    }

    private void DrawPlayer(int x, int y)
    {
        var state = _animation.State;
        int index = state switch { PlayerAnimationState.Idle => _animation.Frame, PlayerAnimationState.Run => 4 + _animation.Frame, PlayerAnimationState.Jump => 10, PlayerAnimationState.Fall => 11, _ => 12 + _animation.Frame };
        _spriteBatch.Draw(_bobAtlas, new Vector2(x - 12, y - 24), new Rectangle(index * BobSprite.Size, 0, BobSprite.Size, BobSprite.Size), Color.White, 0, Vector2.Zero, 1, _bobFacingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
    }

    private void DrawSystemGlyph(SystemGlyph glyph, int x, int y, Color tint)
    {
        _spriteBatch.Draw(_systemGlyphs, new Vector2(x, y), new Rectangle((int)glyph * 8, 0, 8, 8), tint);
    }

    private void DrawDeathCounter()
    {
        _spriteBatch.Draw(_pixel, new Rectangle(2, 2, 54 + _deathCountText.Length * 6, 11), Color.Black);
        DrawSystemGlyph(SystemGlyph.Death, 4, 4, Color.White);
        DrawText("DEATHS", 14, 4, Color.White);
        DrawText(_deathCountText, 52, 4, Color.White);
        int levelX = PixelViewport.Width - _levelLabel.Length * 6 - 4;
        _spriteBatch.Draw(_pixel, new Rectangle(levelX - 2, 2, _levelLabel.Length * 6 + 4, 11), Color.Black);
        DrawText(_levelLabel, levelX, 4, Color.White);
    }

    private void DrawLevelSigns()
    {
        foreach (var sign in _level.Signs)
        {
            string text = LevelStrings.Resolve(sign.MessageKey, "...");
            int x = sign.Position.X;
            int y = sign.Position.Y;
            int width = text.Length * 6 + 4;
            int panelY = y - 13;
            if (x + Math.Max(width, _sign.Width) <= _camera.Position.X || x >= _camera.Position.X + PixelViewport.Width || y + _sign.Height <= _camera.Position.Y || panelY >= _camera.Position.Y + PixelViewport.Height) continue;
            _spriteBatch.Draw(_sign, new Vector2(x, y), Color.White);
            _spriteBatch.Draw(_pixel, new Rectangle(x, panelY, width, 11), Color.Black);
            DrawText(text, x + 2, panelY + 2, Color.LimeGreen);
        }
    }

    private void DrawSarcasm()
    {
        string text = _sarcasm?.CurrentText;
        if (string.IsNullOrEmpty(text)) return;
        int count = Math.Min(text.Length, (PixelViewport.Width - 8) / 6);
        _spriteBatch.Draw(_pixel, new Rectangle(2, 15, count * 6 + 4, 11), Color.Black);
        DrawText(text, 4, 17, Color.LimeGreen);
    }

    private void DrawSaveWarning()
    {
        string text = _progress.Warning;
        if (string.IsNullOrEmpty(text)) return;
        _spriteBatch.Draw(_pixel, new Rectangle(2, 165, text.Length * 6 + 4, 11), Color.Black);
        DrawText(text, 4, 167, Color.HotPink);
    }

    private void DrawCaseStamp(int frame, int x, int y, Color ink)
    {
        _spriteBatch.Draw(_caseStamps, new Vector2(x, y), new Rectangle(frame * 24, 0, 24, 16), ink);
    }

    private void DrawDeathReceipt()
    {
        if (_receipt?.Cause == null) return;
        var paper = new Color(255, 248, 231);
        var ink = new Color(23, 25, 35);
        _spriteBatch.Draw(_pixel, new Rectangle(2, 30, 158, 47), paper);
        for (int x = 2; x < 158; x += 8)
            _spriteBatch.Draw(_pixel, new Rectangle(x, 77, 4, 2), paper);
        _spriteBatch.Draw(_pixel, new Rectangle(5, 33, 124, 11), ink);
        DrawCaseStamp(0, 132, 30, ink);
        DrawText("DEATH RECEIPT", 8, 35, paper);
        DrawText("CAUSE: " + _receipt.Cause, 7, 47, ink);
        DrawText("LEVEL DEATH: " + _receipt.DeathNumber, 7, 57, ink);
        DrawText("TAB: DISMISS", 7, 68, ink);
    }

    private void DrawMainMenu()
    {
        var ink = new Color(23, 25, 35);
        var cream = new Color(255, 248, 231);
        var lime = new Color(183, 247, 107);
        void Fill(int x, int y, int w, int h, Color color) =>
            _spriteBatch.Draw(_pixel, new Rectangle(x, y, w, h), color);

        Fill(0, 0, 320, 180, ink);
        Fill(13, 12, 160, 136, new Color(69, 65, 90));
        Fill(9, 8, 160, 136, cream);
        for (int x = 9; x < 169; x += 8) Fill(x, 144, 4, 3, cream);
        DrawText("THE SYSTEM", 18, 17, ink);
        for (int x = 18; x < 160; x += 6) Fill(x, 30, 3, 1, ink);
        _spriteBatch.Draw(_wordmark, new Vector2(17, 37), Color.White);
        Fill(17, 111, 144, 1, ink);
        DrawText("ADORABLY UNFAIR.", 18, 125, ink);
        _spriteBatch.Draw(_bobAtlas, new Rectangle(134, 115, 24, 24), new Rectangle(0, 0, BobSprite.Size, BobSprite.Size), Color.White);

        void Action(string label, int index)
        {
            int y = 38 + index * 24;
            bool focused = _screen.Selection == index;
            if (focused) Fill(182, y - 6, 128, 20, lime);
            if (focused) DrawText(">", 187, y, ink);
            DrawText(label, 199, y, focused ? ink : cream);
        }
        Action(HasUnfinishedLevel ? "CONTINUE RUN" : "START SUFFERING", 0);
        Action("LEVEL SELECT", 1);
        Action("SETTINGS", 2);
        Action("RAGE QUIT", 3);
        Fill(9, 152, 301, 1, new Color(69, 65, 90));
        DrawCentered("UP DOWN: SELECT   ENTER: CONFIRM", 156, cream);
    }

    private void DrawSettings()
    {
        var settings = _progress.Data.Settings;
        DrawCentered("SETTINGS", 12, Color.FloralWhite, 2);
        DrawOption($"MASTER VOLUME: {(int)Math.Round(settings.MasterVolume * 100)}%", 0, 36);
        DrawOption($"MUSIC VOLUME: {(int)Math.Round(settings.MusicVolume * 100)}%", 1, 52);
        DrawOption($"SFX VOLUME: {(int)Math.Round(settings.SfxVolume * 100)}%", 2, 68);
        DrawOption($"MUTE: {(settings.Mute ? "ON" : "OFF")}", 3, 84);
        DrawSystemGlyph(settings.Mute ? SystemGlyph.Mute : SystemGlyph.Audio, 193, 84,
            _screen.Selection == 3 ? Color.LimeGreen : Color.FloralWhite);
        DrawOption($"REDUCED SHAKE: {(settings.ReducedShake ? "ON" : "OFF")}", 4, 100);
        DrawOption("BACK", 5, 116);
        DrawCentered(_audio.Available ? "SCREEN SHAKE NOT IN USE" : "AUDIO UNAVAILABLE", 135, Color.LightGray);
        DrawCentered("LEFT RIGHT: CHANGE   ESC: BACK", 150, Color.LightGray);
    }

    private void DrawLevelSelect()
    {
        DrawCentered("SELECT YOUR PAIN", 17, Color.FloralWhite, 2);
        var preview = new Rectangle(_screen.Selection * 48, 0, 48, 28);
        _spriteBatch.Draw(_levelVignettes, new Rectangle(12, 58, 96, 56), preview, Color.White);
        string[] titles = { "1 TRUST ISSUES", "2 GREED ISSUES", "3 GRAVITY ISSUES", "4 ANGER ISSUES", "5 SKILL ISSUE" };
        for (int i = 0; i < titles.Length; i++)
        {
            bool unlocked = _progress.Data.UnlockedLevelIds.Contains(LevelCatalog.Ids[i]);
            string status = !unlocked ? "LOCKED" : !LevelCatalog.IsAvailable(i) ? "COMING SOON" : _progress.Data.CompletedLevelIds.Contains(LevelCatalog.Ids[i]) ? "COMPLETE" : "READY";
            DrawOption(titles[i] + " - " + status, i, 47 + i * 17, 126);
            var glyph = status switch { "READY" => SystemGlyph.Ready, "COMPLETE" => SystemGlyph.Complete, _ => SystemGlyph.Locked };
            DrawSystemGlyph(glyph, 310, 47 + i * 17, _screen.Selection == i ? Color.LimeGreen : Color.FloralWhite);
        }
        DrawCentered("ENTER: PLAY FROM START", 144, Color.LightGray);
        DrawCentered("ESC: BACK", 155, Color.LightGray);
    }

    private void DrawPauseMenu()
    {
        _spriteBatch.Draw(_pixel, new Rectangle(56, 27, 208, 127), new Color(23, 25, 35));
        DrawCentered("PAUSED", 38, Color.FloralWhite, 2);
        DrawOption("RESUME", 0, 62);
        DrawOption("RESTART LEVEL", 1, 79);
        DrawOption("SETTINGS", 2, 96);
        DrawOption("MAIN MENU", 3, 113);
        DrawCentered("ESC: RESUME", 135, Color.LightGray);
    }

    private void DrawExitDoor(Rectangle destination, int frame)
    {
        _spriteBatch.Draw(_exitDoors, destination, new Rectangle(frame * 16, 0, 16, 32), Color.White);
    }

    private void DrawCompletionMenu()
    {
        _spriteBatch.Draw(_pixel, new Rectangle(56, 30, 208, 124), new Color(23, 25, 35));
        DrawCaseStamp(1, 235, 133, new Color(183, 247, 107));
        DrawExitDoor(new Rectangle(73, 66, 16, 32), 2);
        DrawCentered("LEVEL COMPLETE", 42, Color.LimeGreen, 2);
        int totalWidth = (7 + _deathCountText.Length) * 6;
        int left = (PixelViewport.Width - totalWidth) / 2;
        DrawText("DEATHS", left, 70, Color.White);
        DrawText(_deathCountText, left + 42, 70, Color.White);
        DrawOption("RETRY", 0, 94);
        DrawOption("MAIN MENU", 1, 112);
        DrawCentered("ENTER: CONFIRM", 135, Color.LightGray);
    }

    private void DrawEnding()
    {
        _spriteBatch.Draw(_pixel, new Rectangle(24, 26, 272, 130), new Color(23, 25, 35));
        DrawCaseStamp(2, 267, 135, new Color(183, 247, 107));
        DrawExitDoor(new Rectangle(64, 95, 16, 32), 2);
        DrawCentered("GAME COMPLETE", 37, Color.LimeGreen, 2);
        DrawCentered("FIVE EXITS. ONE VERY TIRED BOB.", 65, Color.FloralWhite);
        DrawCentered("THE SYSTEM REQUESTS A RECOUNT.", 77, Color.FloralWhite);
        DrawOption("LEVEL SELECT", 0, 102);
        DrawOption("MAIN MENU", 1, 120);
        DrawCentered("ENTER: CONFIRM", 140, Color.LightGray);
    }

    private void DrawLoadError()
    {
        DrawCentered("CANNOT LOAD LEVEL.", 53, Color.HotPink);
        DrawCentered("CHECK THE LOG FOR DETAILS.", 76, Color.FloralWhite);
        DrawCentered("ESC OR ENTER: MAIN MENU", 110, Color.LimeGreen);
    }

    private void DrawOption(string text, int index, int y, int? leftEdge = null)
    {
        int left = leftEdge ?? (PixelViewport.Width - text.Length * 6) / 2;
        bool selected = _screen.Selection == index;
        if (selected) _spriteBatch.Draw(_pixel, new Rectangle(left - 10, y + 1, 5, 5), Color.LimeGreen);
        DrawText(text, left, y, selected ? Color.LimeGreen : Color.FloralWhite);
    }

    private void DrawCentered(string text, int y, Color color, int scale = 1) =>
        DrawText(text, (PixelViewport.Width - text.Length * 6 * scale) / 2, y, color, scale);

    private void DrawText(string text, int x, int y, Color color, int scale = 1)
    {
        for (int character = 0; character < text.Length; character++)
        {
            string pixels = PixelFont.GetGlyph(text[character]);
            for (int i = 0; i < pixels.Length; i++)
                if (pixels[i] == '#')
                    _spriteBatch.Draw(_pixel, new Rectangle(x + (character * 6 + i % 5) * scale, y + i / 5 * scale, scale, scale), color);
        }
    }

    private void DrawCoin(Point center, bool decoy)
    {
        int frame = (int)(_coinSpinSeconds / 0.12);
        var source = new Rectangle(frame * 8, decoy ? 8 : 0, 8, 8);
        _spriteBatch.Draw(_coinPair, new Vector2(center.X - 4, center.Y - 4), source, Color.White);
    }

    private void DrawSpikeStrip(Rectangle rect, int frame)
    {
        for (int x = rect.Left; x < rect.Right; x += 8)
        {
            int width = Math.Min(8, rect.Right - x);
            var source = new Rectangle(frame * 8, 0, width, 16);
            _spriteBatch.Draw(_spikeStrip, new Rectangle(x, rect.Top, width, rect.Height), source, Color.White);
        }
    }

    private void DrawSegmentedStrip(Texture2D texture, Rectangle rect, int cellWidth, int cellHeight)
    {
        int left = Math.Min(cellWidth, (rect.Width + 1) / 2);
        int right = Math.Min(cellWidth, rect.Width - left);
        void Segment(int x, int sourceX, int width)
        {
            var destination = new Rectangle(x, rect.Y, width, rect.Height);
            _spriteBatch.Draw(texture, destination, new Rectangle(sourceX, 0, width, cellHeight), Color.White);
        }
        Segment(rect.Left, 0, left);
        for (int x = rect.Left + left; x < rect.Right - right; x += cellWidth)
            Segment(x, cellWidth, Math.Min(cellWidth, rect.Right - right - x));
        if (right > 0) Segment(rect.Right - right, 3 * cellWidth - right, right);
    }

    private void DrawTrap(TrapRuntime trap)
    {
        Rectangle rect = trap.Bounds;
        if (trap.Family == "fake_exit")
        {
            int frame = trap.State == TrapState.Dormant ? 3 : trap.FakeExitReacting ? 4 : 5;
            DrawExitDoor(rect, frame);
        }
        else if (trap.Family == "phantom_diver")
        {
            if (trap.State == TrapState.Resolved) return;
            int frame = trap.State switch
            {
                TrapState.Telegraphing => trap.InLateWarning ? 2 : 1,
                TrapState.Active => 3,
                _ => 0
            };
            var facing = trap.TravelDistance < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            _spriteBatch.Draw(_phantomDiver, rect, new Rectangle(frame * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, facing, 0f);
        }
        else if (trap.Family == "falling_block")
        {
            int frame = trap.HasHitFloor ? 2 : trap.State == TrapState.Dormant ? 0 : 1;
            _spriteBatch.Draw(_fallingBlock, rect, new Rectangle(frame * 16, 0, 16, 16), Color.White);
            if (trap.State == TrapState.Telegraphing)
                _spriteBatch.Draw(_pixel, new Rectangle(rect.Center.X - 1, rect.Bottom + 3, 2, 3), Color.OrangeRed);
        }
        else if (trap.Family == "charge_box")
        {
            if (trap.State == TrapState.Resolved) return;
            int frame = trap.State switch { TrapState.Telegraphing => 1, TrapState.Active => 2, _ => 0 };
            var source = new Rectangle(frame * 16, 0, 16, 16);
            var facing = trap.TravelDistance < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            _spriteBatch.Draw(_chargeBox, rect, source, Color.White, 0f, Vector2.Zero, facing, 0f);
        }
        else if (trap.Family == "piston")
        {
            for (int y = 0; y < rect.Top; y += 8)
            {
                int height = Math.Min(8, rect.Top - y);
                _spriteBatch.Draw(_piston, new Vector2(rect.Center.X - 2, y), new Rectangle(24, 0, 4, height), Color.White);
            }
            DrawSegmentedStrip(_piston, rect, 8, 16);
        }
        else if (trap.Family == "moving_hazard")
        {
            _spriteBatch.Draw(_pixel, new Rectangle(trap.TravelStart, rect.Center.Y, trap.TravelDistance + rect.Width, 1), Color.DarkSlateGray);
            _spriteBatch.Draw(_pixel, new Rectangle(trap.TravelStart, rect.Center.Y - 2, 2, 5), Color.DarkSlateGray);
            _spriteBatch.Draw(_pixel, new Rectangle(trap.TravelStart + trap.TravelDistance + rect.Width - 2, rect.Center.Y - 2, 2, 5), Color.DarkSlateGray);
            int frame = (Math.Abs(rect.X - trap.TravelStart) / 4) % 2;
            _spriteBatch.Draw(_railHazard, rect, new Rectangle(frame * 16, 0, 16, 16), Color.White);
        }
        else if (trap.Family == "fake_coin")
        {
            if (trap.State == TrapState.Dormant || trap.State == TrapState.Telegraphing)
                DrawCoin(trap.Trigger.Center, true);
            if (trap.HazardActive) DrawSpikeStrip(rect, 2);
            else if (trap.State == TrapState.Telegraphing) DrawSpikeStrip(rect, 1);
        }
        else if (trap.Family == "fake_platform")
        {
            var terrainAtlas = TerrainAtlas;
            if (terrainAtlas != null)
            {
                if (trap.State == TrapState.Resolved) return;
                int cell = trap.State switch { TrapState.Dormant => 12, TrapState.Telegraphing => 13, _ => 14 };
                for (int y = rect.Top; y < rect.Bottom; y += 16)
                    for (int x = rect.Left; x < rect.Right; x += 16)
                        DrawTerrainTile(terrainAtlas, new Rectangle(x, y, Math.Min(16, rect.Right - x), Math.Min(16, rect.Bottom - y)), cell);
                return;
            }
            if (trap.PlatformCollapsed) return;
            var palette = WorldArt.ForTheme(_level.Theme);
            _spriteBatch.Draw(_pixel, rect, trap.State == TrapState.Telegraphing ? Color.Orange : palette.Ground);
            _spriteBatch.Draw(_pixel, new Rectangle(rect.X, rect.Y, rect.Width, 2), palette.Edge);
            _spriteBatch.Draw(_pixel, new Rectangle(rect.Center.X, rect.Y + 2, 1, Math.Min(6, rect.Height - 2)), palette.Shadow);
        }
        else if (trap.Family == "hidden_spikes")
        {
            int frame = trap.HazardActive ? 2 : trap.State switch
            {
                TrapState.Telegraphing => 1,
                TrapState.Resolved => 3,
                _ => 0
            };
            DrawSpikeStrip(rect, frame);
        }
        else
        {
            Color color = trap.State == TrapState.Telegraphing ? Color.Orange : trap.State == TrapState.Dormant ? Color.MediumPurple : Color.HotPink;
            _spriteBatch.Draw(_pixel, rect, color);
            _spriteBatch.Draw(_pixel, new Rectangle(rect.X, rect.Bottom - 2, rect.Width, 2), Color.DarkSlateGray);
            if (trap.State == TrapState.Dormant || trap.State == TrapState.Telegraphing)
                _spriteBatch.Draw(_pixel, new Rectangle(rect.Center.X - 1, rect.Bottom + 3, 2, 3), color);
        }
    }

#if DEBUG
    private void DrawOutline(Rectangle rect, Color color)
    {
        _spriteBatch.Draw(_pixel, new Rectangle(rect.X, rect.Y, rect.Width, 1), color);
        _spriteBatch.Draw(_pixel, new Rectangle(rect.X, rect.Bottom - 1, rect.Width, 1), color);
        _spriteBatch.Draw(_pixel, new Rectangle(rect.X, rect.Y, 1, rect.Height), color);
        _spriteBatch.Draw(_pixel, new Rectangle(rect.Right - 1, rect.Y, 1, rect.Height), color);
    }
#endif
}

using System;
using Microsoft.Xna.Framework;

namespace SkillIssue;

public sealed class PlayerCamera
{
    private const float LookaheadDistance = 24f;
    private const float LookaheadSpeed = 80f;
    private readonly int _worldWidth;
    private readonly int _worldHeight;
    private float _lookahead;

    public PlayerCamera(int worldWidth, int worldHeight)
    {
        _worldWidth = worldWidth;
        _worldHeight = worldHeight;
    }

    public Vector2 Position { get; private set; }

    public void Update(Vector2 playerPosition, int horizontal, float dt)
    {
        float target = Math.Sign(horizontal) * LookaheadDistance;
        float step = LookaheadSpeed * dt;
        _lookahead = MathHelper.Clamp(target, _lookahead - step, _lookahead + step);
        float x = MathHelper.Clamp(playerPosition.X + _lookahead - PixelViewport.Width / 2f, 0f, Math.Max(0, _worldWidth - PixelViewport.Width));
        float y = MathHelper.Clamp(playerPosition.Y - PixelViewport.Height / 2f, 0f, Math.Max(0, _worldHeight - PixelViewport.Height));
        Position = new Vector2((float)Math.Round(x), (float)Math.Round(y));
    }
}

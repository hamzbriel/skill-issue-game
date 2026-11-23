using System;
using Microsoft.Xna.Framework;

namespace SkillIssue;

public static class SolidCollision
{
    public const int Width = 14;
    public const int Height = 20;

    public static (Vector2 Position, Vector2 Velocity, bool Grounded) Move(Vector2 start, Vector2 velocity, float dt, Rectangle[] solids)
    {
        float x = start.X + velocity.X * dt;
        float y = start.Y + velocity.Y * dt;
        bool hitX = false;
        bool hitY = false;
        bool grounded = false;

        foreach (var solid in solids)
        {
            if (start.Y <= solid.Top || start.Y - Height >= solid.Bottom) continue;
            if (velocity.X > 0 && start.X + Width / 2f <= solid.Left && x + Width / 2f >= solid.Left)
            {
                x = Math.Min(x, solid.Left - Width / 2f);
                hitX = true;
            }
            else if (velocity.X < 0 && start.X - Width / 2f >= solid.Right && x - Width / 2f <= solid.Right)
            {
                x = Math.Max(x, solid.Right + Width / 2f);
                hitX = true;
            }
        }

        foreach (var solid in solids)
        {
            if (x + Width / 2f <= solid.Left || x - Width / 2f >= solid.Right) continue;
            if (velocity.Y > 0 && start.Y <= solid.Top && y >= solid.Top)
            {
                y = Math.Min(y, solid.Top);
                hitY = true;
                grounded = true;
            }
            else if (velocity.Y < 0 && start.Y - Height >= solid.Bottom && y - Height <= solid.Bottom)
            {
                y = Math.Max(y, solid.Bottom + Height);
                hitY = true;
            }
        }

        return (new Vector2(x, y), new Vector2(hitX ? 0f : velocity.X, hitY ? 0f : velocity.Y), grounded);
    }
}

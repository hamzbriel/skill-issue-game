using System;
using Microsoft.Xna.Framework;

namespace SkillIssue;

public static class PixelViewport
{
    public const int Width = 320;
    public const int Height = 180;

    public static Rectangle Calculate(int width, int height)
    {
        if (width <= 0 || height <= 0) return Rectangle.Empty;

        double scale = Math.Min((double)width / Width, (double)height / Height);
        if (scale >= 1) scale = Math.Floor(scale);
        int scaledWidth = (int)(Width * scale);
        int scaledHeight = (int)(Height * scale);
        return new Rectangle((width - scaledWidth) / 2, (height - scaledHeight) / 2, scaledWidth, scaledHeight);
    }
}
